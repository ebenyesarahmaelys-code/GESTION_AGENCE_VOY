using TransGest.Core.Modeles;

namespace TransGest.Core.Interfaces;

/// <summary>
/// INTERFACE générique du CRUD : chaque dépôt (agences, lignes, cars...) l'implémente.
/// Les méthodes qui modifient renvoient null si tout va bien, sinon le message d'erreur à afficher.
/// </summary>
public interface IRepository<T> where T : EntiteBase
{
    List<T> Lister();                 // R : lire tout
    T? Trouver(int id);               // R : lire un seul
    string? Ajouter(T entite);        // C : créer
    string? Modifier(T entite);       // U : modifier
    string? Supprimer(int id);        // D : supprimer
}
