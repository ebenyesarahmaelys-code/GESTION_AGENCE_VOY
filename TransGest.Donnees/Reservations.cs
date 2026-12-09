using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Une réservation faite en ligne, vue par le caissier quand le client se présente au guichet.</summary>
public record ReservationEnLigne(int Id, string Code, string Client, string Telephone, int DepartId, string Trajet, DateTime Depart,
    int Montant, DateTime? ConfirmeeLe, string ConfirmeePar, List<Billet> Billets);

/// <summary>
/// Le guichet après la vente :
/// - CONFIRMER une réservation en ligne (le client montre son code, le caissier vérifie la CNI, pèse les bagages,
///   puis remet le vrai billet) ;
/// - ANNULER un billet (remboursement de 90 % avant le départ, la place redevient libre) ;
/// - REPORTER un billet sur un autre voyage de la même ligne et de la même classe (pénalité 10 %).
/// </summary>
public class DepotReservations
{
    private readonly BaseDeDonnees _db;
    private readonly DepotParametres _parametres;
    public DepotReservations(BaseDeDonnees db) { _db = db; _parametres = new DepotParametres(db); }

    // ------------------------------------------------------------------
    // Réservations en ligne à confirmer
    // ------------------------------------------------------------------

    /// <summary>
    /// Les réservations en ligne des voyages de l'agence (pas encore partis), retrouvées par code, nom, téléphone
    /// ou n° de billet. Texte vide : les réservations encore à confirmer.
    /// </summary>
    public List<ReservationEnLigne> Rechercher(int agenceId, string texte, DateTime maintenant)
    {
        texte = texte.Trim();
        string code = CodeNettoye(texte);
        using var c = _db.Ouvrir();
        var ids = new List<int>();
        using (var cmd = Commande(c, """
            SELECT DISTINCT r.Id FROM Reservations r
            JOIN Departs d ON d.Id = r.DepartId
            LEFT JOIN Clients cl ON cl.Id = r.ClientId
            LEFT JOIN Billets b ON b.ReservationId = r.Id
            WHERE r.Canal = 'EnLigne' AND d.AgenceId = $a AND d.DateHeure > $limite AND r.Statut <> 2
              AND (($t = '' AND r.ConfirmeeLe IS NULL)
                   OR UPPER(r.Code) = $code OR cl.Nom LIKE $like OR REPLACE(cl.Telephone, ' ', '') LIKE $like
                   OR b.Numero LIKE $like OR b.NomPassager LIKE $like)
            ORDER BY d.DateHeure LIMIT 100
            """, null, ("$a", agenceId), ("$limite", Texte(maintenant.AddHours(-2))), ("$t", texte), ("$code", code), ("$like", "%" + texte.Replace(" ", "") + "%")))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) ids.Add(r.GetInt32(0));
        return ids.Select(id => Lire(c, id)).Where(x => x != null).Select(x => x!).ToList();
    }

    /// <summary>Le code tel que le client le dicte : on enlève espaces et tirets, on met en majuscules (ex. « ab 12-cd » → AB12CD).</summary>
    private static string CodeNettoye(string texte) => texte.Replace(" ", "").Replace("-", "").ToUpperInvariant();

    /// <summary>
    /// Quand la recherche ne trouve rien à ce guichet : explique pourquoi si le texte est un code de réservation qui existe
    /// (départ d'un autre poste, voyage déjà parti, réservation annulée). Renvoie null si le code n'existe pas du tout.
    /// </summary>
    public string? PourquoiIntrouvable(int agenceId, string texte, DateTime maintenant)
    {
        string code = CodeNettoye(texte);
        if (code.Length == 0) return null;
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT d.AgenceId, a.Nom, d.DateHeure, r.Statut FROM Reservations r
            JOIN Departs d ON d.Id = r.DepartId JOIN Agences a ON a.Id = d.AgenceId
            WHERE r.Canal = 'EnLigne' AND UPPER(r.Code) = $code
            """, null, ("$code", code));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        if (r.GetInt32(3) == 2) return $"La réservation {code} a été annulée par le client.";
        if (r.GetInt32(0) != agenceId) return $"La réservation {code} concerne un départ du poste de {r.GetString(1)} : elle se confirme au guichet de ce poste.";
        if (Date(r.GetString(2)) <= maintenant.AddHours(-2)) return $"Le voyage de la réservation {code} est déjà parti ({Date(r.GetString(2)):dd/MM à HH:mm}).";
        return null;
    }

    private static ReservationEnLigne? Lire(MySqlConnector.MySqlConnection c, int id)
    {
        ReservationEnLigne? res = null;
        using (var cmd = Commande(c, """
            SELECT r.Id, IFNULL(r.Code, ''), IFNULL(cl.Nom, ''), IFNULL(cl.Telephone, ''), d.Id, ao.Ville || ' → ' || ad.Ville, d.DateHeure,
                   r.Montant, r.ConfirmeeLe, IFNULL(u.Nom, '')
            FROM Reservations r JOIN Departs d ON d.Id = r.DepartId JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            LEFT JOIN Clients cl ON cl.Id = r.ClientId LEFT JOIN Utilisateurs u ON u.Id = r.ConfirmeePar
            WHERE r.Id = $id
            """, null, ("$id", id)))
        using (var r = cmd.ExecuteReader())
            if (r.Read())
                res = new ReservationEnLigne(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetInt32(4), r.GetString(5),
                    Date(r.GetString(6)), r.GetInt32(7), r.IsDBNull(8) ? null : Date(r.GetString(8)), r.GetString(9), new());
        if (res == null) return null;
        using (var cmd = Commande(c, "SELECT Id, Numero, Siege, NomPassager, IFNULL(Telephone, ''), IFNULL(Cni, ''), Classe, Prix, Statut, DepartId FROM Billets WHERE ReservationId = $r ORDER BY Siege", null, ("$r", id)))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                res.Billets.Add(new Billet
                {
                    Id = r.GetInt32(0), Numero = r.GetString(1), Siege = r.GetInt32(2), NomPassager = r.GetString(3), Telephone = r.GetString(4),
                    Cni = r.GetString(5), Classe = (Classe)r.GetInt32(6), Prix = r.GetInt32(7), Statut = (StatutBillet)r.GetInt32(8),
                    DepartId = r.GetInt32(9), ReservationId = id
                });
        return res;
    }

    /// <summary>
    /// Confirme la réservation : CNI mises à jour (vérifiées par le caissier), bagages pesés et excédent encaissé.
    /// Renvoie les bagages créés (pour imprimer les étiquettes) ou un message d'erreur.
    /// </summary>
    public (string? Erreur, List<Bagage> Bagages) Confirmer(int reservationId, Dictionary<int, (string Cni, double? Poids)> passagers,
        int caissierId, MoyenPaiement moyenExcedent, DateTime maintenant)
    {
        var regles = _parametres.Lire();
        using var c = _db.Ouvrir();
        var res = Lire(c, reservationId);
        if (res == null) return ("Réservation introuvable.", new());
        if (res.ConfirmeeLe != null) return ($"Cette réservation a déjà été confirmée le {res.ConfirmeeLe:dd/MM à HH:mm} par {res.ConfirmeePar}.", new());

        var depart = new DepotDeparts(_db).ParId(res.DepartId)!;
        var bagages = new List<Bagage>();
        using var tx = c.BeginTransaction();
        int excedent = 0;
        foreach (var b in res.Billets.Where(b => b.Statut == StatutBillet.Valide))
        {
            if (!passagers.TryGetValue(b.Id, out var p)) continue;
            Executer(c, "UPDATE Billets SET Cni = $c WHERE Id = $b", tx, ("$c", p.Cni.Trim()), ("$b", b.Id));
            if (p.Poids is double kg && kg > 0)
            {
                var bagage = new Bagage
                {
                    BilletId = b.Id, Poids = kg, Frais = Tarifs.FraisBagage(kg, regles),
                    Code = Codes.CodeBagage(depart.Ligne!.CodeOrigine, depart.Ligne.CodeDestination, depart.DateHeure, b.Siege, 1)
                };
                Executer(c, "INSERT INTO Bagages (BilletId, Code, Poids, Frais) VALUES ($b, $c, $p, $f)", tx,
                    ("$b", b.Id), ("$c", bagage.Code), ("$p", kg), ("$f", bagage.Frais));
                bagage.Id = DernierId(c, tx);
                bagages.Add(bagage);
                excedent += bagage.Frais;
            }
        }
        if (excedent > 0)
            Executer(c, "INSERT INTO Paiements (ReservationId, Montant, Moyen, Type, Reference, Date) VALUES ($r, $m, $mo, 0, $re, $d)", tx,
                ("$r", reservationId), ("$m", excedent), ("$mo", (int)moyenExcedent), ("$re", $"BAG-{reservationId:00000}"), ("$d", Texte(maintenant)));
        Executer(c, "UPDATE Reservations SET ConfirmeeLe = $d, ConfirmeePar = $u, Montant = Montant + $e WHERE Id = $r", tx,
            ("$d", Texte(maintenant)), ("$u", caissierId), ("$e", excedent), ("$r", reservationId));
        int? clientId = Commande(c, "SELECT ClientId FROM Reservations WHERE Id = $r", tx, ("$r", reservationId)).ExecuteScalar() is long cl ? (int)cl : null;
        if (clientId != null)
            DepotCommunication.Notifier(c, tx, $"Client:{clientId}", "Réservation confirmée",
                $"Votre réservation {res.Code} ({res.Trajet}, {res.Depart:dd/MM HH:mm}) est confirmée : bon voyage !", "reservation");
        DepotAudit.Ajouter(c, tx, caissierId, $"Réservation en ligne {res.Code} confirmée", $"{res.Client} · {res.Billets.Count} billet(s)" + (excedent > 0 ? $" · bagages {Tarifs.Fcfa(excedent)}" : ""), maintenant);
        tx.Commit();
        return (null, bagages);
    }

    public ReservationEnLigne? ParId(int reservationId)
    {
        using var c = _db.Ouvrir();
        return Lire(c, reservationId);
    }

    // ------------------------------------------------------------------
    // Annulation
    // ------------------------------------------------------------------

    /// <summary>Ce que rapporterait l'annulation maintenant (pour l'afficher AVANT de confirmer).</summary>
    public int MontantRemboursement(int billetId, DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT b.Prix, d.DateHeure FROM Billets b JOIN Departs d ON d.Id = b.DepartId WHERE b.Id = $b", null, ("$b", billetId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Tarifs.Remboursement(r.GetInt32(0), Date(r.GetString(1)), maintenant, _parametres.Lire()) : 0;
    }

    /// <summary>Annule un billet valide d'un voyage pas encore parti : remboursement, place libérée, audit.</summary>
    public (string? Erreur, int Rembourse) Annuler(int billetId, int? utilisateurId, MoyenPaiement moyen, DateTime maintenant)
    {
        var regles = _parametres.Lire();
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        using (var cmd = Commande(c, "SELECT b.Statut, b.Prix, b.DepartId, b.Siege, b.ReservationId, b.Numero, d.DateHeure FROM Billets b JOIN Departs d ON d.Id = b.DepartId WHERE b.Id = $b", tx, ("$b", billetId)))
        using (var r = cmd.ExecuteReader())
        {
            if (!r.Read()) return ("Billet introuvable.", 0);
            var statut = (StatutBillet)r.GetInt32(0);
            var depart = Date(r.GetString(6));
            if (statut != StatutBillet.Valide) return ("Seul un billet valide (ni utilisé, ni déjà annulé ou reporté) peut être annulé.", 0);
            if (depart <= maintenant) return ("Le car est déjà parti : le billet ne peut plus être annulé.", 0);
            int rembourse = Tarifs.Remboursement(r.GetInt32(1), depart, maintenant, regles);
            int departId = r.GetInt32(2), siege = r.GetInt32(3), reservationId = r.GetInt32(4);
            string numero = r.GetString(5);
            r.Close();

            Executer(c, "UPDATE Billets SET Statut = $s WHERE Id = $b", tx, ("$s", (int)StatutBillet.Annule), ("$b", billetId));
            Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Numero = $n", tx, ("$d", departId), ("$n", siege));
            Executer(c, "INSERT INTO Paiements (ReservationId, Montant, Moyen, Type, Reference, Date) VALUES ($r, $m, $mo, $t, $re, $d)", tx,
                ("$r", reservationId), ("$m", rembourse), ("$mo", (int)moyen), ("$t", (int)TypePaiement.Remboursement), ("$re", $"ANN-{numero}"), ("$d", Texte(maintenant)));
            // Tous les billets de la réservation annulés → la réservation est annulée
            if (Scalaire(c, "SELECT COUNT(*) FROM Billets WHERE ReservationId = $r AND Statut <> $a", tx, ("$r", reservationId), ("$a", (int)StatutBillet.Annule)) == 0)
                Executer(c, "UPDATE Reservations SET Statut = $s WHERE Id = $r", tx, ("$s", (int)StatutReservation.Annulee), ("$r", reservationId));
            if (utilisateurId is int u)
                DepotAudit.Ajouter(c, tx, u, $"Annulation {numero}", $"remboursé {Tarifs.Fcfa(rembourse)}", maintenant);
            if (Commande(c, "SELECT ClientId FROM Reservations WHERE Id = $r", tx, ("$r", reservationId)).ExecuteScalar() is long client)
                DepotCommunication.Notifier(c, tx, $"Client:{client}", "Billet annulé",
                    $"Le billet {numero} est annulé : {Tarifs.Fcfa(rembourse)} remboursés.", "reservation");
            tx.Commit();
            return (null, rembourse);
        }
    }

    // ------------------------------------------------------------------
    // Report
    // ------------------------------------------------------------------

    /// <summary>Les voyages sur lesquels on peut reporter ce billet : même ligne, même classe, pas partis, avec de la place.</summary>
    public List<Depart> VoyagesPourReport(int billetId, DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT d2.Id FROM Billets b JOIN Departs d ON d.Id = b.DepartId
            JOIN Departs d2 ON d2.LigneId = d.LigneId AND d2.Id <> d.Id AND d2.Statut = 0 AND d2.DateHeure > $m
            JOIN Vehicules v2 ON v2.Id = d2.VehiculeId
            WHERE b.Id = $b AND v2.Classe = b.Classe
              AND EXISTS (SELECT 1 FROM PlacesDepart p WHERE p.DepartId = d2.Id AND p.Statut = 0)
            ORDER BY d2.DateHeure LIMIT 30
            """, null, ("$b", billetId), ("$m", Texte(maintenant)));
        var ids = new List<int>();
        using (var r = cmd.ExecuteReader()) while (r.Read()) ids.Add(r.GetInt32(0));
        var depot = new DepotDeparts(_db);
        return ids.Select(depot.ParId).Where(d => d != null).Select(d => d!).ToList();
    }

    /// <summary>
    /// Reporte le billet : l'ancien passe à « Reporté » et sa place est libérée ; un NOUVEAU billet est créé sur le
    /// nouveau voyage (nouveau numéro, nouveau siège) ; les bagages suivent avec un nouveau code ; la pénalité est encaissée.
    /// </summary>
    public (string? Erreur, Billet? Nouveau, List<Bagage> Bagages, int Penalite) Reporter(int billetId, int nouveauDepartId, int nouveauSiege,
        int? utilisateurId, MoyenPaiement moyen, DateTime maintenant)
    {
        var regles = _parametres.Lire();
        var depots = new DepotDeparts(_db);
        var nouveauDepart = depots.ParId(nouveauDepartId);
        if (nouveauDepart == null || nouveauDepart.Statut != StatutDepart.Ouvert || nouveauDepart.DateHeure <= maintenant)
            return ("Ce voyage n'est plus en vente.", null, new(), 0);

        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        Billet ancien;
        DateTime ancienDepart;
        using (var cmd = Commande(c, "SELECT b.Statut, b.Prix, b.DepartId, b.Siege, b.ReservationId, b.Numero, b.NomPassager, IFNULL(b.Telephone, ''), IFNULL(b.Cni, ''), b.Classe, d.DateHeure, d.LigneId FROM Billets b JOIN Departs d ON d.Id = b.DepartId WHERE b.Id = $b", tx, ("$b", billetId)))
        using (var r = cmd.ExecuteReader())
        {
            if (!r.Read()) return ("Billet introuvable.", null, new(), 0);
            ancien = new Billet
            {
                Id = billetId, Statut = (StatutBillet)r.GetInt32(0), Prix = r.GetInt32(1), DepartId = r.GetInt32(2), Siege = r.GetInt32(3),
                ReservationId = r.GetInt32(4), Numero = r.GetString(5), NomPassager = r.GetString(6), Telephone = r.GetString(7), Cni = r.GetString(8),
                Classe = (Classe)r.GetInt32(9)
            };
            ancienDepart = Date(r.GetString(10));
            if (r.GetInt32(11) != nouveauDepart.LigneId) return ("Le report se fait sur la même ligne.", null, new(), 0);
        }
        if (ancien.Statut != StatutBillet.Valide) return ("Seul un billet valide peut être reporté.", null, new(), 0);
        if (ancienDepart <= maintenant) return ("Le car est déjà parti : trop tard pour reporter.", null, new(), 0);
        if (ancien.Classe != nouveauDepart.Classe) return ("Le report se fait dans la même classe (Standard ou VIP).", null, new(), 0);

        // La nouvelle place doit être libre (mise à jour atomique : deux guichets ne peuvent pas la prendre en même temps)
        if (Executer(c, "UPDATE PlacesDepart SET Statut = 2, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Numero = $n AND Statut = 0", tx,
                ("$d", nouveauDepartId), ("$n", nouveauSiege)) != 1)
            return ($"Le siège {nouveauSiege} n'est plus libre.", null, new(), 0);
        Executer(c, "UPDATE PlacesDepart SET Statut = 0 WHERE DepartId = $d AND Numero = $n", tx, ("$d", ancien.DepartId), ("$n", ancien.Siege));
        Executer(c, "UPDATE Billets SET Statut = $s WHERE Id = $b", tx, ("$s", (int)StatutBillet.Reporte), ("$b", billetId));

        int numeroDuJour = (int)Scalaire(c, "SELECT COUNT(*) FROM Billets b JOIN Departs d ON d.Id = b.DepartId WHERE d.AgenceId = $a AND substr(d.DateHeure, 1, 10) = $j",
            tx, ("$a", nouveauDepart.AgenceId), ("$j", nouveauDepart.DateHeure.ToString("yyyy-MM-dd"))) + 1;
        var nouveau = new Billet
        {
            Numero = Codes.NumeroBillet(nouveauDepart.DateHeure, nouveauDepart.Ligne!.CodeOrigine, numeroDuJour),
            ReservationId = ancien.ReservationId, DepartId = nouveauDepartId, Siege = nouveauSiege, NomPassager = ancien.NomPassager,
            Telephone = ancien.Telephone, Cni = ancien.Cni, Classe = ancien.Classe, Prix = ancien.Prix, Statut = StatutBillet.Valide
        };
        Executer(c, "INSERT INTO Billets (Numero, ReservationId, DepartId, Siege, NomPassager, Telephone, Cni, Classe, Prix, Statut) VALUES ($nu, $r, $d, $s, $n, $t, $c, $cl, $p, 0)", tx,
            ("$nu", nouveau.Numero), ("$r", nouveau.ReservationId), ("$d", nouveauDepartId), ("$s", nouveauSiege), ("$n", nouveau.NomPassager),
            ("$t", nouveau.Telephone), ("$c", nouveau.Cni), ("$cl", (int)nouveau.Classe), ("$p", nouveau.Prix));
        nouveau.Id = DernierId(c, tx);

        // Les bagages suivent le passager, avec un code qui correspond au nouveau voyage et au nouveau siège
        var bagages = new List<Bagage>();
        var anciensBagages = new List<(int Id, double Poids, int Frais)>();
        using (var cmd = Commande(c, "SELECT Id, Poids, Frais FROM Bagages WHERE BilletId = $b ORDER BY Id", tx, ("$b", billetId)))
        using (var r = cmd.ExecuteReader()) while (r.Read()) anciensBagages.Add((r.GetInt32(0), r.GetDouble(1), r.GetInt32(2)));
        for (int i = 0; i < anciensBagages.Count; i++)
        {
            var g = anciensBagages[i];
            string code = Codes.CodeBagage(nouveauDepart.Ligne.CodeOrigine, nouveauDepart.Ligne.CodeDestination, nouveauDepart.DateHeure, nouveauSiege, i + 1);
            Executer(c, "UPDATE Bagages SET BilletId = $n, Code = $c WHERE Id = $id", tx, ("$n", nouveau.Id), ("$c", code), ("$id", g.Id));
            bagages.Add(new Bagage { Id = g.Id, BilletId = nouveau.Id, Code = code, Poids = g.Poids, Frais = g.Frais });
        }

        int penalite = Tarifs.PenaliteReport(ancien.Prix, regles);
        if (penalite > 0)
            Executer(c, "INSERT INTO Paiements (ReservationId, Montant, Moyen, Type, Reference, Date) VALUES ($r, $m, $mo, $t, $re, $d)", tx,
                ("$r", ancien.ReservationId), ("$m", penalite), ("$mo", (int)moyen), ("$t", (int)TypePaiement.Penalite), ("$re", $"REP-{ancien.Numero}"), ("$d", Texte(maintenant)));
        if (utilisateurId is int u)
            DepotAudit.Ajouter(c, tx, u, $"Report {ancien.Numero} → {nouveau.Numero}", $"{nouveauDepart.DateHeure:dd/MM HH:mm} · siège {nouveauSiege} · pénalité {Tarifs.Fcfa(penalite)}", maintenant);
        tx.Commit();
        return (null, nouveau, bagages, penalite);
    }
}
