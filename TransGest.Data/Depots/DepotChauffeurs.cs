using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Personnes;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Louis (branche feature/crud-chauffeurs)
// Copiez le modèle de DepotAgences.cs : mêmes vérifications, SQL avec paramètres (@x),
// renvoyer null si tout va bien, sinon le message d'erreur,
// et noter chaque ajout / modification / suppression avec _db.Journaliser(c, "...").
// Règles : nom et permis obligatoires ; supprimer refusé si le chauffeur a des départs.
// =====================================================================
public class DepotChauffeurs : IRepository<Chauffeur>
{
    private readonly BaseDeDonnees _db;
    public DepotChauffeurs(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Chauffeur> Lister() => new(); // TODO Louis

    // >>> FONCTIONNALITE : TROUVER (Read)
    public Chauffeur? Trouver(int id) => null; // TODO Louis

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Chauffeur entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Chauffeur entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";
}
