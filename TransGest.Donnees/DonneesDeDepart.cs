using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// Données de départ : agences, lignes, véhicules, chauffeurs et comptes employés (un rôle par compte).
/// Aucun voyage prédéfini : le chef d'agence programme les départs dans son espace « Pilotage ».
/// Les prix et règles sont des valeurs d'exemple, modifiables par l'administrateur.
/// </summary>
public static class DonneesDeDepart
{
    public const string MotDePasseParDefaut = "demo";

    /// <summary>Remplit le référentiel au premier lancement. Les VOYAGES ne sont pas créés ici : c'est le chef d'agence qui les programme.</summary>
    public static void Preparer(BaseDeDonnees db, DateTime aujourdhui)
    {
        using (var c = db.Ouvrir())
        {
            if (Scalaire(c, "SELECT COUNT(*) FROM Agences") == 0) RemplirReferentiel(db);
            // Règle « un employé = un rôle » : si une ancienne base donne plusieurs rôles à un compte
            // (ex. chef.yde = Caissier + Chef d'agence), on ne garde que le plus élevé.
            Executer(c, """
                DELETE ur FROM UtilisateurRoles ur
                JOIN (SELECT UtilisateurId, MAX(Role) AS RoleMax FROM UtilisateurRoles GROUP BY UtilisateurId) x
                  ON x.UtilisateurId = ur.UtilisateurId
                WHERE ur.Role < x.RoleMax
                """);
        }
    }

    private static void RemplirReferentiel(BaseDeDonnees db)
    {
        using var c = db.Ouvrir();
        using var tx = c.BeginTransaction();

        int Agence(string nom, string ville, string code)
        {
            Executer(c, "INSERT INTO Agences (Nom, Ville, Code) VALUES ($n, $v, $c)", tx, ("$n", nom), ("$v", ville), ("$c", code));
            return DernierId(c, tx);
        }
        int yde = Agence("Yaoundé — Mvan", "Yaoundé", "YDE");
        int dla = Agence("Douala — Bonabéri", "Douala", "DLA");
        int baf = Agence("Bafoussam — Centre", "Bafoussam", "BAF");

        void Ligne(int de, int vers, int prix, int prixVip, int duree) =>
            Executer(c, "INSERT INTO Lignes (AgenceDepartId, AgenceArriveeId, PrixStandard, PrixVip, DureeMinutes) VALUES ($a, $b, $p, $v, $d)", tx,
                ("$a", de), ("$b", vers), ("$p", prix), ("$v", prixVip), ("$d", duree));
        Ligne(yde, dla, 6000, 9000, 240); Ligne(dla, yde, 6000, 9000, 240);
        Ligne(yde, baf, 5000, 8000, 300); Ligne(baf, yde, 5000, 8000, 300);
        Ligne(dla, baf, 5000, 8000, 300); Ligne(baf, dla, 5000, 8000, 300);

        // Pas de bus prédéfinis : c'est l'administrateur qui ajoute la flotte (bus de 50 à 90 places).

        void Chauffeur(string nom, string tel, int agence) =>
            Executer(c, "INSERT INTO Chauffeurs (Nom, Telephone, NumeroPermis, AgenceId) VALUES ($n, $t, $p, $a)", tx,
                ("$n", nom), ("$t", tel), ("$p", "PERMIS-" + nom.Split(' ')[0].ToUpperInvariant()), ("$a", agence));
        Chauffeur("Ndzana Éric", "690000001", yde); Chauffeur("Tchoupo Alain", "690000002", yde);
        Chauffeur("Abena Joseph", "690000003", yde); Chauffeur("Essomba Paul", "690000004", yde);
        Chauffeur("Mvondo Luc", "690000005", yde);
        Chauffeur("Ebe Martin", "690000006", dla); Chauffeur("Kenfack Yves", "690000007", dla); Chauffeur("Nana Joël", "690000008", dla);
        Chauffeur("Fotie Serge", "690000009", baf);

        void Compte(string nom, string login, int agence, params Role[] roles)
        {
            var (hash, sel) = MotDePasse.Creer(MotDePasseParDefaut);
            Executer(c, "INSERT INTO Utilisateurs (Nom, Login, MotDePasseHash, Sel, AgenceId, Actif) VALUES ($n, $l, $h, $s, $a, 1)", tx,
                ("$n", nom), ("$l", login), ("$h", hash), ("$s", sel), ("$a", agence));
            int id = DernierId(c, tx);
            foreach (var r in roles)
                Executer(c, "INSERT INTO UtilisateurRoles (UtilisateurId, Role) VALUES ($u, $r)", tx, ("$u", id), ("$r", (int)r));
        }
        Compte("Aminata Njoya", "caissier.yde", yde, Role.Caissier);
        Compte("Jean Fotso", "chef.yde", yde, Role.ChefAgence);
        Compte("Bruno Owona", "controle.yde", yde, Role.Controleur);
        Compte("Christelle Ebogo", "admin", yde, Role.Administrateur);
        Compte("Grace Ewane", "caissier.dla", dla, Role.Caissier);

        tx.Commit();
        new DepotParametres(db).Enregistrer(new Parametres());
    }
}
