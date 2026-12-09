extern alias equipe;

using TransGest.Core.Models;
using EqBase = equipe::TransGest.Data.BaseDeDonnees;
using EqDepotLignes = equipe::TransGest.Data.Depots.DepotLignes;
using EqDepotVehicules = equipe::TransGest.Data.Depots.DepotVehicules;
using EqDepotChauffeurs = equipe::TransGest.Data.Depots.DepotChauffeurs;
using EqDepotClients = equipe::TransGest.Data.Depots.DepotClients;
using EqLigne = equipe::TransGest.Core.Modeles.Ligne;
using EqClasse = equipe::TransGest.Core.Modeles.Classe;
using EqVehicule = equipe::TransGest.Core.Modeles.Vehicules.Vehicule;
using EqChauffeur = equipe::TransGest.Core.Modeles.Personnes.Chauffeur;
using EqClient = equipe::TransGest.Core.Modeles.Personnes.Client;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : BRANCHEMENT DES DÉPÔTS DE L'ÉQUIPE
/// L'écran de gestion (CrudView) enregistre les lignes, les cars, les chauffeurs et les clients avec les dépôts écrits par l'équipe
/// (TransGest.Data/Depots : DepotLignes et DepotClients de Tracy, DepotVehicules et DepotChauffeurs de Louis).
/// Ces dépôts travaillent dans la même base que l'application (transgest_complet) : leurs écritures apparaissent
/// tout de suite sur les autres machines et dans le journal de l'administrateur.
/// Les règles propres à l'application (car qui a déjà roulé, e-mail du client…) sont vérifiées ici avant d'appeler le dépôt.
/// </summary>
public static class DepotsEquipe
{
    private static EqBase? _db;

    /// <summary>La connexion des dépôts de l'équipe : même serveur WAMP et même base que l'application.</summary>
    private static EqBase Db
    {
        get
        {
            _db ??= EqBase.SurBaseComplete(Session.Db.Serveur, TransGest.Data.BaseDeDonnees.NomBase);
            _db.UtilisateurId = Session.Utilisateur?.Id;   // pour le journal : qui a fait l'action
            return _db;
        }
    }

    /// <summary>
    /// Appelle un dépôt de l'équipe et transforme les erreurs en message lisible.
    /// Les classes de l'équipe vérifient elles-mêmes leurs valeurs (prix positif, téléphone, places…) et lèvent ArgumentException.
    /// </summary>
    private static string? Essayer(Func<string?> action)
    {
        try { return action(); }
        catch (ArgumentException ex) { return ex.Message; }
        catch (Exception ex) when (ex.Message.Contains("foreign key", StringComparison.OrdinalIgnoreCase))
        { return "Impossible : cet élément est encore utilisé ailleurs (voyages, promotions, réservations…)."; }
        catch (Exception ex) { return "L'enregistrement n'a pas pu se faire : " + ex.Message; }
    }

    private static string Chiffres(string telephone) => new(telephone.Where(char.IsDigit).ToArray());

    // ---------------------------------------------------------------- Lignes (Tracy)

    public static string? AjouterLigne(int departId, int arriveeId, int prixStandard, int prixVip, int duree) => Essayer(() =>
        new EqDepotLignes(Db).Ajouter(new EqLigne
        {
            AgenceDepartId = departId, AgenceArriveeId = arriveeId, DureeMinutes = duree, PrixStandard = prixStandard, PrixVip = prixVip
        }));

    /// <summary>On change les prix et la durée ; le départ et l'arrivée restent ceux de la ligne.</summary>
    public static string? ModifierLigne(int ligneId, int prixStandard, int prixVip, int duree) => Essayer(() =>
    {
        var depot = new EqDepotLignes(Db);
        var ligne = depot.Trouver(ligneId);
        if (ligne == null) return "Ligne introuvable.";
        ligne.PrixStandard = prixStandard;
        ligne.PrixVip = prixVip;
        ligne.DureeMinutes = duree;
        return depot.Modifier(ligne);
    });

    public static string? SupprimerLigne(int ligneId) => Essayer(() => new EqDepotLignes(Db).Supprimer(ligneId));

    // ---------------------------------------------------------------- Cars (Louis)

    private static string? ControlerPlaces(int places) =>
        places < 50 || places > 90 ? "Un bus de ligne a entre 50 et 90 places." : null;

    /// <summary>POLYMORPHISME : Vehicule.Creer fabrique un BusStandard ou un BusVip selon la classe.</summary>
    private static EqVehicule Car(int id, string immatriculation, string modele, Classe classe, int places, int poste)
    {
        var v = EqVehicule.Creer((EqClasse)(int)classe);
        v.Id = id;
        v.Immatriculation = immatriculation.Trim();
        v.Modele = modele.Trim();
        v.Capacite = places;
        v.AgenceId = poste;
        return v;
    }

    public static string? AjouterCar(string immatriculation, string modele, Classe classe, int places, int poste) => Essayer(() =>
        ControlerPlaces(places) ?? new EqDepotVehicules(Db).Ajouter(Car(0, immatriculation, modele, classe, places, poste)));

    public static string? ModifierCar(int vehiculeId, string immatriculation, string modele, Classe classe, int places, int poste) => Essayer(() =>
    {
        if (ControlerPlaces(places) is string erreur) return erreur;
        var depot = new EqDepotVehicules(Db);
        var actuel = depot.Trouver(vehiculeId);
        if (actuel == null) return "Car introuvable.";
        // Règle de l'application : un car qui a déjà des voyages garde sa classe et son nombre de places (les sièges vendus en dépendent)
        long voyages = Session.Admin.VoyagesDuCar(vehiculeId);
        if (voyages > 0 && ((int)actuel.Classe != (int)classe || actuel.Capacite != places))
            return $"Ce car a déjà {voyages} voyage(s) : on ne change plus sa classe ni son nombre de places.";
        return depot.Modifier(Car(vehiculeId, immatriculation, modele, classe, places, poste));
    });

    public static string? SupprimerCar(int vehiculeId) => Essayer(() => new EqDepotVehicules(Db).Supprimer(vehiculeId));

    // ---------------------------------------------------------------- Chauffeurs (Louis)

    private static EqChauffeur Chauffeur(int id, string nom, string telephone, string permis, int poste) =>
        new() { Id = id, Nom = nom, Telephone = Chiffres(telephone), NumeroPermis = permis.Trim(), AgenceId = poste };

    public static string? AjouterChauffeur(string nom, string telephone, string permis, int poste) => Essayer(() =>
        new EqDepotChauffeurs(Db).Ajouter(Chauffeur(0, nom, telephone, permis, poste)));

    public static string? ModifierChauffeur(int chauffeurId, string nom, string telephone, string permis, int poste) => Essayer(() =>
        new EqDepotChauffeurs(Db).Modifier(Chauffeur(chauffeurId, nom, telephone, permis, poste)));

    public static string? SupprimerChauffeur(int chauffeurId) => Essayer(() => new EqDepotChauffeurs(Db).Supprimer(chauffeurId));

    // ---------------------------------------------------------------- Clients (Tracy)

    private static EqClient Client(int id, string nom, string telephone, string cni) =>
        new() { Id = id, Nom = nom, Telephone = Chiffres(telephone), NumeroCni = cni.Trim() };

    /// <summary>Le dépôt de Tracy enregistre le nom, le téléphone et la CNI ; l'e-mail (propre à l'application) est ajouté ensuite.</summary>
    public static string? AjouterClient(string nom, string telephone, string cni, string email) => Essayer(() =>
    {
        if (TransGest.Data.DepotAdmin.ControlerClient(nom, telephone, email) is string erreur) return erreur;
        var client = Client(0, nom, telephone, cni);
        string? resultat = new EqDepotClients(Db).Ajouter(client);
        if (resultat == null && client.Id > 0) Session.Admin.DefinirEmailClient(client.Id, email);
        return resultat;
    });

    public static string? ModifierClient(int clientId, string nom, string telephone, string cni, string email) => Essayer(() =>
    {
        if (TransGest.Data.DepotAdmin.ControlerClient(nom, telephone, email) is string erreur) return erreur;
        string? resultat = new EqDepotClients(Db).Modifier(Client(clientId, nom, telephone, cni));
        if (resultat == null) Session.Admin.DefinirEmailClient(clientId, email);
        return resultat;
    });

    public static string? SupprimerClient(int clientId) => Essayer(() => new EqDepotClients(Db).Supprimer(clientId));
}
