using TransGest.Core.Interfaces;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>
/// EXEMPLE COMPLET DE CRUD : à copier pour les autres entités.
/// Chaque modification est notée avec _db.Journaliser(...) : l'admin la voit en direct sur sa machine.
/// Le dépôt IMPLÉMENTE l'interface IRepository&lt;Agence&gt; : il doit donc écrire les 5 méthodes.
/// </summary>
public class DepotAgences : IRepository<Agence>
{
    private readonly BaseDeDonnees _db;
    public DepotAgences(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER LES AGENCES (Read)
    public List<Agence> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, Ville, Code FROM Agences ORDER BY Ville");
        using var r = cmd.ExecuteReader();
        var liste = new List<Agence>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER UNE AGENCE (Read)
    public Agence? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, Ville, Code FROM Agences WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER UNE AGENCE (Create)
    public string? Ajouter(Agence a)
    {
        string? erreur = Verifier(a);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Agences WHERE Code = @c", ("@c", a.Code)) > 0) return $"Le code {a.Code} est déjà utilisé.";
        Executer(c, "INSERT INTO Agences (Nom, Ville, Code) VALUES (@n, @v, @c)", ("@n", a.Nom.Trim()), ("@v", a.Ville.Trim()), ("@c", a.Code));
        a.Id = (int)DernierId(c);
        _db.Journaliser(c, $"Agence ajoutée : {a.Nom} ({a.Code})");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER UNE AGENCE (Update)
    public string? Modifier(Agence a)
    {
        string? erreur = Verifier(a);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Agences WHERE Code = @c AND Id <> @id", ("@c", a.Code), ("@id", a.Id)) > 0) return $"Le code {a.Code} est déjà utilisé.";
        int n = Executer(c, "UPDATE Agences SET Nom = @n, Ville = @v, Code = @c WHERE Id = @id",
            ("@n", a.Nom.Trim()), ("@v", a.Ville.Trim()), ("@c", a.Code), ("@id", a.Id));
        if (n == 0) return "Agence introuvable.";
        _db.Journaliser(c, $"Agence modifiée : {a.Nom} ({a.Code})");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UNE AGENCE (Delete)
    // On refuse si l'agence est encore utilisée ailleurs, sinon on casserait les données.
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        long utilisations =
            Compter(c, "SELECT COUNT(*) FROM Employes WHERE AgenceId = @id", ("@id", id)) +
            Compter(c, "SELECT COUNT(*) FROM Vehicules WHERE AgenceId = @id", ("@id", id)) +
            Compter(c, "SELECT COUNT(*) FROM Chauffeurs WHERE AgenceId = @id", ("@id", id)) +
            Compter(c, "SELECT COUNT(*) FROM Lignes WHERE AgenceDepartId = @id OR AgenceArriveeId = @id", ("@id", id));
        if (utilisations > 0) return "Cette agence a encore des employés, des cars, des chauffeurs ou des lignes : impossible de la supprimer.";
        int n = Executer(c, "DELETE FROM Agences WHERE Id = @id", ("@id", id));
        if (n == 0) return "Agence introuvable.";
        _db.Journaliser(c, $"Agence supprimée (n°{id})");
        return null;
    }

    // ------------------------------------------------------------------
    private static string? Verifier(Agence a)
    {
        if (string.IsNullOrWhiteSpace(a.Nom)) return "Le nom de l'agence est obligatoire.";
        if (string.IsNullOrWhiteSpace(a.Ville)) return "La ville est obligatoire.";
        return null;
    }

    private static Agence Lire(MySqlConnector.MySqlDataReader r) =>
        new() { Id = r.GetInt32(0), Nom = r.GetString(1), Ville = r.GetString(2), Code = r.GetString(3) };
}
