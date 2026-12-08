using System.IO;
using TransGest.Core.Modeles.Personnes;
using TransGest.Data;
using TransGest.Data.Depots;

namespace TransGest.App;

/// <summary>
/// Ce qui est partagé par tous les écrans : la base, les dépôts et l'employé connecté.
/// La base est sur le SERVEUR (machine avec WAMP) : toutes les machines voient les mêmes données.
/// </summary>
public static class Session
{
    public static BaseDeDonnees Db { get; private set; } = null!;
    public static DepotAgences Agences { get; private set; } = null!;
    public static DepotEmployes Employes { get; private set; } = null!;
    public static DepotLignes Lignes { get; private set; } = null!;
    public static DepotVehicules Vehicules { get; private set; } = null!;
    public static DepotChauffeurs Chauffeurs { get; private set; } = null!;
    public static DepotDeparts Departs { get; private set; } = null!;
    public static DepotClients Clients { get; private set; } = null!;
    public static DepotReservations Reservations { get; private set; } = null!;
    public static DepotBillets Billets { get; private set; } = null!;
    public static DepotActivites Activites { get; private set; } = null!;

    /// <summary>L'employé connecté (null avant la connexion).</summary>
    public static Employe? Utilisateur { get; set; }

    // >>> FONCTIONNALITE : CHOIX DU SERVEUR
    // Fichier où l'on retient l'adresse du serveur MySQL saisie à la connexion.
    private static readonly string FichierServeur =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "serveur.txt");

    public static string DernierServeur()
    {
        try { return File.Exists(FichierServeur) ? File.ReadAllText(FichierServeur).Trim() : "localhost"; }
        catch { return "localhost"; }
    }

    public static void RetenirServeur(string serveur)
    {
        try { Directory.CreateDirectory(Path.GetDirectoryName(FichierServeur)!); File.WriteAllText(FichierServeur, serveur.Trim()); }
        catch { /* pas grave : on redemandera */ }
    }

    public static void Initialiser(BaseDeDonnees db)
    {
        Db = db;
        Agences = new DepotAgences(db);
        Employes = new DepotEmployes(db);
        Lignes = new DepotLignes(db);
        Vehicules = new DepotVehicules(db);
        Chauffeurs = new DepotChauffeurs(db);
        Departs = new DepotDeparts(db);
        Clients = new DepotClients(db);
        Reservations = new DepotReservations(db);
        Billets = new DepotBillets(db);
        Activites = new DepotActivites(db);
        Demonstration.Remplir(db);   // base vide : quelques données pour tester le guichet tout de suite
    }
}
