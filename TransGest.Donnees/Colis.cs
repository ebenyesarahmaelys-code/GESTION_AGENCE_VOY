using MySqlConnector;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// >>> FONCTIONNALITE : ENVOI DE COLIS
/// 1. Le caissier enregistre le colis (expéditeur, destinataire, poids → prix) et le met sur un départ : étiquette avec un code.
/// 2. Le contrôleur coche les colis chargés dans la soute, puis appuie sur GO : les colis cochés partent avec le car,
///    les autres passent automatiquement sur le départ suivant de la même ligne.
/// 3. Le chef d'agence confirme l'arrivée du car : les colis sont « arrivés ».
/// 4. Le destinataire retire le colis au guichet avec le code et sa CNI.
/// À chaque étape, l'expéditeur et le destinataire sont prévenus par e-mail (envoyé par l'application, voir Courriel).
/// </summary>
public class DepotColis
{
    private readonly BaseDeDonnees _db;
    public DepotColis(BaseDeDonnees db) => _db = db;

    private const string Select = """
        SELECT k.Id, k.Code, k.DepartId, k.ExpNom, k.ExpTelephone, IFNULL(k.ExpEmail, ''), IFNULL(k.ExpCni, ''),
               k.DestNom, k.DestTelephone, IFNULL(k.DestEmail, ''), k.Contenu, k.Poids, k.Valeur, k.Fragile, k.Prix, k.Moyen,
               k.Statut, k.Charge, k.CreeLe, k.ArriveLe, k.RetireLe, ao.Ville || ' → ' || ad.Ville, d.DateHeure, ad.Ville
        FROM Colis k JOIN Departs d ON d.Id = k.DepartId JOIN Lignes l ON l.Id = d.LigneId
        JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
        """;

    private static List<Colis> Lire(MySqlConnection c, MySqlTransaction? tx, string where, params (string, object?)[] p)
    {
        using var cmd = Commande(c, Select + " " + where, tx, p);
        var liste = new List<Colis>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Colis
            {
                Id = r.GetInt32(0), Code = r.GetString(1), DepartId = r.GetInt32(2),
                ExpediteurNom = r.GetString(3), ExpediteurTelephone = r.GetString(4), ExpediteurEmail = r.GetString(5), ExpediteurCni = r.GetString(6),
                DestinataireNom = r.GetString(7), DestinataireTelephone = r.GetString(8), DestinataireEmail = r.GetString(9),
                Contenu = r.GetString(10), Poids = r.GetDouble(11), Valeur = r.GetInt32(12), Fragile = r.GetInt32(13) == 1,
                Prix = r.GetInt32(14), Moyen = (MoyenPaiement)r.GetInt32(15), Statut = (StatutColis)r.GetInt32(16), Charge = r.GetInt32(17) == 1,
                CreeLe = Date(r.GetString(18)), ArriveLe = r.IsDBNull(19) ? null : Date(r.GetString(19)),
                RetireLe = r.IsDBNull(20) ? null : Date(r.GetString(20)),
                Trajet = r.GetString(21), DateDepart = Date(r.GetString(22)), Destination = r.GetString(23)
            });
        return liste;
    }

    /// <summary>Enregistre un colis et le met sur un départ. Renvoie le colis créé (avec son code et son prix), ou l'erreur.</summary>
    public (Colis? Colis, string? Erreur) Enregistrer(Colis k, int caissierId, DateTime maintenant)
    {
        if (string.IsNullOrWhiteSpace(k.ExpediteurNom) || string.IsNullOrWhiteSpace(k.ExpediteurTelephone)) return (null, "Nom et téléphone de l'expéditeur obligatoires.");
        if (string.IsNullOrWhiteSpace(k.DestinataireNom) || string.IsNullOrWhiteSpace(k.DestinataireTelephone)) return (null, "Nom et téléphone du destinataire obligatoires.");
        if (string.IsNullOrWhiteSpace(k.Contenu)) return (null, "Indiquez le contenu du colis.");
        if (k.Poids <= 0 || k.Poids > 200) return (null, "Le poids va de 0,1 à 200 kg.");
        foreach (var email in new[] { k.ExpediteurEmail, k.DestinataireEmail })
            if (email.Trim() != "" && !System.Text.RegularExpressions.Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return (null, $"Adresse e-mail invalide : {email}.");

        var regles = new DepotParametres(_db).Lire();
        using var c = _db.Ouvrir();
        long statutDepart = Scalaire(c, "SELECT Statut FROM Departs WHERE Id = $d", null, ("$d", k.DepartId));
        if (Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE Id = $d", null, ("$d", k.DepartId)) == 0) return (null, "Choisissez le départ du colis.");
        if (statutDepart >= (int)StatutDepart.Parti) return (null, "Ce car est déjà parti : choisissez un autre départ.");

        string code;
        do code = "COL-" + System.Security.Cryptography.RandomNumberGenerator.GetInt32(1000, 10000);
        while (Scalaire(c, "SELECT COUNT(*) FROM Colis WHERE Code = $c", null, ("$c", code)) > 0);
        int prix = Tarifs.PrixColis(k.Poids, regles);

        using var tx = c.BeginTransaction();
        Executer(c, """
            INSERT INTO Colis (Code, DepartId, ExpNom, ExpTelephone, ExpEmail, ExpCni, DestNom, DestTelephone, DestEmail,
                               Contenu, Poids, Valeur, Fragile, Prix, Moyen, Statut, Charge, CreeLe, CreePar)
            VALUES ($code, $d, $en, $et, $ee, $ec, $dn, $dt, $de, $co, $po, $va, $fr, $pr, $mo, 0, 0, $le, $u)
            """, tx,
            ("$code", code), ("$d", k.DepartId), ("$en", k.ExpediteurNom.Trim()), ("$et", k.ExpediteurTelephone.Trim()), ("$ee", k.ExpediteurEmail.Trim()),
            ("$ec", k.ExpediteurCni.Trim()), ("$dn", k.DestinataireNom.Trim()), ("$dt", k.DestinataireTelephone.Trim()), ("$de", k.DestinataireEmail.Trim()),
            ("$co", k.Contenu.Trim()), ("$po", k.Poids), ("$va", k.Valeur), ("$fr", k.Fragile ? 1 : 0), ("$pr", prix), ("$mo", (int)k.Moyen),
            ("$le", Texte(maintenant)), ("$u", caissierId));
        int id = DernierId(c, tx);
        DepotAudit.Ajouter(c, tx, caissierId, $"Colis enregistré {code}", $"{k.Poids:0.#} kg · {Tarifs.Fcfa(prix)}", maintenant);
        tx.Commit();
        return (Lire(c, null, "WHERE k.Id = $id", ("$id", id)).First(), null);
    }

    /// <summary>Les colis d'un départ (écran du contrôleur).</summary>
    public List<Colis> DuDepart(int departId)
    {
        using var c = _db.Ouvrir();
        return Lire(c, null, "WHERE k.DepartId = $d ORDER BY k.Id", ("$d", departId));
    }

    /// <summary>Les colis récents de l'agence (écran du caissier) : enregistrés, en route, arrivés, retirés.</summary>
    public List<Colis> Recents(int agenceId, int jours = 14)
    {
        using var c = _db.Ouvrir();
        return Lire(c, null, "WHERE d.AgenceId = $a AND k.CreeLe >= $du ORDER BY k.Id DESC LIMIT 300",
            ("$a", agenceId), ("$du", Texte(DateTime.Today.AddDays(-jours))));
    }

    public Colis? ParCode(string code)
    {
        using var c = _db.Ouvrir();
        return Lire(c, null, "WHERE k.Code = $c", ("$c", code.Trim().ToUpperInvariant())).FirstOrDefault();
    }

    /// <summary>Le contrôleur coche (ou décoche) un colis : il est dans la soute.</summary>
    public void Cocher(int colisId, bool charge)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Colis SET Charge = $ch WHERE Id = $id AND Statut = 0", null, ("$ch", charge ? 1 : 0), ("$id", colisId));
    }

    /// <summary>Retrait au guichet : le code et la CNI du destinataire. Renvoie le colis retiré, ou l'erreur.</summary>
    public (Colis? Colis, string? Erreur) Retirer(string code, string cni, int caissierId, DateTime maintenant)
    {
        var k = ParCode(code);
        if (k == null) return (null, "Aucun colis avec ce code.");
        if (k.Statut == StatutColis.Retire) return (null, $"Le colis {k.Code} a déjà été retiré le {k.RetireLe:dd/MM à HH:mm}.");
        if (k.Statut != StatutColis.Arrive) return (null, $"Le colis {k.Code} n'est pas encore arrivé ({(k.Statut == StatutColis.EnRoute ? "il est en route" : "il n'est pas encore parti")}).");
        if (string.IsNullOrWhiteSpace(cni)) return (null, "Vérifiez et saisissez la CNI de la personne qui retire le colis.");
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Colis SET Statut = $s, RetireLe = $d, RetirePar = $u, RetraitCni = $cni WHERE Id = $id", null,
            ("$s", (int)StatutColis.Retire), ("$d", Texte(maintenant)), ("$u", caissierId), ("$cni", cni.Trim()), ("$id", k.Id));
        DepotAudit.Ajouter(c, null, caissierId, $"Colis retiré {k.Code}", $"CNI {cni.Trim()}", maintenant);
        k.Statut = StatutColis.Retire; k.RetireLe = maintenant;
        return (k, null);
    }

    // ------------------------------------------------------------------
    // Appelés par le GO du contrôleur et l'arrivée confirmée par le chef (voir DepotSuivi)
    // ------------------------------------------------------------------

    /// <summary>
    /// GO : les colis cochés partent (« en route »). Les autres passent sur le départ suivant de la même ligne
    /// (le prochain qui n'est pas encore parti) ; s'il n'y en a pas, ils restent à la gare sur ce départ.
    /// </summary>
    internal static (List<Colis> Partis, List<Colis> Reportes) Partir(MySqlConnection c, MySqlTransaction tx, int departId, DateTime maintenant)
    {
        var tous = Lire(c, tx, "WHERE k.DepartId = $d AND k.Statut = 0", ("$d", departId));
        var partis = tous.Where(k => k.Charge).ToList();
        var reportes = tous.Where(k => !k.Charge).ToList();
        foreach (var k in partis)
            Executer(c, "UPDATE Colis SET Statut = $s, ParLe = $m WHERE Id = $id", tx, ("$s", (int)StatutColis.EnRoute), ("$m", Texte(maintenant)), ("$id", k.Id));
        if (reportes.Count > 0)
        {
            long suivant = Scalaire(c, """
                SELECT d2.Id FROM Departs d1 JOIN Departs d2 ON d2.LigneId = d1.LigneId
                WHERE d1.Id = $d AND d2.Id <> d1.Id AND d2.DateHeure > d1.DateHeure AND d2.Statut < $parti
                ORDER BY d2.DateHeure LIMIT 1
                """, tx, ("$d", departId), ("$parti", (int)StatutDepart.Parti));
            if (suivant > 0)
                foreach (var k in reportes)
                    Executer(c, "UPDATE Colis SET DepartId = $n WHERE Id = $id", tx, ("$n", suivant), ("$id", k.Id));
            var dateSuivant = suivant > 0 ? Commande(c, "SELECT DateHeure FROM Departs WHERE Id = $d", tx, ("$d", suivant)).ExecuteScalar() as string : null;
            foreach (var k in reportes) k.DateDepart = dateSuivant == null ? DateTime.MinValue : Date(dateSuivant);
        }
        return (partis, reportes);
    }

    /// <summary>Arrivée confirmée : les colis en route de ce départ sont « arrivés ».</summary>
    internal static List<Colis> Arriver(MySqlConnection c, MySqlTransaction tx, int departId, DateTime maintenant)
    {
        var enRoute = Lire(c, tx, "WHERE k.DepartId = $d AND k.Statut = $s", ("$d", departId), ("$s", (int)StatutColis.EnRoute));
        foreach (var k in enRoute)
            Executer(c, "UPDATE Colis SET Statut = $s, ArriveLe = $m WHERE Id = $id", tx, ("$s", (int)StatutColis.Arrive), ("$m", Texte(maintenant)), ("$id", k.Id));
        foreach (var k in enRoute) { k.Statut = StatutColis.Arrive; k.ArriveLe = maintenant; }
        return enRoute;
    }
}
