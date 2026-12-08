using TransGest.Core.Modeles.Personnes;
using TransGest.Data.Securite;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>
/// >>> FONCTIONNALITE : DONNÉES DE DÉMONSTRATION (Sarah)
/// Au premier lancement (base vide), on met quelques postes, lignes, cars, chauffeurs, employés et départs
/// pour pouvoir tester tout de suite le guichet. Mot de passe des comptes de démo : demo.
/// </summary>
public static class Demonstration
{
    public static void Remplir(BaseDeDonnees db)
    {
        using var c = db.Ouvrir();
        if (Compter(c, "SELECT COUNT(*) FROM Agences") > 0) return;   // déjà rempli

        int Agence(string nom, string ville, string code)
        {
            Executer(c, "INSERT INTO Agences (Nom, Ville, Code) VALUES (@n, @v, @c)", ("@n", nom), ("@v", ville), ("@c", code));
            return (int)DernierId(c);
        }
        int yde = Agence("Yaoundé — Mvan", "Yaoundé", "YDE");
        int dla = Agence("Douala — Bonabéri", "Douala", "DLA");
        int baf = Agence("Bafoussam — Centre", "Bafoussam", "BAF");

        int Ligne(int de, int vers, int prix, int vip, int duree)
        {
            Executer(c, "INSERT INTO Lignes (AgenceDepartId, AgenceArriveeId, PrixStandard, PrixVip, DureeMinutes) VALUES (@a, @b, @p, @v, @d)",
                ("@a", de), ("@b", vers), ("@p", prix), ("@v", vip), ("@d", duree));
            return (int)DernierId(c);
        }
        int ydeDla = Ligne(yde, dla, 6000, 9000, 240);
        int dlaYde = Ligne(dla, yde, 6000, 9000, 240);
        int ydeBaf = Ligne(yde, baf, 5000, 8000, 300);

        int Car(string immat, string modele, Classe classe, int places, int agence)
        {
            Executer(c, "INSERT INTO Vehicules (Immatriculation, Modele, Classe, Capacite, AgenceId) VALUES (@i, @m, @c, @n, @a)",
                ("@i", immat), ("@m", modele), ("@c", (int)classe), ("@n", places), ("@a", agence));
            return (int)DernierId(c);
        }
        int car1 = Car("LT 457 AB", "Coaster", Classe.Standard, 70, yde);
        int car2 = Car("CE 210 VP", "Bus VIP", Classe.Vip, 45, yde);
        int car3 = Car("LT 889 DL", "Coaster", Classe.Standard, 70, dla);

        int Chauffeur(string nom, string tel, string permis, int agence)
        {
            Executer(c, "INSERT INTO Chauffeurs (Nom, Telephone, NumeroPermis, AgenceId) VALUES (@n, @t, @p, @a)",
                ("@n", nom), ("@t", tel), ("@p", permis), ("@a", agence));
            return (int)DernierId(c);
        }
        int ch1 = Chauffeur("Essomba Paul", "690000001", "CM-2219", yde);
        int ch2 = Chauffeur("Ndzana Éric", "690000002", "CM-3301", yde);
        int ch3 = Chauffeur("Ebe Martin", "690000006", "CM-4410", dla);

        // Départs d'aujourd'hui et de demain
        var jour = DateTime.Today;
        void Depart(int ligne, int car, int chauffeur, DateTime quand) =>
            Executer(c, "INSERT INTO Departs (LigneId, VehiculeId, ChauffeurId, DateHeure, Statut) VALUES (@l, @v, @c, @d, 0)",
                ("@l", ligne), ("@v", car), ("@c", chauffeur), ("@d", quand));
        for (int j = 0; j < 2; j++)
        {
            Depart(ydeDla, car1, ch1, jour.AddDays(j).AddHours(8));
            Depart(ydeDla, car2, ch2, jour.AddDays(j).AddHours(10));
            Depart(ydeBaf, car1, ch1, jour.AddDays(j).AddHours(14));
            Depart(dlaYde, car3, ch3, jour.AddDays(j).AddHours(9));
            Depart(ydeDla, car2, ch2, jour.AddDays(j).AddHours(18));
        }

        // Comptes de démonstration (mot de passe : demo)
        void Compte(string nom, string login, Role role, int agence) =>
            Executer(c, "INSERT IGNORE INTO Employes (Nom, Login, MotDePasseHash, Role, AgenceId, Actif) VALUES (@n, @l, @h, @r, @a, 1)",
                ("@n", nom), ("@l", login), ("@h", MotDePasse.Hacher("demo")), ("@r", (int)role), ("@a", agence));
        Compte("Aminata Njoya", "caissier", Role.Caissier, yde);
        Compte("Jean Fotso", "chef", Role.ChefAgence, yde);
        Compte("Bruno Owona", "controleur", Role.Controleur, yde);

        db.Journaliser(c, "Données de démonstration créées");
    }
}
