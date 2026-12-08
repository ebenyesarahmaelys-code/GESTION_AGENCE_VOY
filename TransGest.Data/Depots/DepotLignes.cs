using TransGest.Core.Interfaces;

using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

public class DepotLignes : IRepository<Ligne>
{
    private readonly BaseDeDonnees _db;
    public DepotLignes(BaseDeDonnees db) => _db = db;

    // Requête commune : on joint Agences deux fois pour obtenir la ville de départ et la ville d'arrivée.
    private const string SelectLignes =
        "SELECT l.Id, l.AgenceDepartId, l.AgenceArriveeId, ad.Ville, aa.Ville, l.DureeMinutes, l.PrixStandard, l.PrixVip " +
        "FROM Lignes l " +
        "JOIN Agences ad ON ad.Id = l.AgenceDepartId " +
        "JOIN Agences aa ON aa.Id = l.AgenceArriveeId ";

    // >>> FONCTIONNALITE : LISTER (Read)
    /// <summary>Renvoie toutes les lignes, avec la ville de départ et la ville d'arrivée.</summary>
    public List<Ligne> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectLignes + "ORDER BY ad.Ville, aa.Ville");
        using var r = cmd.ExecuteReader();
        var liste = new List<Ligne>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

    // >>> FONCTIONNALITE : TROUVER (Read)
    /// <summary>Cherche une ligne par son numéro ; renvoie null si elle n'existe pas.</summary>
    public Ligne? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectLignes + "WHERE l.Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : AJOUTER (Create)
    /// <summary>Ajoute une ligne après vérification. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Ajouter(Ligne l)
    {
        string? erreur = Verifier(l);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Lignes WHERE AgenceDepartId = @d AND AgenceArriveeId = @a",
            ("@d", l.AgenceDepartId), ("@a", l.AgenceArriveeId)) > 0)
            return "Cette ligne existe déjà.";
        Executer(c, "INSERT INTO Lignes (AgenceDepartId, AgenceArriveeId, PrixStandard, PrixVip, DureeMinutes) VALUES (@d, @a, @ps, @pv, @du)",
            ("@d", l.AgenceDepartId), ("@a", l.AgenceArriveeId), ("@ps", l.PrixStandard), ("@pv", l.PrixVip), ("@du", l.DureeMinutes));
        l.Id = (int)DernierId(c);
        _db.Journaliser(c, $"Ligne ajoutée (n°{l.Id})");
        return null;
    }

    // >>> FONCTIONNALITE : MODIFIER (Update)
    /// <summary>Modifie une ligne existante, sans créer de doublon. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Modifier(Ligne l)
    {
        string? erreur = Verifier(l);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Lignes WHERE AgenceDepartId = @d AND AgenceArriveeId = @a AND Id <> @id",
            ("@d", l.AgenceDepartId), ("@a", l.AgenceArriveeId), ("@id", l.Id)) > 0)
            return "Cette ligne existe déjà.";
        int n = Executer(c, "UPDATE Lignes SET AgenceDepartId = @d, AgenceArriveeId = @a, PrixStandard = @ps, PrixVip = @pv, DureeMinutes = @du WHERE Id = @id",
            ("@d", l.AgenceDepartId), ("@a", l.AgenceArriveeId), ("@ps", l.PrixStandard), ("@pv", l.PrixVip), ("@du", l.DureeMinutes), ("@id", l.Id));
        if (n == 0) return "Ligne introuvable.";
        _db.Journaliser(c, $"Ligne modifiée (n°{l.Id})");
        return null;
    }

    // >>> FONCTIONNALITE : SUPPRIMER (Delete)
    /// <summary>Supprime une ligne, sauf si elle a des départs. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Departs WHERE LigneId = @id", ("@id", id)) > 0)
            return "Cette ligne a des départs : impossible de la supprimer.";
        int n = Executer(c, "DELETE FROM Lignes WHERE Id = @id", ("@id", id));
        if (n == 0) return "Ligne introuvable.";
        _db.Journaliser(c, $"Ligne supprimée (n°{id})");
        return null;
    }

    // ------------------------------------------------------------------
    // Règles de validation d'une ligne (renvoie null si tout est correct)
    private static string? Verifier(Ligne l)
    {
        if (l.AgenceDepartId <= 0) return "L'agence de départ est obligatoire.";
        if (l.AgenceArriveeId <= 0) return "L'agence d'arrivée est obligatoire.";
        if (l.AgenceDepartId == l.AgenceArriveeId) return "L'agence de départ doit être différente de l'agence d'arrivée.";
        if (l.PrixStandard <= 0) return "Le prix standard doit être supérieur à 0.";
        if (l.PrixVip <= 0) return "Le prix VIP doit être supérieur à 0.";
        if (l.DureeMinutes <= 0) return "La durée doit être supérieure à 0 minute.";
        return null;
    }

    // Transforme une ligne du résultat SQL en objet Ligne.
    // Ordre des colonnes du SELECT : 0 Id, 1 AgenceDepartId, 2 AgenceArriveeId,
    // 3 VilleDepart, 4 VilleArrivee, 5 DureeMinutes, 6 PrixStandard, 7 PrixVip
    private static Ligne Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            AgenceDepartId = r.GetInt32(1),
            AgenceArriveeId = r.GetInt32(2),
            VilleDepart = r.GetString(3),
            VilleArrivee = r.GetString(4),
            DureeMinutes = r.GetInt32(5),
            PrixStandard = r.GetDecimal(6),
            PrixVip = r.GetDecimal(7)
        };
}