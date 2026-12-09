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

    // >>> FONCTIONNALITE : AJOUTER UN CHAUFFEUR (Create)
    public string? Ajouter(Chauffeur ch)
    {
        string? erreur = Verifier(ch);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        Executer(c, "INSERT INTO Chauffeurs (Nom, Telephone, NumeroPermis, AgenceId) VALUES (@n, @t, @p, @a)",
            ("@n", ch.Nom), ("@t", ch.Telephone == "" ? null : ch.Telephone), ("@p", ch.NumeroPermis.Trim()), ("@a", ch.AgenceId));
        ch.Id = (int)DernierId(c);
        _db.Journaliser(c, $"Chauffeur ajouté : {ch.Nom}");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER UN CHAUFFEUR (Update)
    public string? Modifier(Chauffeur ch)
    {
        string? erreur = Verifier(ch);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        int n = Executer(c, "UPDATE Chauffeurs SET Nom = @n, Telephone = @t, NumeroPermis = @p, AgenceId = @a WHERE Id = @id",
            ("@n", ch.Nom), ("@t", ch.Telephone == "" ? null : ch.Telephone), ("@p", ch.NumeroPermis.Trim()), ("@a", ch.AgenceId), ("@id", ch.Id));
        if (n == 0) return "Chauffeur introuvable.";
        _db.Journaliser(c, $"Chauffeur modifié : {ch.Nom}");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN CHAUFFEUR (Delete)
    // On refuse si le chauffeur est déjà affecté à un départ, sinon on casserait les données.
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE ChauffeurId = @id", ("@id", id)) > 0) return "Ce chauffeur a des départs : impossible de le supprimer.";
        int n = Executer(c, "DELETE FROM Chauffeurs WHERE Id = @id", ("@id", id));
        if (n == 0) return "Chauffeur introuvable.";
        _db.Journaliser(c, $"Chauffeur supprimé (n°{id})");
        return null;
    }

    // ------------------------------------------------------------------
    private static string? Verifier(Chauffeur ch)
    {
        if (string.IsNullOrWhiteSpace(ch.Nom)) return "Le nom du chauffeur est obligatoire.";
        if (string.IsNullOrWhiteSpace(ch.NumeroPermis)) return "Le numéro de permis est obligatoire.";
        if (ch.AgenceId <= 0) return "L'agence du chauffeur est obligatoire.";
        return null;
    }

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
