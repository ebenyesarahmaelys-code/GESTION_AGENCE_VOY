using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Personnes;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>
/// CRUD des chauffeurs (Louis, branche feature/crud-chauffeurs).
/// Règles : nom et permis obligatoires ; suppression refusée si le chauffeur a des départs.
/// </summary>
public class DepotChauffeurs : IRepository<Chauffeur>
{
    private readonly BaseDeDonnees _db;
    public DepotChauffeurs(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER LES CHAUFFEURS (Read)
    public List<Chauffeur> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, Telephone, NumeroPermis, AgenceId FROM Chauffeurs ORDER BY Nom");
        using var r = cmd.ExecuteReader();
        var liste = new List<Chauffeur>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER UN CHAUFFEUR (Read)
    public Chauffeur? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, Telephone, NumeroPermis, AgenceId FROM Chauffeurs WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Chauffeur entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Chauffeur entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";

    // ------------------------------------------------------------------
    // Le téléphone est facultatif : en base il peut valoir NULL, on le transforme en texte vide.
    private static Chauffeur Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            Nom = r.GetString(1),
            Telephone = r.IsDBNull(2) ? "" : r.GetString(2),
            NumeroPermis = r.GetString(3),
            AgenceId = r.GetInt32(4)
        };
}
