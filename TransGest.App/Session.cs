using TransGest.Core.Modeles.Personnes;
using TransGest.Data;
using TransGest.Data.Depots;

namespace TransGest.App;

/// <summary>Ce qui est partagé par tous les écrans : la base, les dépôts et l'employé connecté.</summary>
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

    /// <summary>L'employé connecté (null avant la connexion).</summary>
    public static Employe? Utilisateur { get; set; }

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
    }
}
