using TransGest.Core.Interfaces;

using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Louis (branche feature/departs)
// Copiez le modèle de DepotAgences.cs : mêmes vérifications, SQL avec paramètres (@x),
// renvoyer null si tout va bien, sinon le message d'erreur,
// et noter chaque ajout / modification / suppression avec _db.Journaliser(c, "...").
// Règles : date dans le futur ; un car ou un chauffeur ne peut pas avoir deux départs à moins de 2 h d'écart.
// À ajouter aussi : List<Depart> DuJour(DateTime jour) et string? Cloturer(int departId).
// Lister : jointure Lignes + Agences pour remplir Trajet (ex. « Yaoundé → Douala »).
// =====================================================================
public class DepotDeparts : IRepository<Depart>
{
    private readonly BaseDeDonnees _db;
    public DepotDeparts(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : LISTER (Read)
    public List<Depart> Lister() => new(); // TODO Louis

    // >>> FONCTIONNALITE : TROUVER (Read)
    public Depart? Trouver(int id) => null; // TODO Louis

    // >>> FONCTIONNALITE : AJOUTER (Create)
    public string? Ajouter(Depart entite) => "Ajouter : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : MODIFIER (Update)
    public string? Modifier(Depart entite) => "Modifier : pas encore fait (Louis).";

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    public string? Supprimer(int id) => "Supprimer : pas encore fait (Louis).";
}
