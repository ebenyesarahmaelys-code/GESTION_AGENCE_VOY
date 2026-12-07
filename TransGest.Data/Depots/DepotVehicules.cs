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

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Vehicule entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Vehicule entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";

    // ------------------------------------------------------------------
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
