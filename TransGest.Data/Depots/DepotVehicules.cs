using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Vehicules;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Louis (branche feature/crud-cars)
// Copiez le modèle de DepotAgences.cs : mêmes vérifications, SQL avec paramètres (@x),
// renvoyer null si tout va bien, sinon le message d'erreur,
// et noter chaque ajout / modification / suppression avec _db.Journaliser(c, "...").
// HÉRITAGE : à la lecture, créer le bon objet avec Vehicule.Creer((Classe)classe) -> BusStandard ou BusVip.
// Règles : immatriculation unique ; supprimer refusé si le car a des départs.
// =====================================================================
public class DepotVehicules : IRepository<Vehicule>
{
    private readonly BaseDeDonnees _db;
    public DepotVehicules(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Vehicule> Lister() => new(); // TODO Louis

    // >>> FONCTIONNALITE : TROUVER (Read)
    public Vehicule? Trouver(int id) => null; // TODO Louis

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Vehicule entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Vehicule entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";
}
