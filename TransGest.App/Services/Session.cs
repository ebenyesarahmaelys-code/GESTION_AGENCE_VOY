using TransGest.Core.Models;
using TransGest.Data;

namespace TransGest.App.Services;

/// <summary>
/// Ce qui est partagé par tous les écrans : la base, les services, et QUI est connecté avec QUEL rôle.
/// C'est ici qu'on vérifie les droits : un écran demande Session.Peut(Role.X) avant de s'ouvrir.
/// </summary>
public static class Session
{
    public static BaseDeDonnees Db { get; private set; } = null!;
    public static DepotUtilisateurs Utilisateurs { get; private set; } = null!;
    public static DepotDeparts Departs { get; private set; } = null!;
    public static DepotParametres Parametres { get; private set; } = null!;
    public static DepotAudit Audit { get; private set; } = null!;
    public static ServiceVente Vente { get; private set; } = null!;
    public static DepotPlanning Planning { get; private set; } = null!;
    public static DepotVentes Ventes { get; private set; } = null!;
    public static DepotRapports Rapports { get; private set; } = null!;
    public static DepotAdmin Admin { get; private set; } = null!;
    public static DepotEmbarquement Embarquement { get; private set; } = null!;
    public static DepotClients Clients { get; private set; } = null!;
    public static DepotReservations Reservations { get; private set; } = null!;
    public static DepotCommunication Communication { get; private set; } = null!;
    public static DepotStatistiques Statistiques { get; private set; } = null!;
    public static DepotColis Colis { get; private set; } = null!;
    public static DepotSuivi Suivi { get; private set; } = null!;
    public static DepotAttente Attente { get; private set; } = null!;

    /// <summary>Prévient tous les écrans quand la base a changé (voir Surveillance).</summary>
    public static Surveillance Surveillance { get; private set; } = null!;

    /// <summary>Le voyageur connecté à l'espace client (séparé des employés).</summary>
    public static Client? Client { get; set; }

    /// <summary>L'employé connecté (null avant la connexion).</summary>
    public static Utilisateur? Utilisateur { get; private set; }

    /// <summary>Le rôle choisi pour cette session (un seul à la fois, même s'il en a plusieurs).</summary>
    public static Role RoleActif { get; private set; }

    public static void Initialiser(BaseDeDonnees db)
    {
        Db = db;
        Utilisateurs = new DepotUtilisateurs(db);
        Departs = new DepotDeparts(db);
        Parametres = new DepotParametres(db);
        Audit = new DepotAudit(db);
        Vente = new ServiceVente(db);
        Planning = new DepotPlanning(db);
        Ventes = new DepotVentes(db);
        Rapports = new DepotRapports(db);
        Admin = new DepotAdmin(db);
        Embarquement = new DepotEmbarquement(db);
        Clients = new DepotClients(db);
        Reservations = new DepotReservations(db);
        Communication = new DepotCommunication(db);
        Statistiques = new DepotStatistiques(db);
        Colis = new DepotColis(db);
        Suivi = new DepotSuivi(db);
        Attente = new DepotAttente(db);
        Surveillance = new Surveillance(db);
        Taches.Demarrer();
    }

    /// <summary>Ouvre la session. Le rôle DOIT faire partie des rôles donnés par l'administrateur.</summary>
    public static void Ouvrir(Utilisateur u, Role role)
    {
        if (!u.A(role)) throw new InvalidOperationException("Ce rôle n'a pas été attribué à cet utilisateur.");
        Utilisateur = u;
        RoleActif = role;
        Audit.Ajouter(u.Id, $"Connexion ({NomRole(role)})");
    }

    public static void Fermer()
    {
        if (Utilisateur != null) Audit.Ajouter(Utilisateur.Id, "Déconnexion");
        Utilisateur = null;
    }

    /// <summary>Contrôle d'accès : le rôle actif fait-il partie des rôles autorisés ?</summary>
    public static bool Peut(params Role[] rolesAutorises) => Utilisateur != null && rolesAutorises.Contains(RoleActif);

    /// <summary>POLYMORPHISME : chaque rôle a son profil (ProfilCaissier, ProfilChefAgence…).</summary>
    public static string NomRole(Role r) => ProfilRole.Pour(r).Nom;
}
