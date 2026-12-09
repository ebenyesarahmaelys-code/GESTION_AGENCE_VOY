using MySqlConnector;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Un passager à mettre sur un siège, avec ses bagages (poids en kg).</summary>
public record PassagerDemande(int Siege, string Nom, string Telephone, string Cni, IReadOnlyList<double> Bagages);

/// <summary>Tout ce qu'il faut pour vendre : le départ, qui vend, comment on paie, et les passagers.</summary>
/// Vente en ligne : VendeurId = null, ClientId = le client connecté, ProprietaireVerrou = -ClientId
/// (les verrous des clients sont notés en négatif pour ne jamais se confondre avec ceux des caissiers).
public record VenteDemande(int DepartId, int? VendeurId, MoyenPaiement Moyen, string Canal, IReadOnlyList<PassagerDemande> Passagers,
    int? ProprietaireVerrou = null, int? ClientId = null, string? CodePromo = null);

/// <summary>Le résultat : les billets créés (pour l'impression) ou un message d'erreur.</summary>
public record VenteResultat(bool Ok, string Erreur, Reservation? Reservation, List<Billet> Billets, List<Bagage> Bagages)
{
    public static VenteResultat Echec(string erreur) => new(false, erreur, null, new(), new());
}

/// <summary>
/// LE CŒUR DU GUICHET : verrouiller un siège, le libérer, et vendre.
///
/// La règle n°1 : JAMAIS deux ventes du même siège.
/// Pour ça, le verrouillage est UNE SEULE requête UPDATE … WHERE Statut = Libre (ou verrou expiré, ou déjà à moi).
/// MySQL exécute cette requête d'un coup : si deux guichets cliquent en même temps sur le siège 14,
/// un seul UPDATE modifie la ligne (1 ligne modifiée = gagné), l'autre en modifie 0 (= perdu).
/// </summary>
public class ServiceVente
{
    private readonly BaseDeDonnees _db;
    private readonly DepotParametres _parametres;

    public ServiceVente(BaseDeDonnees db)
    {
        _db = db;
        _parametres = new DepotParametres(db);
    }

    /// <summary>Garde le siège pour cet utilisateur pendant N minutes. Renvoie false si quelqu'un d'autre l'a déjà.</summary>
    public bool Verrouiller(int departId, int siege, int utilisateurId, DateTime maintenant)
    {
        int minutes = _parametres.Lire().DureeVerrouMinutes;
        using var c = _db.Ouvrir();
        int modifiees = Executer(c, """
            UPDATE PlacesDepart
            SET Statut = 1, VerrouilleeJusqua = $jusqua, VerrouilleePar = $u
            WHERE DepartId = $d AND Numero = $n
              AND (Statut = 0 OR (Statut = 1 AND (VerrouilleeJusqua < $maintenant OR VerrouilleePar = $u)))
              AND (SELECT Statut FROM Departs WHERE Id = $d) = 0
            """, null,
            ("$jusqua", Texte(maintenant.AddMinutes(minutes))), ("$u", utilisateurId), ("$d", departId), ("$n", siege),
            ("$maintenant", Texte(maintenant)));
        return modifiees == 1;
    }

    /// <summary>Rend le siège libre (le caissier change d'avis ou annule la vente en cours).</summary>
    public void Liberer(int departId, int siege, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Numero = $n AND Statut = 1 AND VerrouilleePar = $u",
            null, ("$d", departId), ("$n", siege), ("$u", utilisateurId));
    }

    /// <summary>
    /// Le rôle du « Système » (acteur secondaire) : toutes les places verrouillées depuis plus de 15 min
    /// sans paiement redeviennent libres. Appelé régulièrement par une minuterie.
    /// </summary>
    public int LibererExpirees(DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        return Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE Statut = 1 AND VerrouilleeJusqua < $m",
            null, ("$m", Texte(maintenant)));
    }

    /// <summary>
    /// Vend un ou plusieurs sièges en UNE transaction : soit tout est enregistré (places vendues, réservation,
    /// billets, bagages, paiement, audit), soit rien du tout (Rollback) si un seul siège pose problème.
    /// </summary>
    public VenteResultat Vendre(VenteDemande demande, DateTime maintenant, bool exigerVerrou = true)
    {
        if (demande.Passagers.Count == 0) return VenteResultat.Echec("Aucun siège choisi.");
        foreach (var p in demande.Passagers)
        {
            if (string.IsNullOrWhiteSpace(p.Nom)) return VenteResultat.Echec($"Nom du passager manquant (siège {p.Siege}).");
            if (string.IsNullOrWhiteSpace(p.Telephone)) return VenteResultat.Echec($"Téléphone manquant (siège {p.Siege}).");
        }

        var depart = new DepotDeparts(_db).ParId(demande.DepartId);
        if (depart == null) return VenteResultat.Echec("Départ introuvable.");
        if (depart.Statut != StatutDepart.Ouvert) return VenteResultat.Echec("Ce départ est clôturé : la vente est fermée.");
        var regles = _parametres.Lire();

        // Promotion (créée par l'admin) : vérifiée AVANT d'ouvrir la transaction.
        // Sans code, la meilleure promotion en cours pour ce voyage s'applique automatiquement.
        Promotion? promo;
        if (!string.IsNullOrWhiteSpace(demande.CodePromo))
        {
            var (p, erreur) = new DepotCommunication(_db).Verifier(demande.CodePromo, depart, maintenant);
            if (erreur != null) return VenteResultat.Echec(erreur);
            promo = p;
        }
        else promo = new DepotCommunication(_db).PromoAuto(depart, maintenant);

        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        try
        {
            // 1. Chaque siège doit être verrouillé PAR MOI (et pas expiré), puis il passe à « Vendu »
            foreach (var p in demande.Passagers)
            {
                string condition = exigerVerrou
                    ? "Statut = 1 AND VerrouilleePar = $u AND VerrouilleeJusqua >= $m"
                    : "(Statut = 0 OR (Statut = 1 AND VerrouilleePar = $u))";
                int ok = Executer(c, $"UPDATE PlacesDepart SET Statut = 2, VerrouilleeJusqua = NULL WHERE DepartId = $d AND Numero = $n AND {condition}",
                    tx, ("$d", depart.Id), ("$n", p.Siege), ("$u", demande.ProprietaireVerrou ?? demande.VendeurId ?? 0), ("$m", Texte(maintenant)));
                if (ok != 1)
                {
                    tx.Rollback();
                    return VenteResultat.Echec($"Le siège {p.Siege} n'est plus disponible (délai de 15 min dépassé ou pris par un autre guichet).");
                }
            }

            // 2. Le client (retrouvé par son téléphone, sinon créé) = celui qui paie : le 1er passager
            var payeur = demande.Passagers[0];
            int clientId = demande.ClientId
                ?? (int)Scalaire(c, "SELECT Id FROM Clients WHERE Telephone = $t LIMIT 1", tx, ("$t", payeur.Telephone.Trim()));
            if (clientId == 0)
            {
                Executer(c, "INSERT INTO Clients (Nom, Telephone, NumeroCni) VALUES ($n, $t, $c)", tx,
                    ("$n", payeur.Nom.Trim()), ("$t", payeur.Telephone.Trim()), ("$c", payeur.Cni.Trim()));
                clientId = DernierId(c, tx);
            }

            // 3. Calcul du montant : billets (- promotion, puis - fidélité sur le billet du client) + frais de bagages.
            //    La fidélité se calcule avec les points AVANT cet achat : -50 % au palier 1, gratuit au palier 2.
            int remiseFidelite = Tarifs.RemiseFidelite(DepotClients.Points(c, tx, clientId, regles), regles);
            int prixNormal = Tarifs.PrixBillet(depart.Ligne!, depart.Classe);
            int prix = Tarifs.PrixRemise(prixNormal, promo?.Pourcent ?? 0);                     // prix de chaque billet après la promo
            int prixClient = Tarifs.PrixAvecRemises(prixNormal, promo?.Pourcent ?? 0, remiseFidelite);   // le 1er billet = celui du client
            int remiseTotale = (prixNormal - prix) * demande.Passagers.Count + (prix - prixClient);
            string? libelleRemise = string.Join("+", new[] { promo?.Code, remiseFidelite == 100 ? "FIDELITE-GRATUIT" : remiseFidelite > 0 ? $"FIDELITE{remiseFidelite}" : null }.Where(x => x != null));
            if (libelleRemise == "") libelleRemise = null;
            int total = demande.Passagers.Select((p, i) => (i == 0 ? prixClient : prix) + p.Bagages.Sum(kg => Tarifs.FraisBagage(kg, regles))).Sum();

            // En ligne : un code à présenter au guichet, la réservation sera confirmée là-bas.
            // Au guichet : le caissier a vu le client, elle est confirmée tout de suite.
            bool enLigne = demande.Canal == "EnLigne";
            var reservation = new Reservation
            {
                ClientId = clientId, DepartId = depart.Id, Date = maintenant, Statut = StatutReservation.Payee,
                Montant = total, Canal = demande.Canal, VendeurId = demande.VendeurId,
                Code = enLigne ? NouveauCode(c, tx) : "", ConfirmeeLe = enLigne ? null : maintenant
            };
            Executer(c, "INSERT INTO Reservations (ClientId, DepartId, Date, Statut, Montant, Canal, VendeurId, Code, ConfirmeeLe, ConfirmeePar, CodePromo, Remise) VALUES ($c, $d, $dt, $s, $m, $ca, $v, $code, $conf, $confPar, $promo, $remise)", tx,
                ("$promo", libelleRemise), ("$remise", remiseTotale),
                ("$c", clientId), ("$d", depart.Id), ("$dt", Texte(maintenant)), ("$s", (int)reservation.Statut),
                ("$m", total), ("$ca", demande.Canal), ("$v", demande.VendeurId), ("$code", enLigne ? reservation.Code : null),
                ("$conf", enLigne ? null : Texte(maintenant)), ("$confPar", enLigne ? null : demande.VendeurId));
            reservation.Id = DernierId(c, tx);

            // 4. Un billet par passager, et ses bagages (code lié au siège)
            var billets = new List<Billet>();
            var bagages = new List<Bagage>();
            string codeAgence = depart.Ligne!.CodeOrigine;
            int numeroDuJour = (int)Scalaire(c, "SELECT COUNT(*) FROM Billets b JOIN Departs d ON d.Id = b.DepartId WHERE d.AgenceId = $a AND substr(d.DateHeure, 1, 10) = $j",
                tx, ("$a", depart.AgenceId), ("$j", depart.DateHeure.ToString("yyyy-MM-dd")));
            for (int i = 0; i < demande.Passagers.Count; i++)
            {
                var p = demande.Passagers[i];
                int prixBillet = i == 0 ? prixClient : prix;
                numeroDuJour++;
                var billet = new Billet
                {
                    Numero = Codes.NumeroBillet(depart.DateHeure, codeAgence, numeroDuJour),
                    ReservationId = reservation.Id, DepartId = depart.Id, Siege = p.Siege,
                    NomPassager = p.Nom.Trim(), Telephone = p.Telephone.Trim(), Cni = p.Cni.Trim(),
                    Classe = depart.Classe, Prix = prixBillet, Statut = StatutBillet.Valide
                };
                Executer(c, "INSERT INTO Billets (Numero, ReservationId, DepartId, Siege, NomPassager, Telephone, Cni, Classe, Prix, Statut) VALUES ($nu, $r, $d, $s, $n, $t, $c, $cl, $p, $st)", tx,
                    ("$nu", billet.Numero), ("$r", reservation.Id), ("$d", depart.Id), ("$s", p.Siege), ("$n", billet.NomPassager),
                    ("$t", billet.Telephone), ("$c", billet.Cni), ("$cl", (int)billet.Classe), ("$p", prixBillet), ("$st", (int)billet.Statut));
                billet.Id = DernierId(c, tx);
                billets.Add(billet);

                for (int k = 0; k < p.Bagages.Count; k++)
                {
                    var bagage = new Bagage
                    {
                        BilletId = billet.Id, Poids = p.Bagages[k], Frais = Tarifs.FraisBagage(p.Bagages[k], regles),
                        Code = Codes.CodeBagage(depart.Ligne.CodeOrigine, depart.Ligne.CodeDestination, depart.DateHeure, p.Siege, k + 1)
                    };
                    Executer(c, "INSERT INTO Bagages (BilletId, Code, Poids, Frais) VALUES ($b, $c, $p, $f)", tx,
                        ("$b", billet.Id), ("$c", bagage.Code), ("$p", bagage.Poids), ("$f", bagage.Frais));
                    bagage.Id = DernierId(c, tx);
                    bagages.Add(bagage);
                }
            }

            // 5. Le paiement, puis l'audit
            Executer(c, "INSERT INTO Paiements (ReservationId, Montant, Moyen, Type, Reference, Date) VALUES ($r, $m, $mo, $t, $re, $d)", tx,
                ("$r", reservation.Id), ("$m", total), ("$mo", (int)demande.Moyen), ("$t", (int)TypePaiement.Encaissement),
                ("$re", ModePaiement.Pour(demande.Moyen).Reference(reservation.Id)), ("$d", Texte(maintenant)));
            if (demande.VendeurId is int vendeur)
                DepotAudit.Ajouter(c, tx, vendeur,
                    $"Vente {string.Join(", ", billets.Select(b => b.Numero))} · sièges {string.Join(", ", billets.Select(b => b.Siege))}",
                    $"{depart.Ligne} {depart.DateHeure:HH:mm} · {Tarifs.Fcfa(total)} · {ModePaiement.Pour(demande.Moyen).Libelle}", maintenant);

            // Liste d'attente : si ce client attendait une place sur ce voyage, il est servi
            DepotAttente.MarquerServie(c, tx, clientId, depart.Id);

            tx.Commit();
            return new VenteResultat(true, "", reservation, billets, bagages);
        }
        catch (Exception ex)
        {
            tx.Rollback();
            return VenteResultat.Echec("Erreur pendant la vente : " + ex.Message);
        }
    }

    /// <summary>Un code de réservation de 6 caractères, sans lettres qui se confondent (pas de O/0, I/1).</summary>
    internal static string NouveauCode(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction tx)
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        while (true)
        {
            string code = new(Enumerable.Range(0, 6).Select(_ => alphabet[System.Security.Cryptography.RandomNumberGenerator.GetInt32(alphabet.Length)]).ToArray());
            if (Scalaire(c, "SELECT COUNT(*) FROM Reservations WHERE Code = $c", tx, ("$c", code)) == 0) return code;
        }
    }
}
