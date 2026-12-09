using MySqlConnector;
using TransGest.Core.Interfaces;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>
/// Départs (Louis, branche feature/departs) : créer, lister, départs du jour, clôturer.
/// Règles : date dans le futur ; un car ou un chauffeur ne peut pas avoir deux départs à moins de 2 h d'écart.
/// </summary>
public class DepotDeparts : IRepository<Depart>
{
    private readonly BaseDeDonnees _db;
    public DepotDeparts(BaseDeDonnees db) => _db = db;

    // Requête commune : un départ + son trajet « Ville → Ville » grâce à deux jointures (Lignes puis Agences).
    private const string SelectDepart = """
        SELECT d.Id, d.LigneId, d.VehiculeId, d.ChauffeurId, d.DateHeure, d.Statut,
               CONCAT(a1.Ville, ' → ', a2.Ville)
        FROM Departs d
        JOIN Lignes l ON l.Id = d.LigneId
        JOIN Agences a1 ON a1.Id = l.AgenceDepartId
        JOIN Agences a2 ON a2.Id = l.AgenceArriveeId
        """;

    // >>> FONCTIONNALITE : LISTER LES DEPARTS (Read)
    public List<Depart> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " ORDER BY d.DateHeure");
        using var r = cmd.ExecuteReader();
        var liste = new List<Depart>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER UN DEPART (Read)
    public Depart? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Depart entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Depart entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";

    // ------------------------------------------------------------------
    private static Depart Lire(MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            LigneId = r.GetInt32(1),
            VehiculeId = r.GetInt32(2),
            ChauffeurId = r.GetInt32(3),
            DateHeure = r.GetDateTime(4),
            Statut = (StatutDepart)r.GetInt32(5),
            Trajet = r.GetString(6)
        };
}
