using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Vehicules;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>
/// CRUD des cars (Louis, branche feature/crud-cars).
/// HÉRITAGE : à la lecture, Vehicule.Creer(...) fabrique un BusStandard ou un BusVip selon la classe enregistrée.
/// Règles : immatriculation unique ; suppression refusée si le car a des départs.
/// </summary>
public class DepotVehicules : IRepository<Vehicule>
{
    private readonly BaseDeDonnees _db;
    public DepotVehicules(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER LES CARS (Read)
    public List<Vehicule> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Immatriculation, Modele, Classe, Capacite, AgenceId FROM Vehicules ORDER BY Immatriculation");
        using var r = cmd.ExecuteReader();
        var liste = new List<Vehicule>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER UN CAR (Read)
    public Vehicule? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Immatriculation, Modele, Classe, Capacite, AgenceId FROM Vehicules WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER UN CAR (Create)
    public string? Ajouter(Vehicule v)
    {
        string? erreur = Verifier(v);
        if (erreur != null) return erreur;
        string plaque = v.Immatriculation.Trim().ToUpperInvariant();
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Vehicules WHERE Immatriculation = @i", ("@i", plaque)) > 0) return $"L'immatriculation {plaque} existe déjà.";
        Executer(c, "INSERT INTO Vehicules (Immatriculation, Modele, Classe, Capacite, AgenceId) VALUES (@i, @m, @cl, @ca, @a)",
            ("@i", plaque), ("@m", v.Modele.Trim()), ("@cl", (int)v.Classe), ("@ca", v.Capacite), ("@a", v.AgenceId));
        v.Id = (int)DernierId(c);
        _db.Journaliser(c, $"Car ajouté : {plaque} ({v.Classe})");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER UN CAR (Update)
    public string? Modifier(Vehicule v)
    {
        string? erreur = Verifier(v);
        if (erreur != null) return erreur;
        string plaque = v.Immatriculation.Trim().ToUpperInvariant();
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Vehicules WHERE Immatriculation = @i AND Id <> @id", ("@i", plaque), ("@id", v.Id)) > 0) return $"L'immatriculation {plaque} existe déjà.";
        int n = Executer(c, "UPDATE Vehicules SET Immatriculation = @i, Modele = @m, Classe = @cl, Capacite = @ca, AgenceId = @a WHERE Id = @id",
            ("@i", plaque), ("@m", v.Modele.Trim()), ("@cl", (int)v.Classe), ("@ca", v.Capacite), ("@a", v.AgenceId), ("@id", v.Id));
        if (n == 0) return "Car introuvable.";
        _db.Journaliser(c, $"Car modifié : {plaque} ({v.Classe})");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN CAR (Delete)
    // On refuse si le car est déjà utilisé par un départ, sinon on casserait les données.
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = @id", ("@id", id)) > 0) return "Ce car a des départs : impossible de le supprimer.";
        int n = Executer(c, "DELETE FROM Vehicules WHERE Id = @id", ("@id", id));
        if (n == 0) return "Car introuvable.";
        _db.Journaliser(c, $"Car supprimé (n°{id})");
        return null;
    }

    // ------------------------------------------------------------------
    private static string? Verifier(Vehicule v)
    {
        if (string.IsNullOrWhiteSpace(v.Immatriculation)) return "L'immatriculation est obligatoire.";
        if (string.IsNullOrWhiteSpace(v.Modele)) return "Le modèle du car est obligatoire.";
        if (v.Capacite < 30 || v.Capacite > 90) return "Un bus a entre 30 et 90 places.";
        if (v.AgenceId <= 0) return "L'agence du car est obligatoire.";
        return null;
    }

    // HÉRITAGE en action : on lit la classe (0 = Standard, 1 = VIP) puis on fabrique le bon type de bus.
    private static Vehicule Lire(MySqlConnector.MySqlDataReader r)
    {
        var v = Vehicule.Creer((Classe)r.GetInt32(3));
        v.Id = r.GetInt32(0);
        v.Immatriculation = r.GetString(1);
        v.Modele = r.GetString(2);
        v.Capacite = r.GetInt32(4);
        v.AgenceId = r.GetInt32(5);
        return v;
    }
}
