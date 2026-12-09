using System.Text.RegularExpressions;
using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// >>> FONCTIONNALITE : CRUD COMPLET (Modifier et Supprimer) des postes, lignes, cars, chauffeurs et clients.
/// Règle commune : on REFUSE de supprimer ce qui a déjà servi (voyages, billets…) pour ne jamais casser l'historique.
/// Chaque méthode renvoie null si tout va bien, sinon le message à afficher, et laisse une trace dans le journal d'audit.
/// </summary>
public partial class DepotAdmin
{
    // ------------------------------------------------------------------
    // Postes (agences de la compagnie)
    // ------------------------------------------------------------------

    // >>> FONCTIONNALITE : MODIFIER UN POSTE (le code ne change pas : il est imprimé sur les billets et les bagages)
    public string? ModifierAgence(int agenceId, string nom, string ville, int adminId)
    {
        nom = nom.Trim(); ville = ville.Trim();
        if (nom == "" || ville == "") return "Le nom et la ville du poste sont obligatoires.";
        using var c = _db.Ouvrir();
        if (Executer(c, "UPDATE Agences SET Nom = $n, Ville = $v WHERE Id = $id", null, ("$n", nom), ("$v", ville), ("$id", agenceId)) == 0)
            return "Poste introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Poste modifié : {nom}", ville, DateTime.Now);
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN POSTE (seulement s'il est vide)
    public string? SupprimerAgence(int agenceId, int adminId)
    {
        using var c = _db.Ouvrir();
        long employes = Scalaire(c, "SELECT COUNT(*) FROM Utilisateurs WHERE AgenceId = $a", null, ("$a", agenceId));
        long cars = Scalaire(c, "SELECT COUNT(*) FROM Vehicules WHERE AgenceId = $a", null, ("$a", agenceId));
        long chauffeurs = Scalaire(c, "SELECT COUNT(*) FROM Chauffeurs WHERE AgenceId = $a", null, ("$a", agenceId));
        long lignes = Scalaire(c, "SELECT COUNT(*) FROM Lignes WHERE AgenceDepartId = $a OR AgenceArriveeId = $a", null, ("$a", agenceId));
        long voyages = Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE AgenceId = $a", null, ("$a", agenceId));
        if (employes + cars + chauffeurs + lignes + voyages > 0)
            return $"Ce poste est encore utilisé ({employes} employé(s), {cars} car(s), {chauffeurs} chauffeur(s), {lignes} ligne(s), {voyages} voyage(s)) : impossible de le supprimer.";
        string nom = Commande(c, "SELECT Nom FROM Agences WHERE Id = $a", null, ("$a", agenceId)).ExecuteScalar() as string ?? "";
        if (Executer(c, "DELETE FROM Agences WHERE Id = $a", null, ("$a", agenceId)) == 0) return "Poste introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Poste supprimé : {nom}", "", DateTime.Now);
        return null;
    }

    // ------------------------------------------------------------------
    // Lignes
    // ------------------------------------------------------------------

    // >>> FONCTIONNALITE : SUPPRIMER UNE LIGNE (seulement si aucun voyage ne l'utilise)
    public string? SupprimerLigne(int ligneId, int adminId)
    {
        using var c = _db.Ouvrir();
        long voyages = Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE LigneId = $l", null, ("$l", ligneId));
        if (voyages > 0) return $"Cette ligne a déjà {voyages} voyage(s) : impossible de la supprimer. Changez plutôt son tarif.";
        Executer(c, "UPDATE Promotions SET LigneId = NULL WHERE LigneId = $l", null, ("$l", ligneId));
        if (Executer(c, "DELETE FROM Lignes WHERE Id = $l", null, ("$l", ligneId)) == 0) return "Ligne introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Ligne supprimée #{ligneId}", "", DateTime.Now);
        return null;
    }

    // ------------------------------------------------------------------
    // Cars
    // ------------------------------------------------------------------

    // >>> FONCTIONNALITE : MODIFIER UN CAR
    // Si le car a déjà des voyages, sa classe et son nombre de places ne changent plus (les sièges sont déjà créés).
    public string? ModifierVehicule(int vehiculeId, string immatriculation, string modele, Classe classe, int capacite, int agenceId, int adminId)
    {
        immatriculation = immatriculation.Trim().ToUpperInvariant(); modele = modele.Trim();
        if (immatriculation == "" || modele == "") return "L'immatriculation et le modèle sont obligatoires.";
        if (capacite < 50 || capacite > 90) return "Un bus de ligne a entre 50 et 90 places.";
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Vehicules WHERE Immatriculation = $i AND Id <> $id", null, ("$i", immatriculation), ("$id", vehiculeId)) > 0)
            return "Cette immatriculation est déjà utilisée par un autre car.";
        long voyages = Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = $id", null, ("$id", vehiculeId));
        if (voyages > 0)
        {
            long memes = Scalaire(c, "SELECT COUNT(*) FROM Vehicules WHERE Id = $id AND Classe = $c AND Capacite = $n", null,
                ("$id", vehiculeId), ("$c", (int)classe), ("$n", capacite));
            if (memes == 0) return $"Ce car a déjà {voyages} voyage(s) : on ne change plus sa classe ni son nombre de places.";
        }
        if (Executer(c, "UPDATE Vehicules SET Immatriculation = $i, Modele = $m, Classe = $c, Capacite = $n, AgenceId = $a WHERE Id = $id", null,
                ("$i", immatriculation), ("$m", modele), ("$c", (int)classe), ("$n", capacite), ("$a", agenceId), ("$id", vehiculeId)) == 0)
            return "Car introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Car modifié : {immatriculation}", $"{modele} · {capacite} places", DateTime.Now);
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN CAR (seulement s'il n'a jamais été mis sur un voyage)
    public string? SupprimerVehicule(int vehiculeId, int adminId)
    {
        using var c = _db.Ouvrir();
        long voyages = Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = $id", null, ("$id", vehiculeId));
        if (voyages > 0) return $"Ce car a déjà {voyages} voyage(s) : impossible de le supprimer.";
        string immat = Commande(c, "SELECT Immatriculation FROM Vehicules WHERE Id = $id", null, ("$id", vehiculeId)).ExecuteScalar() as string ?? "";
        if (Executer(c, "DELETE FROM Vehicules WHERE Id = $id", null, ("$id", vehiculeId)) == 0) return "Car introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Car supprimé : {immat}", "", DateTime.Now);
        return null;
    }

    // ------------------------------------------------------------------
    // Chauffeurs
    // ------------------------------------------------------------------

    // >>> FONCTIONNALITE : MODIFIER UN CHAUFFEUR
    public string? ModifierChauffeur(int chauffeurId, string nom, string telephone, string permis, int agenceId, int adminId)
    {
        nom = nom.Trim(); telephone = telephone.Trim(); permis = permis.Trim().ToUpperInvariant();
        if (nom == "" || telephone == "" || permis == "") return "Nom, téléphone et numéro de permis sont obligatoires.";
        using var c = _db.Ouvrir();
        if (Executer(c, "UPDATE Chauffeurs SET Nom = $n, Telephone = $t, NumeroPermis = $p, AgenceId = $a WHERE Id = $id", null,
                ("$n", nom), ("$t", telephone), ("$p", permis), ("$a", agenceId), ("$id", chauffeurId)) == 0)
            return "Chauffeur introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Chauffeur modifié : {nom}", permis, DateTime.Now);
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN CHAUFFEUR (seulement s'il n'a jamais conduit de voyage)
    public string? SupprimerChauffeur(int chauffeurId, int adminId)
    {
        using var c = _db.Ouvrir();
        long voyages = Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE ChauffeurId = $id", null, ("$id", chauffeurId));
        if (voyages > 0) return $"Ce chauffeur a déjà {voyages} voyage(s) : impossible de le supprimer.";
        string nom = Commande(c, "SELECT Nom FROM Chauffeurs WHERE Id = $id", null, ("$id", chauffeurId)).ExecuteScalar() as string ?? "";
        if (Executer(c, "DELETE FROM Chauffeurs WHERE Id = $id", null, ("$id", chauffeurId)) == 0) return "Chauffeur introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Chauffeur supprimé : {nom}", "", DateTime.Now);
        return null;
    }

    // ------------------------------------------------------------------
    // Clients (voyageurs)
    // ------------------------------------------------------------------

    // >>> FONCTIONNALITE : LISTER LES CLIENTS
    public List<Client> Clients(string recherche = "")
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT Id, Nom, Telephone, IFNULL(NumeroCni, ''), IFNULL(Email, '') FROM Clients
            WHERE $t = '' OR Nom LIKE $like OR Telephone LIKE $like OR NumeroCni LIKE $like
            ORDER BY Nom LIMIT 500
            """, null, ("$t", recherche.Trim()), ("$like", "%" + recherche.Trim() + "%"));
        var liste = new List<Client>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Client { Id = r.GetInt32(0), Nom = r.GetString(1), Telephone = r.GetString(2), Cni = r.GetString(3), Email = r.GetString(4) });
        return liste;
    }

    private static string? VerifierClient(string nom, string telephone, string email)
    {
        if (nom.Trim() == "") return "Le nom du client est obligatoire.";
        string chiffres = Regex.Replace(telephone, @"\D", "");
        if (chiffres.Length < 9) return "Le téléphone doit contenir au moins 9 chiffres.";
        if (email.Trim() != "" && !Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return "L'adresse e-mail n'est pas valide.";
        return null;
    }

    // ------------------------------------------------------------------
    // Petites aides utilisées quand l'écran enregistre par les dépôts de l'équipe (App/Services/DepotsEquipe.cs)
    // ------------------------------------------------------------------

    /// <summary>Les règles de l'application pour un client (nom, téléphone, e-mail), vérifiées avant d'appeler le dépôt de l'équipe.</summary>
    public static string? ControlerClient(string nom, string telephone, string email) => VerifierClient(nom, telephone, email);

    /// <summary>Nombre de voyages déjà programmés avec ce car (un car qui a roulé garde sa classe et ses places).</summary>
    public long VoyagesDuCar(int vehiculeId)
    {
        using var c = _db.Ouvrir();
        return Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = $id", null, ("$id", vehiculeId));
    }

    /// <summary>L'e-mail du client (le dépôt de l'équipe ne gère que le nom, le téléphone et la CNI).</summary>
    public void DefinirEmailClient(int clientId, string email)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Clients SET Email = $e WHERE Id = $id", null, ("$e", email.Trim() == "" ? null : email.Trim()), ("$id", clientId));
    }

    // >>> FONCTIONNALITE : AJOUTER UN CLIENT (saisie manuelle ou après le scan de la CNI)
    public string? AjouterClient(string nom, string telephone, string cni, string email, int adminId)
    {
        string? erreur = VerifierClient(nom, telephone, email);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (cni.Trim() != "" && Scalaire(c, "SELECT COUNT(*) FROM Clients WHERE NumeroCni = $c", null, ("$c", cni.Trim())) > 0)
            return "Un client avec ce numéro de CNI existe déjà.";
        Executer(c, "INSERT INTO Clients (Nom, Telephone, NumeroCni, Email) VALUES ($n, $t, $c, $e)", null,
            ("$n", nom.Trim()), ("$t", telephone.Trim()), ("$c", cni.Trim()), ("$e", email.Trim()));
        DepotAudit.Ajouter(c, null, adminId, $"Client ajouté : {nom.Trim()}", cni.Trim(), DateTime.Now);
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER UN CLIENT
    public string? ModifierClient(int clientId, string nom, string telephone, string cni, string email, int adminId)
    {
        string? erreur = VerifierClient(nom, telephone, email);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (cni.Trim() != "" && Scalaire(c, "SELECT COUNT(*) FROM Clients WHERE NumeroCni = $c AND Id <> $id", null, ("$c", cni.Trim()), ("$id", clientId)) > 0)
            return "Un autre client a déjà ce numéro de CNI.";
        if (Executer(c, "UPDATE Clients SET Nom = $n, Telephone = $t, NumeroCni = $c, Email = $e WHERE Id = $id", null,
                ("$n", nom.Trim()), ("$t", telephone.Trim()), ("$c", cni.Trim()), ("$e", email.Trim()), ("$id", clientId)) == 0)
            return "Client introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Client modifié : {nom.Trim()}", "", DateTime.Now);
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN CLIENT (seulement s'il n'a aucune réservation)
    public string? SupprimerClient(int clientId, int adminId)
    {
        using var c = _db.Ouvrir();
        long reservations = Scalaire(c, "SELECT COUNT(*) FROM Reservations WHERE ClientId = $id", null, ("$id", clientId));
        if (reservations > 0) return $"Ce client a {reservations} réservation(s) : impossible de le supprimer.";
        string nom = Commande(c, "SELECT Nom FROM Clients WHERE Id = $id", null, ("$id", clientId)).ExecuteScalar() as string ?? "";
        if (Executer(c, "DELETE FROM Clients WHERE Id = $id", null, ("$id", clientId)) == 0) return "Client introuvable.";
        DepotAudit.Ajouter(c, null, adminId, $"Client supprimé : {nom}", "", DateTime.Now);
        return null;
    }
}
