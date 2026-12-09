using TransGest.Core.Interfaces;
using TransGest.Core.Modeles.Personnes;
using TransGest.Data.Securite;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// CONNEXION : fait (Sarah).   CRUD DES EMPLOYÉS : à compléter par TRACY (branche feature/crud-employes)
// =====================================================================
public class DepotEmployes : IRepository<Employe>
{
    private readonly BaseDeDonnees _db;

    public DepotEmployes(BaseDeDonnees db)
    {
        _db = db;
        CreerAdministrateurParDefaut();
    }

    // >>> FONCTIONNALITE : CONNEXION
    // Renvoie l'employé si le login et le mot de passe sont bons, sinon null.
    // POLYMORPHISME : on renvoie un Employe, qui est en réalité un Caissier, un Administrateur...
    public Employe? Connecter(string login, string motDePasse)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone,''), Login, MotDePasseHash, Role, IFNULL(AgenceId,0), Actif FROM Employes WHERE Login = @l",
            ("@l", login.Trim().ToLowerInvariant()));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var e = Lire(r);
        if (!e.Actif || !MotDePasse.Verifier(motDePasse, e.MotDePasseHash)) return null;
        r.Close();
        _db.UtilisateurId = e.Id;
        _db.Journaliser(c, $"Connexion de {e.Nom} ({e.Role})");
        return e;
    }

    /// <summary>Au premier lancement : un compte admin / admin123 pour pouvoir entrer.</summary>
    private void CreerAdministrateurParDefaut()
    {
        using var c = _db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Employes") > 0) return;
        Executer(c, "INSERT INTO Employes (Nom, Login, MotDePasseHash, Role, Actif) VALUES ('Administrateur', 'admin', @h, @r, 1)",
            ("@h", MotDePasse.Hacher("admin123")), ("@r", (int)Role.Administrateur));
    }

        /// <summary>Renvoie tous les employés, triés par nom.</summary>
    public List<Employe> Lister()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone,''), Login, MotDePasseHash, Role, IFNULL(AgenceId,0), Actif FROM Employes ORDER BY Nom");
        using var r = cmd.ExecuteReader();
        var liste = new List<Employe>();
        while (r.Read()) liste.Add(Lire(r));
        return liste;
    }

         /// <summary>Cherche un employé par son numéro ; renvoie null s'il n'existe pas.</summary>
    public Employe? Trouver(int id)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone,''), Login, MotDePasseHash, Role, IFNULL(AgenceId,0), Actif FROM Employes WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }
       /// <summary>Crée un compte employé : le mot de passe est haché avant l'enregistrement.</summary>
    public string? Ajouter(Employe e, string motDePasse)
    {
        string? erreur = Verifier(e);
        if (erreur != null) return erreur;
        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 6)
            return "Le mot de passe doit contenir au moins 6 caractères.";
        using var c = _db.Ouvrir();
        string login = e.Login.Trim().ToLowerInvariant();
                if (Compter(c, "SELECT COUNT(*) FROM Employes WHERE Login = @l", ("@l", login)) > 0)
            return $"L'identifiant {login} est déjà utilisé.";
        Executer(c, "INSERT INTO Employes (Nom, Telephone, Login, MotDePasseHash, Role, AgenceId, Actif) VALUES (@n, @t, @l, @h, @r, @a, @ac)",
            ("@n", e.Nom.Trim()), ("@t", e.Telephone?.Trim() ?? ""), ("@l", login), ("@h", MotDePasse.Hacher(motDePasse)),
            ("@r", (int)e.Role), ("@a", e.AgenceId > 0 ? (object)e.AgenceId : DBNull.Value), ("@ac", e.Actif ? 1 : 0));
        e.Id = (int)DernierId(c);
        e.Login = login;
        _db.Journaliser(c, $"Employé ajouté : {e.Nom} ({e.Role})");
        return null;
    }

    // Version exigée par l'interface IRepository : elle ne reçoit pas de mot de passe, donc on la refuse.
    public string? Ajouter(Employe e) => "Un mot de passe est nécessaire : utilisez Ajouter(employé, motDePasse).";
        /// <summary>Modifie le nom, le téléphone, l'agence et l'état actif d'un employé. Renvoie null si tout va bien, sinon le message d'erreur.</summary>
    public string? Modifier(Employe e)
    {
        string? erreur = Verifier(e);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        int n = Executer(c, "UPDATE Employes SET Nom = @n, Telephone = @t, AgenceId = @a, Actif = @ac WHERE Id = @id",
            ("@n", e.Nom.Trim()), ("@t", e.Telephone?.Trim() ?? ""),
            ("@a", e.AgenceId > 0 ? (object)e.AgenceId : DBNull.Value), ("@ac", e.Actif ? 1 : 0), ("@id", e.Id));
        if (n == 0) return "Employé introuvable.";
        _db.Journaliser(c, $"Employé modifié : {e.Nom} ({e.Role})");
        return null;
    }

       /// <summary>Supprime un employé. S'il a déjà vendu des billets, on le désactive au lieu de le supprimer, pour garder l'historique des ventes.</summary>
    public string? Supprimer(int id)
    {
        using var c = _db.Ouvrir();
        if (id == _db.UtilisateurId) return "Vous ne pouvez pas supprimer votre propre compte.";
        if (Compter(c, "SELECT COUNT(*) FROM Employes WHERE Id = @id", ("@id", id)) == 0) return "Employé introuvable.";
        if (Compter(c, "SELECT COUNT(*) FROM Reservations WHERE VendeurId = @id", ("@id", id)) > 0)
        {
            Executer(c, "UPDATE Employes SET Actif = 0 WHERE Id = @id", ("@id", id));
            _db.Journaliser(c, $"Employé désactivé (n°{id}) : il a déjà vendu des billets");
            return "Cet employé a déjà vendu des billets : il a été désactivé au lieu d'être supprimé.";
        }
        Executer(c, "DELETE FROM Employes WHERE Id = @id", ("@id", id));
        _db.Journaliser(c, $"Employé supprimé (n°{id})");
        return null;
    }

    // Règles de validation d'un employé (renvoie null si tout est correct)
    private static string? Verifier(Employe e)
    {
        if (string.IsNullOrWhiteSpace(e.Nom)) return "Le nom de l'employé est obligatoire.";
        if (string.IsNullOrWhiteSpace(e.Login)) return "L'identifiant (login) est obligatoire.";
        return null;
    }

    private static Employe Lire(MySqlConnector.MySqlDataReader r)
    {
        var e = Employe.Creer((Role)r.GetInt32(5));
        e.Id = r.GetInt32(0);
        e.Nom = r.GetString(1);
        e.Telephone = r.GetString(2);
        e.Login = r.GetString(3);
        e.MotDePasseHash = r.GetString(4);
        e.AgenceId = r.GetInt32(6);
        e.Actif = r.GetInt32(7) == 1;
        return e;
    }
}