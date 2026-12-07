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

    // >>> FONCTIONNALITE : TROUVER (Read)
    public Ligne? Trouver(int id) => null; // TODO Tracy

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Ligne entite) => "Ajouter : pas encore fait (Tracy).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Ligne entite) => "Modifier : pas encore fait (Tracy).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Tracy).";
}
