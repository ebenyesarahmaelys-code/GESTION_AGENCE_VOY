using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Les chiffres d'une période (pour l'assistant et les tableaux de bord).</summary>
public record Bilan(int Billets, int Montant, int Voyages, int Remplissage, int Annulations, int Rembourse, int EnLigne, int AConfirmer);
public record Classement(string Nom, int Billets, int Montant);
public record VoyageAlerte(DateTime Heure, string Ligne, string Agence, int Occupees, int Capacite);

/// <summary>Une prévision : combien de passagers attendre sur une ligne un jour donné, et combien de bus prévoir.</summary>
public record Prevision(DateTime Jour, int LigneId, string Ligne, int Prevus, int BusConseilles, int VoyagesProgrammes, int PlacesProgrammees, string Methode);

/// <summary>
/// Les statistiques calculées à partir des ventes : bilans, classements, alertes et PRÉVISIONS.
/// Prévision = moyenne des passagers des 4 mêmes jours de la semaine précédents (ex. les 4 derniers lundis) ;
/// s'il n'y a pas assez d'historique, moyenne des 14 derniers jours.
/// </summary>
public class DepotStatistiques
{
    private readonly BaseDeDonnees _db;
    public DepotStatistiques(BaseDeDonnees db) => _db = db;

    /// <summary>Capacité moyenne d'un bus, utilisée pour conseiller le nombre de bus (60 si aucun bus).</summary>
    public int CapaciteMoyenne(int? agenceId = null)
    {
        using var c = _db.Ouvrir();
        long cap = Scalaire(c, "SELECT IFNULL(CAST(AVG(Capacite) AS INTEGER), 0) FROM Vehicules WHERE $a IS NULL OR AgenceId = $a", null, ("$a", agenceId));
        return cap > 0 ? (int)cap : 60;
    }

    public Bilan BilanPeriode(DateTime du, DateTime au, int? agenceId = null)
    {
        using var c = _db.Ouvrir();
        var p = new (string, object?)[] { ("$du", Texte(du)), ("$au", Texte(au)), ("$a", agenceId) };
        long Val(string sql) => Scalaire(c, sql, null, p);
        int billets = (int)Val("""
            SELECT COUNT(*) FROM Billets b JOIN Reservations r ON r.Id = b.ReservationId JOIN Departs d ON d.Id = b.DepartId
            WHERE r.Date >= $du AND r.Date < $au AND ($a IS NULL OR d.AgenceId = $a) AND b.Statut <> 3
            """);
        int montant = (int)Val("""
            SELECT IFNULL(SUM(CASE p.Type WHEN 1 THEN -p.Montant ELSE p.Montant END), 0)
            FROM Paiements p JOIN Reservations r ON r.Id = p.ReservationId JOIN Departs d ON d.Id = r.DepartId
            WHERE p.Date >= $du AND p.Date < $au AND ($a IS NULL OR d.AgenceId = $a)
            """);
        int voyages = (int)Val("SELECT COUNT(*) FROM Departs d WHERE d.DateHeure >= $du AND d.DateHeure < $au AND ($a IS NULL OR d.AgenceId = $a)");
        int remplissage = (int)Val("""
            SELECT IFNULL(CAST(AVG(100.0 * (SELECT COUNT(*) FROM PlacesDepart pl WHERE pl.DepartId = d.Id AND pl.Statut = 2) / v.Capacite) AS INTEGER), 0)
            FROM Departs d JOIN Vehicules v ON v.Id = d.VehiculeId WHERE d.DateHeure >= $du AND d.DateHeure < $au AND ($a IS NULL OR d.AgenceId = $a)
            """);
        int annulations = (int)Val("""
            SELECT COUNT(*) FROM Paiements p JOIN Reservations r ON r.Id = p.ReservationId JOIN Departs d ON d.Id = r.DepartId
            WHERE p.Type = 1 AND p.Date >= $du AND p.Date < $au AND ($a IS NULL OR d.AgenceId = $a)
            """);
        int rembourse = (int)Val("""
            SELECT IFNULL(SUM(p.Montant), 0) FROM Paiements p JOIN Reservations r ON r.Id = p.ReservationId JOIN Departs d ON d.Id = r.DepartId
            WHERE p.Type = 1 AND p.Date >= $du AND p.Date < $au AND ($a IS NULL OR d.AgenceId = $a)
            """);
        int enLigne = (int)Val("""
            SELECT COUNT(*) FROM Reservations r JOIN Departs d ON d.Id = r.DepartId
            WHERE r.Canal = 'EnLigne' AND r.Date >= $du AND r.Date < $au AND ($a IS NULL OR d.AgenceId = $a)
            """);
        int aConfirmer = (int)Scalaire(c, """
            SELECT COUNT(*) FROM Reservations r JOIN Departs d ON d.Id = r.DepartId
            WHERE r.Canal = 'EnLigne' AND r.ConfirmeeLe IS NULL AND r.Statut <> 2 AND d.DateHeure > $m AND ($a IS NULL OR d.AgenceId = $a)
            """, null, ("$m", Texte(DateTime.Now)), ("$a", agenceId));
        return new Bilan(billets, montant, voyages, remplissage, annulations, rembourse, enLigne, aConfirmer);
    }

    private List<Classement> Classer(string libelle, string groupe, DateTime du, DateTime au, int? agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, $"""
            SELECT {libelle}, COUNT(b.Id), IFNULL(SUM(b.Prix), 0)
            FROM Billets b JOIN Reservations r ON r.Id = b.ReservationId JOIN Departs d ON d.Id = b.DepartId
            JOIN Lignes l ON l.Id = d.LigneId JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            LEFT JOIN Utilisateurs u ON u.Id = r.VendeurId
            WHERE r.Date >= $du AND r.Date < $au AND ($a IS NULL OR d.AgenceId = $a) AND b.Statut NOT IN (2, 3)
            GROUP BY {groupe} ORDER BY 3 DESC
            """, null, ("$du", Texte(du)), ("$au", Texte(au)), ("$a", agenceId));
        var liste = new List<Classement>();
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(new Classement(r.GetString(0), r.GetInt32(1), r.GetInt32(2)));
        return liste;
    }

    public List<Classement> ParLigne(DateTime du, DateTime au, int? agenceId = null) => Classer("ao.Ville || ' → ' || ad.Ville", "l.Id", du, au, agenceId);
    public List<Classement> ParAgence(DateTime du, DateTime au) => Classer("ao.Ville", "d.AgenceId", du, au, null);
    public List<Classement> ParCaissier(DateTime du, DateTime au, int? agenceId = null) => Classer("IFNULL(u.Nom, 'Vente en ligne')", "r.VendeurId", du, au, agenceId);

    /// <summary>Les voyages à venir remplis à 90 % ou plus (pour ajouter une vague).</summary>
    public List<VoyageAlerte> PresquePleins(DateTime maintenant, int seuil = 90, int? agenceId = null)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT d.DateHeure, ao.Ville || ' → ' || ad.Ville, ao.Ville,
                   (SELECT COUNT(*) FROM PlacesDepart pl WHERE pl.DepartId = d.Id AND pl.Statut <> 0), v.Capacite
            FROM Departs d JOIN Vehicules v ON v.Id = d.VehiculeId JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            WHERE d.DateHeure > $m AND d.DateHeure < $f AND ($a IS NULL OR d.AgenceId = $a)
            ORDER BY d.DateHeure
            """, null, ("$m", Texte(maintenant)), ("$f", Texte(maintenant.Date.AddDays(2))), ("$a", agenceId));
        var liste = new List<VoyageAlerte>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            int occ = r.GetInt32(3), cap = r.GetInt32(4);
            if (cap > 0 && occ * 100 / cap >= seuil) liste.Add(new VoyageAlerte(Date(r.GetString(0)), r.GetString(1), r.GetString(2), occ, cap));
        }
        return liste;
    }

    /// <summary>Passagers par ligne et par jour (historique utilisé pour les prévisions).</summary>
    private Dictionary<(int Ligne, DateTime Jour), int> Historique(DateTime du, DateTime au, int? agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT d.LigneId, substr(d.DateHeure, 1, 10), COUNT(b.Id)
            FROM Billets b JOIN Departs d ON d.Id = b.DepartId
            WHERE d.DateHeure >= $du AND d.DateHeure < $au AND b.Statut NOT IN (2, 3) AND ($a IS NULL OR d.AgenceId = $a)
            GROUP BY d.LigneId, substr(d.DateHeure, 1, 10)
            """, null, ("$du", Texte(du)), ("$au", Texte(au)), ("$a", agenceId));
        var h = new Dictionary<(int, DateTime), int>();
        using var r = cmd.ExecuteReader();
        while (r.Read()) h[(r.GetInt32(0), DateTime.ParseExact(r.GetString(1), "yyyy-MM-dd", null))] = r.GetInt32(2);
        return h;
    }

    /// <summary>Prévisions pour les N prochains jours, sur les lignes qui partent de l'agence (ou de tout le réseau).</summary>
    public List<Prevision> Previsions(int? agenceId, int jours, DateTime aujourdhui)
    {
        var lignes = new DepotPlanning(_db).Lignes(agenceId);
        var historique = Historique(aujourdhui.Date.AddDays(-35), aujourdhui.Date, agenceId);
        int capacite = CapaciteMoyenne(agenceId);
        var departs = new DepotDeparts(_db).Periode(aujourdhui.Date, aujourdhui.Date.AddDays(jours), agenceId);
        var resultat = new List<Prevision>();

        for (int j = 0; j < jours; j++)
        {
            var jour = aujourdhui.Date.AddDays(j);
            foreach (var l in lignes)
            {
                var memesJours = Enumerable.Range(1, 4).Select(s => jour.AddDays(-7 * s))
                    .Where(d => d < aujourdhui.Date).Select(d => historique.GetValueOrDefault((l.Id, d))).Where(n => n > 0).ToList();
                var derniers = Enumerable.Range(1, 14).Select(s => aujourdhui.Date.AddDays(-s)).Select(d => historique.GetValueOrDefault((l.Id, d))).Where(n => n > 0).ToList();
                (int prevus, string methode) = memesJours.Count >= 2
                    ? ((int)Math.Round(memesJours.Average()), $"moyenne des {memesJours.Count} derniers {jour:dddd}s")
                    : derniers.Count > 0 ? ((int)Math.Round(derniers.Average()), $"moyenne des {derniers.Count} derniers jours vendus")
                    : (0, "pas encore d'historique");
                var programmes = departs.Where(d => d.LigneId == l.Id && d.DateHeure.Date == jour).ToList();
                resultat.Add(new Prevision(jour, l.Id, l.ToString(), prevus, prevus == 0 ? 0 : (int)Math.Ceiling(prevus / (double)capacite),
                    programmes.Count, programmes.Sum(d => d.Capacite), methode));
            }
        }
        return resultat;
    }
}
