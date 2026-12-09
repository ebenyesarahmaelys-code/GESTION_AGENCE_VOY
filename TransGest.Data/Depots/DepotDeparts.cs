using MySqlConnector;
using TransGest.Core.Interfaces;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>
/// Départs (Louis, branche feature/departs) : créer, lister, départs du jour, clôturer.
/// Règles : date dans le futur ; un car ou un chauffeur ne peut pas avoir deux départs à moins de 2 h d'écart.
/// </summary>
public class DepotDeparts : IRepository<Depart>
{
    private readonly BaseDeDonnees _db;
    public DepotDeparts(BaseDeDonnees db) => _db = db;

    // Requête commune : un départ + son trajet « Ville → Ville » grâce à deux jointures (Lignes puis Agences).
    private const string SelectDepart = """
        SELECT d.Id, d.LigneId, d.VehiculeId, d.ChauffeurId, d.DateHeure, d.Statut,
               CONCAT(a1.Ville, ' → ', a2.Ville)
        FROM Departs d
        JOIN Lignes l ON l.Id = d.LigneId
        JOIN Agences a1 ON a1.Id = l.AgenceDepartId
        JOIN Agences a2 ON a2.Id = l.AgenceArriveeId
        """;

    // Deux départs du même car (ou du même chauffeur) doivent être séparés d'au moins 2 heures.
    private const int FenetreHeures = 2;

    // >>> FONCTIONNALITE : LISTER LES DEPARTS (Read)
    public List<Depart> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " ORDER BY d.DateHeure");
        using var r = cmd.ExecuteReader();
        var liste = new List<Depart>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER UN DEPART (Read)
    public Depart? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : CREER UN DEPART (Create)
    public string? Ajouter(Depart d)
    {
        string? erreur = Verifier(d);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        erreur = VerifierLiens(c, d) ?? VerifierConflits(c, d);
        if (erreur != null) return erreur;
        Executer(c, "INSERT INTO Departs (LigneId, VehiculeId, ChauffeurId, DateHeure, Statut) VALUES (@l, @v, @ch, @dh, @s)",
            ("@l", d.LigneId), ("@v", d.VehiculeId), ("@ch", d.ChauffeurId), ("@dh", d.DateHeure), ("@s", (int)StatutDepart.Ouvert));
        d.Id = (int)DernierId(c);
        d.Statut = StatutDepart.Ouvert;
        _db.Journaliser(c, $"Départ créé : {Trajet(c, d.LigneId)} le {d.DateHeure:dd/MM/yyyy HH:mm}");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER UN DEPART (Update)
    // Seul un départ encore ouvert peut être modifié. Le statut ne change que par Cloturer.
    public string? Modifier(Depart d)
    {
        string? erreur = Verifier(d);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE Id = @id", ("@id", d.Id)) == 0) return "Départ introuvable.";
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE Id = @id AND Statut = @s", ("@id", d.Id), ("@s", (int)StatutDepart.Ouvert)) == 0)
            return "Seul un départ ouvert peut être modifié.";
        erreur = VerifierLiens(c, d) ?? VerifierConflits(c, d);
        if (erreur != null) return erreur;
        Executer(c, "UPDATE Departs SET LigneId = @l, VehiculeId = @v, ChauffeurId = @ch, DateHeure = @dh WHERE Id = @id",
            ("@l", d.LigneId), ("@v", d.VehiculeId), ("@ch", d.ChauffeurId), ("@dh", d.DateHeure), ("@id", d.Id));
        _db.Journaliser(c, $"Départ modifié : {Trajet(c, d.LigneId)} le {d.DateHeure:dd/MM/yyyy HH:mm}");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER UN DEPART (Delete)
    // On refuse si des clients ont déjà réservé un siège sur ce départ.
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Reservations WHERE DepartId = @id", ("@id", id)) > 0) return "Ce départ a des réservations : impossible de le supprimer.";
        int n = Executer(c, "DELETE FROM Departs WHERE Id = @id", ("@id", id));
        if (n == 0) return "Départ introuvable.";
        _db.Journaliser(c, $"Départ supprimé (n°{id})");
        return null;
    }

    // >>> FONCTIONNALITE : AFFICHER LES DEPARTS DU JOUR (Read)
    public List<Depart> DuJour(DateTime jour)
    {
        DateTime debut = jour.Date;          // aujourd'hui à 00:00
        DateTime fin = debut.AddDays(1);     // demain à 00:00
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectDepart + " WHERE d.DateHeure >= @debut AND d.DateHeure < @fin ORDER BY d.DateHeure",
            ("@debut", debut), ("@fin", fin));
        using var r = cmd.ExecuteReader();
        var liste = new List<Depart>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : CLOTURER UN DEPART (Update du statut)
    // Un départ clôturé n'est plus en vente. On ne clôture qu'un départ encore ouvert.
    public string? Cloturer(int departId)
    {
        using var c = _db.Ouvrir();
        int n = Executer(c, "UPDATE Departs SET Statut = @nouveau WHERE Id = @id AND Statut = @ouvert",
            ("@nouveau", (int)StatutDepart.Cloture), ("@id", departId), ("@ouvert", (int)StatutDepart.Ouvert));
        if (n == 0) return "Départ introuvable ou déjà clôturé.";
        _db.Journaliser(c, $"Départ clôturé (n°{departId})");
        return null;
    }

    // ------------------------------------------------------------------
    private static string? Verifier(Depart d)
    {
        if (d.LigneId <= 0) return "La ligne est obligatoire.";
        if (d.VehiculeId <= 0) return "Le car est obligatoire.";
        if (d.ChauffeurId <= 0) return "Le chauffeur est obligatoire.";
        if (d.DateHeure <= DateTime.Now) return "La date et l'heure du départ doivent être dans le futur.";
        return null;
    }

    // On vérifie que la ligne, le car et le chauffeur choisis existent vraiment.
    private static string? VerifierLiens(MySqlConnection c, Depart d)
    {
        if (Compter(c, "SELECT COUNT(*) FROM Lignes WHERE Id = @id", ("@id", d.LigneId)) == 0) return "Cette ligne n'existe pas.";
        if (Compter(c, "SELECT COUNT(*) FROM Vehicules WHERE Id = @id", ("@id", d.VehiculeId)) == 0) return "Ce car n'existe pas.";
        if (Compter(c, "SELECT COUNT(*) FROM Chauffeurs WHERE Id = @id", ("@id", d.ChauffeurId)) == 0) return "Ce chauffeur n'existe pas.";
        return null;
    }

    // Un car (ou un chauffeur) ne peut pas avoir un autre départ à moins de 2 h avant ou après.
    // « Id <> @id » : en modification, le départ ne doit pas être en conflit avec lui-même.
    private static string? VerifierConflits(MySqlConnection c, Depart d)
    {
        DateTime debut = d.DateHeure.AddHours(-FenetreHeures);
        DateTime fin = d.DateHeure.AddHours(FenetreHeures);
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE VehiculeId = @x AND Id <> @id AND DateHeure > @debut AND DateHeure < @fin",
                ("@x", d.VehiculeId), ("@id", d.Id), ("@debut", debut), ("@fin", fin)) > 0)
            return "Ce car a déjà un départ à moins de 2 h de cet horaire.";
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE ChauffeurId = @x AND Id <> @id AND DateHeure > @debut AND DateHeure < @fin",
                ("@x", d.ChauffeurId), ("@id", d.Id), ("@debut", debut), ("@fin", fin)) > 0)
            return "Ce chauffeur a déjà un départ à moins de 2 h de cet horaire.";
        return null;
    }

    // Texte « Yaoundé → Douala » d'une ligne, utilisé pour le journal d'activité.
    private static string Trajet(MySqlConnection c, int ligneId)
    {
        using var cmd = Commande(c, """
            SELECT CONCAT(a1.Ville, ' → ', a2.Ville)
            FROM Lignes l
            JOIN Agences a1 ON a1.Id = l.AgenceDepartId
            JOIN Agences a2 ON a2.Id = l.AgenceArriveeId
            WHERE l.Id = @id
            """, ("@id", ligneId));
        return cmd.ExecuteScalar()?.ToString() ?? "";
    }

    private static Depart Lire(MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            LigneId = r.GetInt32(1),
            VehiculeId = r.GetInt32(2),
            ChauffeurId = r.GetInt32(3),
            DateHeure = r.GetDateTime(4),
            Statut = (StatutDepart)r.GetInt32(5),
            Trajet = r.GetString(6)
        };
}
