using MySqlConnector;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Connexion des employés : vérifie le mot de passe et charge les rôles + l'agence.</summary>
public class DepotUtilisateurs
{
    private readonly BaseDeDonnees _db;
    public DepotUtilisateurs(BaseDeDonnees db) => _db = db;

    /// <summary>Renvoie l'utilisateur si identifiant + mot de passe sont bons et que le compte est actif, sinon null.</summary>
    public Utilisateur? Connecter(string login, string motDePasse)
    {
        using var c = _db.Ouvrir();
        var u = Lire(c, "WHERE u.Login = $login", ("$login", login.Trim().ToLowerInvariant()));
        if (u == null || !u.Actif) return null;
        return MotDePasse.Verifier(motDePasse, u.MotDePasseHash, u.Sel) ? u : null;
    }

    public Utilisateur? ParLogin(string login)
    {
        using var c = _db.Ouvrir();
        return Lire(c, "WHERE u.Login = $login", ("$login", login));
    }

    private static Utilisateur? Lire(MySqlConnection c, string where, params (string, object?)[] p)
    {
        using var cmd = Commande(c, $"""
            SELECT u.Id, u.Nom, u.Login, u.MotDePasseHash, u.Sel, u.AgenceId, u.Actif, a.Nom, a.Ville, a.Code
            FROM Utilisateurs u JOIN Agences a ON a.Id = u.AgenceId {where}
            """, null, p);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var u = new Utilisateur
        {
            Id = r.GetInt32(0), Nom = r.GetString(1), Login = r.GetString(2), MotDePasseHash = r.GetString(3),
            Sel = r.GetString(4), AgenceId = r.GetInt32(5), Actif = r.GetInt32(6) == 1,
            Agence = new Agence { Id = r.GetInt32(5), Nom = r.GetString(7), Ville = r.GetString(8), Code = r.GetString(9) }
        };
        r.Close();
        using var roles = Commande(c, "SELECT Role FROM UtilisateurRoles WHERE UtilisateurId = $id ORDER BY Role", null, ("$id", u.Id));
        using var rr = roles.ExecuteReader();
        while (rr.Read()) u.Roles.Add((Role)rr.GetInt32(0));
        return u;
    }
}

/// <summary>Les départs, les lignes et l'état des places.</summary>
public class DepotDeparts
{
    private readonly BaseDeDonnees _db;
    public DepotDeparts(BaseDeDonnees db) => _db = db;

    internal const string SelectDepart = """
        SELECT d.Id, d.LigneId, d.AgenceId, d.VehiculeId, d.ChauffeurId, d.DateHeure, d.Vague, d.Statut, d.SeuilAlerte,
               l.PrixStandard, l.PrixVip, l.DureeMinutes, ao.Nom, ao.Code, ad.Nom, ad.Code, ao.Ville, ad.Ville,
               v.Immatriculation, v.Modele, v.Classe, v.Capacite, ch.Nom,
               (SELECT COUNT(*) FROM PlacesDepart p WHERE p.DepartId = d.Id AND p.Statut <> 0),
               IFNULL(d.Lettre, ''),
               (SELECT COUNT(*) FROM Billets b WHERE b.DepartId = d.Id AND b.Statut = 1),
               d.ParLe, d.ArriveLe, l.DistanceKm
        FROM Departs d
        JOIN Lignes l ON l.Id = d.LigneId
        JOIN Agences ao ON ao.Id = l.AgenceDepartId
        JOIN Agences ad ON ad.Id = l.AgenceArriveeId
        JOIN Vehicules v ON v.Id = d.VehiculeId
        JOIN Chauffeurs ch ON ch.Id = d.ChauffeurId
        """;

    /// <summary>Les départs d'une agence pour un jour, triés par heure, avec le nombre de places occupées.</summary>
    public List<Depart> DuJour(int agenceId, DateTime jour)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.AgenceId = $a AND d.DateHeure >= $debut AND d.DateHeure < $fin ORDER BY d.DateHeure, d.Vague",
            null, ("$a", agenceId), ("$debut", Texte(jour.Date)), ("$fin", Texte(jour.Date.AddDays(1))));
        return LireDeparts(cmd);
    }

    public Depart? ParId(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.Id = $id", null, ("$id", id));
        return LireDeparts(cmd).FirstOrDefault();
    }

    /// <summary>Pour la CARTE : les voyages entre deux instants (toutes agences si agenceId est null).</summary>
    public List<Depart> Periode(DateTime du, DateTime au, int? agenceId = null)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.DateHeure >= $du AND d.DateHeure < $au AND ($a IS NULL OR d.AgenceId = $a) ORDER BY d.DateHeure",
            null, ("$du", Texte(du)), ("$au", Texte(au)), ("$a", agenceId));
        return LireDeparts(cmd);
    }

    /// <summary>Pour la carte du CLIENT : les voyages où il a un billet valide ou utilisé, entre deux instants.</summary>
    public List<Depart> DuClient(int clientId, DateTime du, DateTime au)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + """
             WHERE d.DateHeure >= $du AND d.DateHeure < $au
               AND d.Id IN (SELECT b.DepartId FROM Billets b JOIN Reservations r ON r.Id = b.ReservationId WHERE r.ClientId = $c AND b.Statut IN (0, 1))
             ORDER BY d.DateHeure
            """, null, ("$du", Texte(du)), ("$au", Texte(au)), ("$c", clientId));
        return LireDeparts(cmd);
    }

    internal static List<Depart> LireDeparts(MySqlCommand cmd)
    {
        var liste = new List<Depart>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            liste.Add(new Depart
            {
                Id = r.GetInt32(0), LigneId = r.GetInt32(1), AgenceId = r.GetInt32(2), VehiculeId = r.GetInt32(3),
                ChauffeurId = r.GetInt32(4), DateHeure = Date(r.GetString(5)), Vague = r.GetInt32(6),
                Statut = (StatutDepart)r.GetInt32(7), SeuilAlerte = r.GetInt32(8),
                Ligne = new Ligne
                {
                    Id = r.GetInt32(1), PrixStandard = r.GetInt32(9), PrixVip = r.GetInt32(10), DureeMinutes = r.GetInt32(11),
                    Origine = r.GetString(16), CodeOrigine = r.GetString(13), Destination = r.GetString(17), CodeDestination = r.GetString(15),
                    DistanceKm = r.GetInt32(28)
                },
                Vehicule = new Vehicule
                {
                    Id = r.GetInt32(3), Immatriculation = r.GetString(18), Modele = r.GetString(19),
                    Classe = (Classe)r.GetInt32(20), Capacite = r.GetInt32(21)
                },
                NomChauffeur = r.GetString(22),
                PlacesOccupees = r.GetInt32(23),
                Lettre = r.GetString(24),
                Embarques = r.GetInt32(25),
                ParLe = r.IsDBNull(26) ? null : Date(r.GetString(26)),
                ArriveLe = r.IsDBNull(27) ? null : Date(r.GetString(27))
            });
        }
        return liste;
    }

    /// <summary>L'état de chaque place d'un départ (libre / verrouillée / vendue).</summary>
    public List<PlaceDepart> Places(int departId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT DepartId, Numero, Statut, VerrouilleeJusqua, VerrouilleePar FROM PlacesDepart WHERE DepartId = $d ORDER BY Numero",
            null, ("$d", departId));
        var liste = new List<PlaceDepart>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new PlaceDepart
            {
                DepartId = r.GetInt32(0), Numero = r.GetInt32(1), Statut = (StatutPlace)r.GetInt32(2),
                VerrouilleeJusqua = r.IsDBNull(3) ? null : Date(r.GetString(3)),
                VerrouilleePar = r.IsDBNull(4) ? null : r.GetInt32(4)
            });
        return liste;
    }
}

/// <summary>Les règles tarifaires (réglées par l'administrateur), stockées en clé / valeur.</summary>
public class DepotParametres
{
    private readonly BaseDeDonnees _db;
    public DepotParametres(BaseDeDonnees db) => _db = db;

    public Parametres Lire()
    {
        var p = new Parametres();
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Cle, Valeur FROM Parametres", null);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            int v = r.GetInt32(1);
            switch (r.GetString(0))
            {
                case nameof(Parametres.DureeVerrouMinutes): p.DureeVerrouMinutes = v; break;
                case nameof(Parametres.FranchiseBagageKg): p.FranchiseBagageKg = v; break;
                case nameof(Parametres.FraisBagageExcedent): p.FraisBagageExcedent = v; break;
                case nameof(Parametres.PenaliteReportPourcent): p.PenaliteReportPourcent = v; break;
                case nameof(Parametres.RemboursementPourcent): p.RemboursementPourcent = v; break;
                case nameof(Parametres.FidelitePointsParVoyage): p.FidelitePointsParVoyage = v; break;
                case nameof(Parametres.FidelitePalierReduction): p.FidelitePalierReduction = v; break;
                case nameof(Parametres.FidelitePourcentReduction): p.FidelitePourcentReduction = v; break;
                case nameof(Parametres.FidelitePalierGratuit): p.FidelitePalierGratuit = v; break;
                case nameof(Parametres.ColisForfait): p.ColisForfait = v; break;
                case nameof(Parametres.ColisPrixKg): p.ColisPrixKg = v; break;
            }
        }
        return p;
    }

    public void Enregistrer(Parametres p)
    {
        using var c = _db.Ouvrir();
        foreach (var (cle, valeur) in new (string, int)[]
        {
            (nameof(p.DureeVerrouMinutes), p.DureeVerrouMinutes), (nameof(p.FranchiseBagageKg), p.FranchiseBagageKg),
            (nameof(p.FraisBagageExcedent), p.FraisBagageExcedent), (nameof(p.PenaliteReportPourcent), p.PenaliteReportPourcent),
            (nameof(p.RemboursementPourcent), p.RemboursementPourcent),
            (nameof(p.FidelitePointsParVoyage), p.FidelitePointsParVoyage), (nameof(p.FidelitePalierReduction), p.FidelitePalierReduction),
            (nameof(p.FidelitePourcentReduction), p.FidelitePourcentReduction), (nameof(p.FidelitePalierGratuit), p.FidelitePalierGratuit),
            (nameof(p.ColisForfait), p.ColisForfait), (nameof(p.ColisPrixKg), p.ColisPrixKg)
        })
            Executer(c, "REPLACE INTO Parametres (Cle, Valeur) VALUES ($c, $v)", null, ("$c", cle), ("$v", valeur));
    }
}

/// <summary>Le journal d'audit : chaque action importante y laisse une ligne.</summary>
public class DepotAudit
{
    private readonly BaseDeDonnees _db;
    public DepotAudit(BaseDeDonnees db) => _db = db;

    public void Ajouter(int utilisateurId, string action, string motif = "")
    {
        using var c = _db.Ouvrir();
        Ajouter(c, null, utilisateurId, action, motif, DateTime.Now);
    }

    internal static void Ajouter(MySqlConnection c, MySqlTransaction? tx, int utilisateurId, string action, string motif, DateTime date) =>
        Executer(c, "INSERT INTO Audit (UtilisateurId, Action, Motif, Date) VALUES ($u, $a, $m, $d)", tx,
            ("$u", utilisateurId), ("$a", action), ("$m", motif), ("$d", Texte(date)));

    public List<EntreeAudit> Dernieres(int nombre)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT a.Id, a.UtilisateurId, u.Nom, a.Action, a.Motif, a.Date
            FROM Audit a JOIN Utilisateurs u ON u.Id = a.UtilisateurId ORDER BY a.Id DESC LIMIT $n
            """, null, ("$n", nombre));
        var liste = new List<EntreeAudit>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new EntreeAudit
            {
                Id = r.GetInt32(0), UtilisateurId = r.GetInt32(1), NomUtilisateur = r.GetString(2),
                Action = r.GetString(3), Motif = r.IsDBNull(4) ? "" : r.GetString(4), Date = Date(r.GetString(5))
            });
        return liste;
    }
}
