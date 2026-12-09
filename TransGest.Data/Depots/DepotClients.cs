using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Personnes;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// CRUD DES CLIENTS : Tracy (branche feature/crud-clients)
// Règles : nom obligatoire ; numéro de CNI unique s'il est rempli.
// =====================================================================
public class DepotClients : IRepository<Client>
{
    private readonly BaseDeDonnees _db;
    public DepotClients(BaseDeDonnees db) => _db = db;

    // Requête commune : les colonnes vides en base sont converties en texte vide.
    private const string SelectClients =
        "SELECT Id, Nom, IFNULL(Telephone,''), IFNULL(NumeroCni,'') FROM Clients ";

    // >>> FONCTIONNALITE : LISTER (Read)
    /// <summary>Renvoie tous les clients, triés par nom.</summary>
    public List<Client> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectClients + "ORDER BY Nom");
        using var r = cmd.ExecuteReader();
        var liste = new List<Client>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER (Read)
    /// <summary>Cherche un client par son numéro ; renvoie null s'il n'existe pas.</summary>
    public Client? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectClients + "WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : TROUVER PAR CNI (Read)
    /// <summary>Cherche un client par son numéro de CNI (guichet et scan de la CNI) ; renvoie null s'il n'existe pas ou si la CNI est vide.</summary>
    public Client? TrouverParCni(string numeroCni)
    {
        if (string.IsNullOrWhiteSpace(numeroCni)) return null;
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectClients + "WHERE NumeroCni = @cni", ("@cni", numeroCni.Trim()));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER (Create)
    /// <summary>Ajoute un client après vérification, sans doublon de CNI. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Ajouter(Client cl)
    {
        string? erreur = Verifier(cl);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        string cni = (cl.NumeroCni ?? "").Trim();
        if (cni != "" && Compter(c, "SELECT COUNT(*) FROM Clients WHERE NumeroCni = @cni", ("@cni", cni)) > 0)
            return $"Le numéro de CNI {cni} est déjà utilisé.";
        Executer(c, "INSERT INTO Clients (Nom, Telephone, NumeroCni) VALUES (@n, @t, @cni)",
            ("@n", cl.Nom.Trim()), ("@t", VideEnNull(cl.Telephone)), ("@cni", VideEnNull(cl.NumeroCni)));
        cl.Id = (int)DernierId(c);
        _db.Journaliser(c, $"Client ajouté : {cl.Nom}");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER (Update)
    /// <summary>Modifie un client existant, sans doublon de CNI. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Modifier(Client cl)
    {
        string? erreur = Verifier(cl);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        string cni = (cl.NumeroCni ?? "").Trim();
        if (cni != "" && Compter(c, "SELECT COUNT(*) FROM Clients WHERE NumeroCni = @cni AND Id <> @id", ("@cni", cni), ("@id", cl.Id)) > 0)
            return $"Le numéro de CNI {cni} est déjà utilisé.";
        int n = Executer(c, "UPDATE Clients SET Nom = @n, Telephone = @t, NumeroCni = @cni WHERE Id = @id",
            ("@n", cl.Nom.Trim()), ("@t", VideEnNull(cl.Telephone)), ("@cni", VideEnNull(cl.NumeroCni)), ("@id", cl.Id));
        if (n == 0) return "Client introuvable.";
        _db.Journaliser(c, $"Client modifié : {cl.Nom}");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    // On refuse si le client a déjà des réservations, sinon on casserait l'historique des ventes.
    /// <summary>Supprime un client, sauf s'il a des réservations. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Reservations WHERE ClientId = @id", ("@id", id)) > 0)
            return "Ce client a des réservations : impossible de le supprimer.";
        int n = Executer(c, "DELETE FROM Clients WHERE Id = @id", ("@id", id));
        if (n == 0) return "Client introuvable.";
        _db.Journaliser(c, $"Client supprimé (n°{id})");
        return null;
    }

    // ------------------------------------------------------------------
    // Règles de validation d'un client (renvoie null si tout est correct)
    private static string? Verifier(Client c)
    {
        if (string.IsNullOrWhiteSpace(c.Nom)) return "Le nom du client est obligatoire.";
        if (c.Nom.Trim().Length > 100) return "Le nom ne doit pas dépasser 100 caractères.";
        if ((c.Telephone ?? "").Trim().Length > 20) return "Le téléphone ne doit pas dépasser 20 caractères.";
        if ((c.NumeroCni ?? "").Trim().Length > 30) return "Le numéro de CNI ne doit pas dépasser 30 caractères.";
        return null;
    }

    // Un texte vide est enregistré comme NULL en base.
    private static object VideEnNull(string? texte) =>
        string.IsNullOrWhiteSpace(texte) ? DBNull.Value : texte.Trim();

    // Transforme une ligne du résultat SQL en objet Client.
    // Ordre des colonnes du SELECT : 0 Id, 1 Nom, 2 Telephone, 3 NumeroCni
    private static Client Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            Nom = r.GetString(1),
            Telephone = r.GetString(2),
            NumeroCni = r.GetString(3)
        };
}