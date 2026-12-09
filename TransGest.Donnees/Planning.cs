using MySqlConnector;
using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// La programmation des voyages par le CHEF D'AGENCE : choisir une ligne, une date/heure, un car et un chauffeur.
/// Règles vérifiées : pas dans le passé, le car et le chauffeur ne sont pas déjà sur un autre voyage au même moment.
/// </summary>
public class DepotPlanning
{
    private readonly BaseDeDonnees _db;
    public DepotPlanning(BaseDeDonnees db) => _db = db;

    /// <summary>L'id du dernier voyage programmé (la liste d'attente prévient ses inscrits en premier).</summary>
    public int DernierProgramme { get; private set; }

    /// <summary>Les lignes qui partent de cette agence (ex. Yaoundé → Douala, Yaoundé → Bafoussam).</summary>
    public List<Ligne> Lignes(int? agenceDepartId = null)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT l.Id, l.AgenceDepartId, l.AgenceArriveeId, ao.Ville, ad.Ville, ao.Code, ad.Code, l.PrixStandard, l.PrixVip, l.DureeMinutes
            FROM Lignes l JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            WHERE $a IS NULL OR l.AgenceDepartId = $a ORDER BY ad.Ville
            """, null, ("$a", agenceDepartId));
        var liste = new List<Ligne>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Ligne
            {
                Id = r.GetInt32(0), AgenceDepartId = r.GetInt32(1), AgenceArriveeId = r.GetInt32(2),
                Origine = r.GetString(3), Destination = r.GetString(4), CodeOrigine = r.GetString(5), CodeDestination = r.GetString(6),
                PrixStandard = r.GetInt32(7), PrixVip = r.GetInt32(8), DureeMinutes = r.GetInt32(9)
            });
        return liste;
    }

    public List<Vehicule> Vehicules(int agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Immatriculation, Modele, Classe, Capacite, AgenceId FROM Vehicules WHERE AgenceId = $a ORDER BY Classe, Immatriculation",
            null, ("$a", agenceId));
        var liste = new List<Vehicule>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Vehicule
            {
                Id = r.GetInt32(0), Immatriculation = r.GetString(1), Modele = r.GetString(2),
                Classe = (Classe)r.GetInt32(3), Capacite = r.GetInt32(4), AgenceId = r.GetInt32(5)
            });
        return liste;
    }

    public List<Chauffeur> Chauffeurs(int agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone, ''), IFNULL(NumeroPermis, ''), AgenceId FROM Chauffeurs WHERE AgenceId = $a ORDER BY Nom",
            null, ("$a", agenceId));
        var liste = new List<Chauffeur>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Chauffeur { Id = r.GetInt32(0), Nom = r.GetString(1), Telephone = r.GetString(2), NumeroPermis = r.GetString(3), AgenceId = r.GetInt32(4) });
        return liste;
    }

    /// <summary>
    /// Programme un voyage. Renvoie null si tout va bien, sinon le message d'erreur à afficher.
    /// Les places (1 à capacité du car) sont créées en même temps, dans la même transaction.
    /// </summary>
    public string? Programmer(int agenceId, int ligneId, int vehiculeId, int chauffeurId, DateTime dateHeure, int utilisateurId, DateTime maintenant)
    {
        if (dateHeure <= maintenant) return "On ne peut pas programmer un voyage dans le passé.";

        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();

        int duree = (int)Scalaire(c, "SELECT DureeMinutes FROM Lignes WHERE Id = $l AND AgenceDepartId = $a", tx, ("$l", ligneId), ("$a", agenceId));
        if (duree == 0) return "Cette ligne ne part pas de votre agence.";
        int capacite = (int)Scalaire(c, "SELECT Capacite FROM Vehicules WHERE Id = $v AND AgenceId = $a", tx, ("$v", vehiculeId), ("$a", agenceId));
        if (capacite == 0) return "Ce car n'appartient pas à votre agence.";

        // >>> PAPIERS : un car sans visite technique ou sans assurance valable, ou un chauffeur au permis expiré, ne part pas
        string? finVisite = Commande(c, "SELECT FinVisite FROM Vehicules WHERE Id = $v", tx, ("$v", vehiculeId)).ExecuteScalar() as string;
        string? finAssurance = Commande(c, "SELECT FinAssurance FROM Vehicules WHERE Id = $v", tx, ("$v", vehiculeId)).ExecuteScalar() as string;
        string? finPermis = Commande(c, "SELECT FinPermis FROM Chauffeurs WHERE Id = $ch", tx, ("$ch", chauffeurId)).ExecuteScalar() as string;
        var car = new Vehicule { FinVisite = JourOuNull(finVisite), FinAssurance = JourOuNull(finAssurance) };
        if (DepotSuivi.RaisonCar(car, dateHeure) is string raisonCar) return $"Ce car ne peut pas partir : {raisonCar.ToLowerInvariant()}.";
        if (DepotSuivi.RaisonChauffeur(new Chauffeur { FinPermis = JourOuNull(finPermis) }, dateHeure) is string raisonChauffeur)
            return $"Ce chauffeur ne peut pas conduire : {raisonChauffeur.ToLowerInvariant()}.";

        // Le car (ou le chauffeur) est-il déjà pris ? On bloque l'aller ET le retour : 2 × la durée du trajet.
        string debut = Texte(dateHeure.AddMinutes(-2 * duree)), fin = Texte(dateHeure.AddMinutes(2 * duree));
        if (Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = $v AND DateHeure > $d AND DateHeure < $f", tx,
                ("$v", vehiculeId), ("$d", debut), ("$f", fin)) > 0)
            return "Ce car est déjà programmé sur un autre voyage à ce moment-là (aller-retour compris).";
        if (Scalaire(c, "SELECT COUNT(*) FROM Departs WHERE ChauffeurId = $ch AND DateHeure > $d AND DateHeure < $f", tx,
                ("$ch", chauffeurId), ("$d", debut), ("$f", fin)) > 0)
            return "Ce chauffeur conduit déjà un autre voyage à ce moment-là (aller-retour compris).";

        // La lettre du voyage (A, B, C…) sert au code d'embarquement des passagers : A33 = voyage A, siège 33
        string lettre = LettreLibre(c, tx, agenceId, dateHeure.ToString("yyyy-MM-dd"));
        Executer(c, "INSERT INTO Departs (LigneId, AgenceId, VehiculeId, ChauffeurId, DateHeure, Vague, Statut, SeuilAlerte, Lettre) VALUES ($l, $a, $v, $c, $d, 0, 0, 90, $le)", tx,
            ("$l", ligneId), ("$a", agenceId), ("$v", vehiculeId), ("$c", chauffeurId), ("$d", Texte(dateHeure)), ("$le", lettre));
        int departId = DernierId(c, tx);
        for (int n = 1; n <= capacite; n++)
            Executer(c, "INSERT INTO PlacesDepart (DepartId, Numero, Statut) VALUES ($d, $n, 0)", tx, ("$d", departId), ("$n", n));

        RenumeroterVagues(c, tx, ligneId, dateHeure);
        string trajet = Commande(c, "SELECT ao.Ville || ' → ' || ad.Ville FROM Lignes l JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId WHERE l.Id = $l", tx, ("$l", ligneId)).ExecuteScalar() as string ?? "";
        DepotCommunication.Notifier(c, tx, $"Agence:{agenceId}", "Nouveau voyage programmé",
            $"Voyage {lettre} · {trajet} le {dateHeure:dd/MM à HH:mm} ({capacite} places) : il est en vente.", "voyage");
        DepotAudit.Ajouter(c, tx, utilisateurId, $"Voyage programmé #{departId}", $"{dateHeure:dd/MM HH:mm} · {capacite} places", maintenant);
        tx.Commit();
        DernierProgramme = departId;
        return null;
    }

    /// <summary>Supprime un voyage, seulement si AUCUN billet n'a été vendu (sinon il faut l'annuler et rembourser).</summary>
    public string? Supprimer(int departId, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Billets WHERE DepartId = $d", null, ("$d", departId)) > 0)
            return "Des billets ont déjà été vendus pour ce voyage : on ne peut pas le supprimer.";
        if (Scalaire(c, "SELECT COUNT(*) FROM PlacesDepart WHERE DepartId = $d AND Statut = 1", null, ("$d", departId)) > 0)
            return "Un guichet est en train de vendre une place sur ce voyage. Réessayez dans quelques minutes.";

        using var tx = c.BeginTransaction();
        long ligne = Scalaire(c, "SELECT LigneId FROM Departs WHERE Id = $d", tx, ("$d", departId));
        string? date = Commande(c, "SELECT DateHeure FROM Departs WHERE Id = $d", tx, ("$d", departId)).ExecuteScalar() as string;
        Executer(c, "DELETE FROM PlacesDepart WHERE DepartId = $d", tx, ("$d", departId));
        Executer(c, "DELETE FROM Departs WHERE Id = $d", tx, ("$d", departId));
        if (date != null) RenumeroterVagues(c, tx, (int)ligne, Date(date));
        DepotAudit.Ajouter(c, tx, utilisateurId, $"Voyage supprimé #{departId}", "", DateTime.Now);
        tx.Commit();
        return null;
    }

    /// <summary>Clôturer = arrêter la vente (le car va partir). Rouvrir = remettre en vente.</summary>
    public void ChangerStatut(int departId, StatutDepart statut, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        Executer(c, "UPDATE Departs SET Statut = $s WHERE Id = $d", tx, ("$s", (int)statut), ("$d", departId));
        if (statut != StatutDepart.Ouvert)   // plus de vente : on libère les places verrouillées
            Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Statut = 1", tx, ("$d", departId));
        DepotAudit.Ajouter(c, tx, utilisateurId, $"Voyage #{departId} : {statut}", "", DateTime.Now);
        tx.Commit();
    }

    /// <summary>Vague = numéro d'ordre du voyage sur sa ligne dans la journée (V1 = le premier car, V2 = le suivant…).</summary>
    private static void RenumeroterVagues(MySqlConnection c, MySqlTransaction tx, int ligneId, DateTime jour)
    {
        var ids = new List<int>();
        using (var cmd = Commande(c, "SELECT Id FROM Departs WHERE LigneId = $l AND DateHeure >= $d AND DateHeure < $f ORDER BY DateHeure, Id", tx,
                   ("$l", ligneId), ("$d", Texte(jour.Date)), ("$f", Texte(jour.Date.AddDays(1)))))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) ids.Add(r.GetInt32(0));
        for (int i = 0; i < ids.Count; i++)
            Executer(c, "UPDATE Departs SET Vague = $v WHERE Id = $id", tx, ("$v", i + 1), ("$id", ids[i]));
    }
}
