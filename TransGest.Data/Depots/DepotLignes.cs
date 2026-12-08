using TransGest.Core.Interfaces;

using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Tracy (branche feature/crud-lignes)
// Copiez le modèle de DepotAgences.cs : mêmes vérifications, SQL avec paramètres (@x),
// renvoyer null si tout va bien, sinon le message d'erreur,
// et noter chaque ajout / modification / suppression avec _db.Journaliser(c, "...").
// Règles : agence de départ différente de l'arrivée ; prix > 0 ; durée > 0.
// Lister : faire une jointure avec Agences pour remplir VilleDepart et VilleArrivee.
// Supprimer : refuser si la ligne a des départs.
// =====================================================================
public class DepotLignes : IRepository<Ligne>
{
    private readonly BaseDeDonnees _db;
    public DepotLignes(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Ligne> Lister() => new(); // TODO Tracy

        // Requête commune : on joint Agences deux fois pour obtenir la ville de départ et la ville d'arrivée.
    private const string SelectLignes =
        "SELECT l.Id, l.AgenceDepartId, l.AgenceArriveeId, ad.Ville, aa.Ville, l.DureeMinutes, l.PrixStandard, l.PrixVip " +
        "FROM Lignes l " +
        "JOIN Agences ad ON ad.Id = l.AgenceDepartId " +
        "JOIN Agences aa ON aa.Id = l.AgenceArriveeId ";

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Ligne> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectLignes + "ORDER BY ad.Ville, aa.Ville");
        using var r = cmd.ExecuteReader();
        var liste = new List<Ligne>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }
    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Ligne entite) => "Ajouter : pas encore fait (Tracy).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Ligne entite) => "Modifier : pas encore fait (Tracy).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Tracy).";


    // ------------------------------------------------------------------
    // Règles de validation d'une ligne (renvoie null si tout est correct)
    private static string? Verifier(Ligne l)
    {
        if (l.AgenceDepartId <= 0) return "L'agence de départ est obligatoire.";
        if (l.AgenceArriveeId <= 0) return "L'agence d'arrivée est obligatoire.";
        if (l.AgenceDepartId == l.AgenceArriveeId) return "L'agence de départ doit être différente de l'agence d'arrivée.";
        if (l.PrixStandard <= 0) return "Le prix standard doit être supérieur à 0.";
        if (l.PrixVip <= 0) return "Le prix VIP doit être supérieur à 0.";
        if (l.DureeMinutes <= 0) return "La durée doit être supérieure à 0 minute.";
        return null;
    }

    
    // Transforme une ligne du résultat SQL en objet Ligne.
    // Ordre des colonnes du SELECT : 0 Id, 1 AgenceDepartId, 2 AgenceArriveeId,
    // 3 VilleDepart, 4 VilleArrivee, 5 DureeMinutes, 6 PrixStandard, 7 PrixVip
    private static Ligne Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            AgenceDepartId = r.GetInt32(1),
            AgenceArriveeId = r.GetInt32(2),
            VilleDepart = r.GetString(3),
            VilleArrivee = r.GetString(4),
            DureeMinutes = r.GetInt32(5),
            PrixStandard = r.GetDecimal(6),
            PrixVip = r.GetDecimal(7)
        };
}
