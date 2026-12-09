using System.Text.RegularExpressions;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// Ce que seul l'ADMINISTRATEUR peut faire : comptes et rôles, agences, lignes et tarifs, cars et chauffeurs.
/// Chaque méthode qui modifie renvoie null si tout va bien, sinon le message d'erreur à afficher,
/// et laisse une ligne dans le journal d'audit.
/// </summary>
public partial class DepotAdmin : IRepository<Agence>, IRepository<Vehicule>, IRepository<Chauffeur>
{
    // INTERFACE IRepository : la même façon de lister, quel que soit le type d'entité.
    List<Agence> IRepository<Agence>.Lister() => Agences();
    List<Vehicule> IRepository<Vehicule>.Lister() => Vehicules();
    List<Chauffeur> IRepository<Chauffeur>.Lister() => Chauffeurs();

    private readonly BaseDeDonnees _db;
    public DepotAdmin(BaseDeDonnees db) => _db = db;

    // ------------------------------------------------------------------
    // Agences
    // ------------------------------------------------------------------

    public List<Agence> Agences()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, Ville, Code FROM Agences ORDER BY Ville", null);
        var liste = new List<Agence>();
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(new Agence { Id = r.GetInt32(0), Nom = r.GetString(1), Ville = r.GetString(2), Code = r.GetString(3) });
        return liste;
    }

    public string? AjouterAgence(string nom, string ville, string code, int adminId)
    {
        nom = nom.Trim(); ville = ville.Trim(); code = code.Trim().ToUpperInvariant();
        if (nom == "" || ville == "") return "Le nom et la ville de l'agence sont obligatoires.";
        if (!Regex.IsMatch(code, "^[A-Z]{3}$")) return "Le code de l'agence fait 3 lettres (ex. KRI pour Kribi).";
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Agences WHERE Code = $c", null, ("$c", code)) > 0) return $"Le code {code} est déjà utilisé.";
        Executer(c, "INSERT INTO Agences (Nom, Ville, Code) VALUES ($n, $v, $c)", null, ("$n", nom), ("$v", ville), ("$c", code));
        DepotAudit.Ajouter(c, null, adminId, $"Agence créée : {nom} ({code})", "", DateTime.Now);
        return null;
    }

    // ------------------------------------------------------------------
    // Comptes employés
    // ------------------------------------------------------------------

    /// <summary>Tous les comptes, avec leur agence et leur rôle (un rôle par compte).</summary>
    public List<Utilisateur> Utilisateurs()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT u.Id, u.Nom, u.Login, u.AgenceId, u.Actif, a.Nom, a.Ville, a.Code,
                   (SELECT MIN(r.Role) FROM UtilisateurRoles r WHERE r.UtilisateurId = u.Id)
            FROM Utilisateurs u JOIN Agences a ON a.Id = u.AgenceId ORDER BY a.Ville, u.Nom
            """, null);
        var liste = new List<Utilisateur>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var u = new Utilisateur
            {
                Id = r.GetInt32(0), Nom = r.GetString(1), Login = r.GetString(2), AgenceId = r.GetInt32(3), Actif = r.GetInt32(4) == 1,
                Agence = new Agence { Id = r.GetInt32(3), Nom = r.GetString(5), Ville = r.GetString(6), Code = r.GetString(7) }
            };
            if (!r.IsDBNull(8)) u.Roles.Add((Role)r.GetInt32(8));
            liste.Add(u);
        }
        return liste;
    }

    public string? CreerUtilisateur(string nom, string login, string motDePasse, int agenceId, Role role, int adminId)
    {
        nom = nom.Trim(); login = login.Trim().ToLowerInvariant();
        if (nom == "") return "Le nom de l'employé est obligatoire.";
        if (!Regex.IsMatch(login, @"^[a-z0-9._-]{3,30}$")) return "Identifiant : 3 à 30 caractères, lettres minuscules, chiffres, point, tiret.";
        string? erreur = VerifierMotDePasse(motDePasse);
        if (erreur != null) return erreur;

        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Utilisateurs WHERE Login = $l", null, ("$l", login)) > 0) return $"L'identifiant « {login} » existe déjà.";
        using var tx = c.BeginTransaction();
        var (hash, sel) = MotDePasse.Creer(motDePasse);
        Executer(c, "INSERT INTO Utilisateurs (Nom, Login, MotDePasseHash, Sel, AgenceId, Actif) VALUES ($n, $l, $h, $s, $a, 1)", tx,
            ("$n", nom), ("$l", login), ("$h", hash), ("$s", sel), ("$a", agenceId));
        int id = DernierId(c, tx);
        Executer(c, "INSERT INTO UtilisateurRoles (UtilisateurId, Role) VALUES ($u, $r)", tx, ("$u", id), ("$r", (int)role));
        DepotAudit.Ajouter(c, tx, adminId, $"Compte créé : {login}", $"{nom} · {role}", DateTime.Now);
        tx.Commit();
        return null;
    }

    /// <summary>Modifie le nom, l'identifiant et l'agence d'un employé (le mot de passe se change à part).</summary>
    public string? ModifierUtilisateur(int utilisateurId, string nom, string login, int agenceId, int adminId)
    {
        nom = nom.Trim(); login = login.Trim().ToLowerInvariant();
        if (nom == "") return "Le nom de l'employé est obligatoire.";
        if (!Regex.IsMatch(login, @"^[a-z0-9._-]{3,30}$")) return "Identifiant : 3 à 30 caractères, lettres minuscules, chiffres, point, tiret.";
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Utilisateurs WHERE Login = $l AND Id <> $u", null, ("$l", login), ("$u", utilisateurId)) > 0)
            return $"L'identifiant « {login} » est déjà pris par un autre compte.";
        Executer(c, "UPDATE Utilisateurs SET Nom = $n, Login = $l, AgenceId = $a WHERE Id = $u", null,
            ("$n", nom), ("$l", login), ("$a", agenceId), ("$u", utilisateurId));
        DepotAudit.Ajouter(c, null, adminId, $"Compte modifié #{utilisateurId}", $"{nom} · {login}", DateTime.Now);
        return null;
    }

    /// <summary>
    /// Supprime un compte SEULEMENT s'il n'a jamais servi (aucune vente, aucune action dans le journal).
    /// Un compte qui a travaillé se DÉSACTIVE : supprimer ferait perdre « qui a vendu quoi » dans l'historique.
    /// </summary>
    public string? SupprimerUtilisateur(int utilisateurId, int adminId)
    {
        if (utilisateurId == adminId) return "Vous ne pouvez pas supprimer votre propre compte.";
        using var c = _db.Ouvrir();
        long ventes = Scalaire(c, "SELECT COUNT(*) FROM Reservations WHERE VendeurId = $u", null, ("$u", utilisateurId));
        long actions = Scalaire(c, "SELECT COUNT(*) FROM Audit WHERE UtilisateurId = $u", null, ("$u", utilisateurId));
        if (ventes > 0 || actions > 0)
            return $"Ce compte a déjà servi ({ventes} vente(s), {actions} action(s) dans le journal) : on ne peut pas le supprimer sans perdre l'historique. Désactivez-le.";
        string login = Commande(c, "SELECT Login FROM Utilisateurs WHERE Id = $u", null, ("$u", utilisateurId)).ExecuteScalar() as string ?? "";
        using var tx = c.BeginTransaction();
        Executer(c, "DELETE FROM UtilisateurRoles WHERE UtilisateurId = $u", tx, ("$u", utilisateurId));
        Executer(c, "DELETE FROM Utilisateurs WHERE Id = $u", tx, ("$u", utilisateurId));
        DepotAudit.Ajouter(c, tx, adminId, $"Compte supprimé : {login}", "jamais utilisé", DateTime.Now);
        tx.Commit();
        return null;
    }

    /// <summary>Change le rôle d'un employé (il en a toujours un seul).</summary>
    public string? ChangerRole(int utilisateurId, Role role, int adminId)
    {
        if (utilisateurId == adminId && role != Role.Administrateur) return "Vous ne pouvez pas retirer votre propre rôle d'administrateur.";
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        Executer(c, "DELETE FROM UtilisateurRoles WHERE UtilisateurId = $u", tx, ("$u", utilisateurId));
        Executer(c, "INSERT INTO UtilisateurRoles (UtilisateurId, Role) VALUES ($u, $r)", tx, ("$u", utilisateurId), ("$r", (int)role));
        DepotAudit.Ajouter(c, tx, adminId, $"Rôle changé : compte #{utilisateurId}", role.ToString(), DateTime.Now);
        tx.Commit();
        return null;
    }

    /// <summary>Désactiver = l'employé ne peut plus se connecter (on ne supprime jamais : l'historique garde son nom).</summary>
    public string? ChangerActif(int utilisateurId, bool actif, int adminId)
    {
        if (utilisateurId == adminId && !actif) return "Vous ne pouvez pas désactiver votre propre compte.";
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Utilisateurs SET Actif = $a WHERE Id = $u", null, ("$a", actif ? 1 : 0), ("$u", utilisateurId));
        DepotAudit.Ajouter(c, null, adminId, $"Compte #{utilisateurId} {(actif ? "réactivé" : "désactivé")}", "", DateTime.Now);
        return null;
    }

    public string? ReinitialiserMotDePasse(int utilisateurId, string nouveau, int adminId)
    {
        string? erreur = VerifierMotDePasse(nouveau);
        if (erreur != null) return erreur;
        var (hash, sel) = MotDePasse.Creer(nouveau);
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Utilisateurs SET MotDePasseHash = $h, Sel = $s WHERE Id = $u", null, ("$h", hash), ("$s", sel), ("$u", utilisateurId));
        DepotAudit.Ajouter(c, null, adminId, $"Mot de passe réinitialisé : compte #{utilisateurId}", "", DateTime.Now);
        return null;
    }

    private static string? VerifierMotDePasse(string motDePasse) =>
        motDePasse.Length < 6 ? "Le mot de passe doit faire au moins 6 caractères." : null;

    // ------------------------------------------------------------------
    // Lignes et tarifs
    // ------------------------------------------------------------------

    public string? AjouterLigne(int agenceDepart, int agenceArrivee, int prixStandard, int prixVip, int dureeMinutes, int adminId)
    {
        if (agenceDepart == agenceArrivee) return "La ville de départ et la ville d'arrivée doivent être différentes.";
        string? erreur = VerifierTarif(prixStandard, prixVip, dureeMinutes);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Lignes WHERE AgenceDepartId = $a AND AgenceArriveeId = $b", null, ("$a", agenceDepart), ("$b", agenceArrivee)) > 0)
            return "Cette ligne existe déjà : modifiez son tarif.";
        Executer(c, "INSERT INTO Lignes (AgenceDepartId, AgenceArriveeId, PrixStandard, PrixVip, DureeMinutes) VALUES ($a, $b, $p, $v, $d)", null,
            ("$a", agenceDepart), ("$b", agenceArrivee), ("$p", prixStandard), ("$v", prixVip), ("$d", dureeMinutes));
        DepotAudit.Ajouter(c, null, adminId, "Ligne créée", $"{agenceDepart} → {agenceArrivee} · {prixStandard} / {prixVip} FCFA", DateTime.Now);
        return null;
    }

    /// <summary>Nouveau tarif : il s'applique aux PROCHAINES ventes (les billets déjà vendus gardent leur prix).</summary>
    public string? ModifierLigne(int ligneId, int prixStandard, int prixVip, int dureeMinutes, int adminId)
    {
        string? erreur = VerifierTarif(prixStandard, prixVip, dureeMinutes);
        if (erreur != null) return erreur;
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Lignes SET PrixStandard = $p, PrixVip = $v, DureeMinutes = $d WHERE Id = $l", null,
            ("$p", prixStandard), ("$v", prixVip), ("$d", dureeMinutes), ("$l", ligneId));
        DepotAudit.Ajouter(c, null, adminId, $"Tarif modifié : ligne #{ligneId}", $"{prixStandard} / {prixVip} FCFA · {dureeMinutes} min", DateTime.Now);
        return null;
    }

    private static string? VerifierTarif(int prixStandard, int prixVip, int duree) =>
        prixStandard <= 0 || prixVip <= 0 ? "Les prix doivent être positifs."
        : prixVip < prixStandard ? "Le prix VIP ne peut pas être inférieur au prix Standard."
        : duree < 30 ? "La durée du trajet doit faire au moins 30 minutes."
        : null;

    // ------------------------------------------------------------------
    // Cars et chauffeurs
    // ------------------------------------------------------------------

    public List<Vehicule> Vehicules()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Immatriculation, Modele, Classe, Capacite, AgenceId FROM Vehicules ORDER BY AgenceId, Classe, Immatriculation", null);
        var liste = new List<Vehicule>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Vehicule { Id = r.GetInt32(0), Immatriculation = r.GetString(1), Modele = r.GetString(2), Classe = (Classe)r.GetInt32(3), Capacite = r.GetInt32(4), AgenceId = r.GetInt32(5) });
        return liste;
    }

    public string? AjouterVehicule(string immatriculation, string modele, Classe classe, int capacite, int agenceId, int adminId)
    {
        immatriculation = immatriculation.Trim().ToUpperInvariant(); modele = modele.Trim();
        if (immatriculation == "" || modele == "") return "L'immatriculation et le modèle sont obligatoires.";
        if (capacite < 50 || capacite > 90) return "Un bus de ligne a entre 50 et 90 places.";
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Vehicules WHERE Immatriculation = $i", null, ("$i", immatriculation)) > 0) return "Cette immatriculation existe déjà.";
        Executer(c, "INSERT INTO Vehicules (Immatriculation, Modele, Classe, Capacite, AgenceId) VALUES ($i, $m, $c, $n, $a)", null,
            ("$i", immatriculation), ("$m", modele), ("$c", (int)classe), ("$n", capacite), ("$a", agenceId));
        DepotAudit.Ajouter(c, null, adminId, $"Car ajouté : {immatriculation}", $"{modele} · {capacite} places", DateTime.Now);
        return null;
    }

    public List<Chauffeur> Chauffeurs()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone, ''), IFNULL(NumeroPermis, ''), AgenceId FROM Chauffeurs ORDER BY AgenceId, Nom", null);
        var liste = new List<Chauffeur>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Chauffeur { Id = r.GetInt32(0), Nom = r.GetString(1), Telephone = r.GetString(2), NumeroPermis = r.GetString(3), AgenceId = r.GetInt32(4) });
        return liste;
    }

    public string? AjouterChauffeur(string nom, string telephone, string permis, int agenceId, int adminId)
    {
        nom = nom.Trim(); telephone = telephone.Trim(); permis = permis.Trim().ToUpperInvariant();
        if (nom == "" || telephone == "" || permis == "") return "Nom, téléphone et numéro de permis sont obligatoires.";
        using var c = _db.Ouvrir();
        Executer(c, "INSERT INTO Chauffeurs (Nom, Telephone, NumeroPermis, AgenceId) VALUES ($n, $t, $p, $a)", null,
            ("$n", nom), ("$t", telephone), ("$p", permis), ("$a", agenceId));
        DepotAudit.Ajouter(c, null, adminId, $"Chauffeur ajouté : {nom}", permis, DateTime.Now);
        return null;
    }
}
