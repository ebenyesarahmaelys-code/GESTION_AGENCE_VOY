using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Personnes;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Ompiba (branche feature/crud-clients)
// Copiez le modèle de DepotAgences.cs : mêmes vérifications, SQL avec paramètres (@x),
// renvoyer null si tout va bien, sinon le message d'erreur,
// et noter chaque ajout / modification / suppression avec _db.Journaliser(c, "...").
// Règles : nom obligatoire ; numéro de CNI unique s'il est rempli.
// À ajouter aussi : Client? TrouverParCni(string numeroCni) (utilisé au guichet et par le scan de la CNI).
// =====================================================================
public class DepotClients : IRepository<Client>
{
    private readonly BaseDeDonnees _db;
    public DepotClients(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Client> Lister() => new(); // TODO Ompiba

    // >>> FONCTIONNALITE : TROUVER (Read)
    public Client? Trouver(int id) => null; // TODO Ompiba

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Client entite) => "Ajouter : pas encore fait (Ompiba).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Client entite) => "Modifier : pas encore fait (Ompiba).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Ompiba).";
}
