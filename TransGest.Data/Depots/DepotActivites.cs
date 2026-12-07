using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>Une ligne du journal : qui a fait quoi, sur quelle machine, à quelle heure.</summary>
public class Activite
{
    public int Id { get; set; }
    public DateTime DateHeure { get; set; }
    public string Employe { get; set; } = "";
    public string Poste { get; set; } = "";
    public string Action { get; set; } = "";
}

/// <summary>
/// >>> FONCTIONNALITE : ACTIVITÉ EN DIRECT
/// Toutes les machines écrivent dans la même table Activites (base MySQL partagée).
/// L'écran de l'admin relit cette table toutes les 3 secondes : il voit ce que fait la caisse.
/// </summary>
public class DepotActivites
{
    private readonly BaseDeDonnees _db;
    public DepotActivites(BaseDeDonnees db) => _db = db;

    /// <summary>Les dernières activités, les plus récentes en premier.</summary>
    public List<Activite> Dernieres(int nombre = 100)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT a.Id, a.DateHeure, IFNULL(e.Nom, '-'), a.Poste, a.Action
            FROM Activites a LEFT JOIN Employes e ON e.Id = a.EmployeId
            ORDER BY a.Id DESC LIMIT @n
            """, ("@n", nombre));
        using var r = cmd.ExecuteReader();
        var liste = new List<Activite>();
        while (r.Read())
            liste.Add(new Activite { Id = r.GetInt32(0), DateHeure = r.GetDateTime(1), Employe = r.GetString(2), Poste = r.GetString(3), Action = r.GetString(4) });
        return liste;
    }
}
