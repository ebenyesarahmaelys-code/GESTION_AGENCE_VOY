using System.Globalization;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace TransGest.Data;

/// <summary>
/// La base MySQL (WAMP) PARTAGÉE par toutes les machines du réseau.
/// Une machine fait office de SERVEUR (WAMP lancé) ; les autres s'y connectent avec son adresse IP.
/// Ainsi, ce que fait la caisse sur un PC apparaît chez l'admin sur un autre PC (voir Surveillance).
/// Toutes les requêtes utilisent des PARAMÈTRES : jamais de texte collé dans le SQL (contre l'injection SQL).
/// </summary>
public sealed class BaseDeDonnees
{
    public const string NomBase = "transgest_complet";
    private const string Compte = "transgest";
    private const string MotDePasseCompte = "transgest";

    /// <summary>« localhost » sur la machine qui a WAMP, son adresse IP (ex. 192.168.1.20) sur les autres.</summary>
    public string Serveur { get; }

    /// <summary>Ce que l'on montre à l'écran (ex. « 192.168.1.20 »).</summary>
    public string Chemin => Serveur;

    public BaseDeDonnees(string serveur)
    {
        Serveur = string.IsNullOrWhiteSpace(serveur) ? "localhost" : serveur.Trim();
        // 1) créer la base si besoin  2) créer les tables  3) compléter une base plus ancienne
        using (var c0 = new MySqlConnection(Chaine(avecBase: false)))
        {
            c0.Open();
            using var cmd = c0.CreateCommand();
            cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS {NomBase} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";
            cmd.ExecuteNonQuery();
        }
        using var c = Ouvrir();
        Executer(c, Schema);
        Executer(c, "INSERT IGNORE INTO VersionDonnees (Id, Numero) VALUES (1, 0)");
        Migrer(c);
    }

    private string Chaine(bool avecBase) =>
        $"Server={Serveur};Port=3306;User ID={Compte};Password={MotDePasseCompte};" +
        (avecBase ? $"Database={NomBase};" : "") + "Connection Timeout=5;Persist Security Info=true;AllowPublicKeyRetrieval=true;";

    public MySqlConnection Ouvrir()
    {
        var c = new MySqlConnection(Chaine(avecBase: true));
        c.Open();
        // PIPES_AS_CONCAT : « a || b » colle deux textes (comme avant) au lieu de faire un OU logique.
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SET SESSION sql_mode = 'PIPES_AS_CONCAT,NO_ENGINE_SUBSTITUTION'";
        cmd.ExecuteNonQuery();
        return c;
    }

    /// <summary>Numéro de version des données (augmente à chaque modification, sur n'importe quelle machine).</summary>
    public long Version()
    {
        using var c = Ouvrir();
        return Scalaire(c, "SELECT Numero FROM VersionDonnees WHERE Id = 1");
    }

    // ------------------------------------------------------------------
    // Petits outils utilisés par tous les dépôts
    // ------------------------------------------------------------------

    /// <summary>Prépare une commande avec ses paramètres. tx : la transaction en cours (obligatoire si elle existe).</summary>
    internal static MySqlCommand Commande(MySqlConnection c, string sql, MySqlTransaction? tx, params (string Nom, object? Valeur)[] parametres)
    {
        var cmd = c.CreateCommand();
        // Les requêtes écrivent les paramètres « $nom » : MySQL les veut sous la forme « @nom ».
        cmd.CommandText = Regex.Replace(sql, @"\$(\w+)", "@$1").Replace(" AS INTEGER)", " AS SIGNED)");
        cmd.Transaction = tx;
        foreach (var (nom, valeur) in parametres)
        {
            object? v = valeur is DateTime d ? Texte(d) : valeur;   // les dates sont rangées en texte « 2026-11-30 08:00:00 »
            cmd.Parameters.AddWithValue(nom.Replace("$", "@"), v ?? DBNull.Value);
        }
        return cmd;
    }

    internal static int Executer(MySqlConnection c, string sql, MySqlTransaction? tx = null, params (string, object?)[] p)
    {
        using var cmd = Commande(c, sql, tx, p);
        int n = cmd.ExecuteNonQuery();
        // >>> FONCTIONNALITE : MACHINES INTERCONNECTÉES
        // Chaque écriture augmente le numéro de version : les autres machines le voient et se rechargent.
        string debut = sql.TrimStart().ToUpperInvariant();
        if ((debut.StartsWith("INSERT") || debut.StartsWith("UPDATE") || debut.StartsWith("DELETE") || debut.StartsWith("REPLACE"))
            && !debut.Contains("VERSIONDONNEES"))
        {
            if (tx == null)
            {
                using var v = Commande(c, "UPDATE VersionDonnees SET Numero = Numero + 1 WHERE Id = 1", null);
                v.ExecuteNonQuery();
            }
            else
            {
                // Dans une transaction (ex. une vente), on passe par une connexion à part :
                // la ligne VersionDonnees n'est pas bloquée pendant toute la vente (pas d'attente entre guichets).
                using var c2 = new MySqlConnection(c.ConnectionString);
                c2.Open();
                using var v = Commande(c2, "UPDATE VersionDonnees SET Numero = Numero + 1 WHERE Id = 1", null);
                v.ExecuteNonQuery();
            }
        }
        return n;
    }

    internal static long Scalaire(MySqlConnection c, string sql, MySqlTransaction? tx = null, params (string, object?)[] p)
    {
        using var cmd = Commande(c, sql, tx, p);
        object? r = cmd.ExecuteScalar();
        return r == null || r is DBNull ? 0 : Convert.ToInt64(r, CultureInfo.InvariantCulture);
    }

    /// <summary>Id de la dernière ligne insérée.</summary>
    internal static int DernierId(MySqlConnection c, MySqlTransaction? tx) =>
        (int)Scalaire(c, "SELECT LAST_INSERT_ID();", tx);

    /// <summary>Les dates sont stockées en texte « 2026-11-30 08:00:00 » (triable et lisible).</summary>
    internal static string Texte(DateTime d) => d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    internal static DateTime Date(string s) => DateTime.ParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>
    /// Mises à jour d'une base déjà créée par une version précédente : on ajoute les colonnes qui manquent
    /// (ALTER TABLE), sans rien effacer. Ici : le mot de passe des comptes clients (espace voyageur).
    /// </summary>
    /// <summary>La première lettre (A à Z) pas encore utilisée par un voyage de ce poste ce jour-là.</summary>
    internal static string LettreLibre(MySqlConnection c, MySqlTransaction? tx, int agenceId, string jour)
    {
        var prises = new HashSet<string>();
        using (var cmd = Commande(c, "SELECT Lettre FROM Departs WHERE AgenceId = $a AND substr(DateHeure, 1, 10) = $j AND Lettre IS NOT NULL", tx, ("$a", agenceId), ("$j", jour)))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) prises.Add(r.GetString(0));
        for (char l = 'A'; l <= 'Z'; l++)
            if (!prises.Contains(l.ToString())) return l.ToString();
        for (char l = 'A'; l <= 'Z'; l++)   // plus de 26 voyages dans la journée (rare)
            if (!prises.Contains("Z" + l)) return "Z" + l;
        return "ZZ";
    }

    /// <summary>Les voyages sans lettre d'embarquement en reçoivent une, dans l'ordre des heures de départ.</summary>
    private static void Migrer(MySqlConnection c)
    {
        // Le n° de CNI du client s'appelle NumeroCni, comme dans le dépôt clients de l'équipe (TransGest.Data/Depots/DepotClients.cs).
        // Une base créée avant (colonne « Cni ») est renommée toute seule, sans perdre les données.
        if (Scalaire(c, "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Clients' AND COLUMN_NAME = 'Cni'") > 0)
            Executer(c, "ALTER TABLE Clients CHANGE Cni NumeroCni VARCHAR(50) NULL");

        // >>> Colonnes ajoutées pour les papiers des cars, le suivi des voyages (GO / arrivée) et la distance des lignes
        AjouterColonne(c, "Vehicules", "FinVisite", "VARCHAR(10) NULL");
        AjouterColonne(c, "Vehicules", "FinAssurance", "VARCHAR(10) NULL");
        AjouterColonne(c, "Vehicules", "Kilometrage", "INT NOT NULL DEFAULT 0");
        AjouterColonne(c, "Vehicules", "KmDerniereVidange", "INT NOT NULL DEFAULT 0");
        AjouterColonne(c, "Chauffeurs", "FinPermis", "VARCHAR(10) NULL");
        AjouterColonne(c, "Departs", "ParLe", "VARCHAR(19) NULL");
        AjouterColonne(c, "Departs", "ArriveLe", "VARCHAR(19) NULL");
        AjouterColonne(c, "Lignes", "DistanceKm", "INT NOT NULL DEFAULT 0");

        var sansLettre = new List<(int Id, int Agence, string Jour)>();
        using (var cmd = Commande(c, "SELECT Id, AgenceId, substr(DateHeure, 1, 10) FROM Departs WHERE Lettre IS NULL ORDER BY DateHeure, Id", null))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) sansLettre.Add((r.GetInt32(0), r.GetInt32(1), r.GetString(2)));
        foreach (var d in sansLettre)
            Executer(c, "UPDATE Departs SET Lettre = $l WHERE Id = $id", null, ("$l", LettreLibre(c, null, d.Agence, d.Jour)), ("$id", d.Id));
    }

    /// <summary>Ajoute une colonne à une table existante si elle n'y est pas encore (base créée par une version précédente).</summary>
    private static void AjouterColonne(MySqlConnection c, string table, string colonne, string definition)
    {
        if (Scalaire(c, "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = $t AND COLUMN_NAME = $c", null,
                ("$t", table), ("$c", colonne)) == 0)
            Executer(c, $"ALTER TABLE {table} ADD COLUMN {colonne} {definition}");
    }

    /// <summary>« 2026-12-09 » ↔ DateTime (dates sans heure : fin de visite technique, d'assurance, de permis).</summary>
    internal static string? Jour(DateTime? d) => d?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    internal static DateTime? JourOuNull(object? v) =>
        v is string s && s.Length >= 10 ? DateTime.ParseExact(s[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture) : null;

    // ------------------------------------------------------------------
    // Les tables (créées une seule fois : IF NOT EXISTS)
    // ------------------------------------------------------------------

    // Dates rangées en texte « 2026-11-30 08:00:00 » (VARCHAR(19)) : triables et lisibles, comme avant.
    private const string Schema = """
        CREATE TABLE IF NOT EXISTS VersionDonnees (Id INT PRIMARY KEY, Numero BIGINT NOT NULL);

        CREATE TABLE IF NOT EXISTS Agences (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Ville VARCHAR(100) NOT NULL, Code VARCHAR(10) NOT NULL UNIQUE);

        CREATE TABLE IF NOT EXISTS Lignes (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            AgenceDepartId INT NOT NULL, AgenceArriveeId INT NOT NULL,
            PrixStandard INT NOT NULL, PrixVip INT NOT NULL, DureeMinutes INT NOT NULL,
            FOREIGN KEY (AgenceDepartId) REFERENCES Agences(Id), FOREIGN KEY (AgenceArriveeId) REFERENCES Agences(Id));

        CREATE TABLE IF NOT EXISTS Vehicules (
            Id INT AUTO_INCREMENT PRIMARY KEY, Immatriculation VARCHAR(20) NOT NULL UNIQUE, Modele VARCHAR(100) NOT NULL,
            Classe INT NOT NULL, Capacite INT NOT NULL, AgenceId INT NOT NULL,
            FOREIGN KEY (AgenceId) REFERENCES Agences(Id));

        CREATE TABLE IF NOT EXISTS Chauffeurs (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Telephone VARCHAR(30), NumeroPermis VARCHAR(50),
            AgenceId INT NOT NULL, FOREIGN KEY (AgenceId) REFERENCES Agences(Id));

        CREATE TABLE IF NOT EXISTS Departs (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            LigneId INT NOT NULL, AgenceId INT NOT NULL, VehiculeId INT NOT NULL, ChauffeurId INT NOT NULL,
            DateHeure VARCHAR(19) NOT NULL, Vague INT NOT NULL, Statut INT NOT NULL DEFAULT 0, SeuilAlerte INT NOT NULL DEFAULT 90,
            Lettre VARCHAR(5) NULL,
            INDEX IX_Departs_Jour (AgenceId, DateHeure),
            FOREIGN KEY (LigneId) REFERENCES Lignes(Id), FOREIGN KEY (AgenceId) REFERENCES Agences(Id),
            FOREIGN KEY (VehiculeId) REFERENCES Vehicules(Id), FOREIGN KEY (ChauffeurId) REFERENCES Chauffeurs(Id));

        CREATE TABLE IF NOT EXISTS PlacesDepart (
            DepartId INT NOT NULL, Numero INT NOT NULL,
            Statut INT NOT NULL DEFAULT 0, VerrouilleeJusqua VARCHAR(19) NULL, VerrouilleePar INT NULL,
            PRIMARY KEY (DepartId, Numero), FOREIGN KEY (DepartId) REFERENCES Departs(Id));

        CREATE TABLE IF NOT EXISTS Clients (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(150) NOT NULL, Telephone VARCHAR(30) NOT NULL, NumeroCni VARCHAR(50), Email VARCHAR(150),
            MotDePasseHash VARCHAR(200) NULL, Sel VARCHAR(200) NULL, InscritLe VARCHAR(19) NULL);

        CREATE TABLE IF NOT EXISTS CodesClients (
            ClientId INT PRIMARY KEY, CodeHash VARCHAR(200) NOT NULL, Sel VARCHAR(200) NOT NULL,
            Expire VARCHAR(19) NOT NULL, Essais INT NOT NULL DEFAULT 0);

        CREATE TABLE IF NOT EXISTS Reservations (
            Id INT AUTO_INCREMENT PRIMARY KEY, ClientId INT NULL, DepartId INT NOT NULL,
            Date VARCHAR(19) NOT NULL, Statut INT NOT NULL, Montant INT NOT NULL, Canal VARCHAR(20) NOT NULL, VendeurId INT NULL,
            Code VARCHAR(20) NULL, ConfirmeeLe VARCHAR(19) NULL, ConfirmeePar INT NULL, CodePromo VARCHAR(30) NULL,
            Remise INT NOT NULL DEFAULT 0,
            FOREIGN KEY (ClientId) REFERENCES Clients(Id), FOREIGN KEY (DepartId) REFERENCES Departs(Id));

        CREATE TABLE IF NOT EXISTS Billets (
            Id INT AUTO_INCREMENT PRIMARY KEY, Numero VARCHAR(40) NOT NULL UNIQUE,
            ReservationId INT NOT NULL, DepartId INT NOT NULL,
            Siege INT NOT NULL, NomPassager VARCHAR(150) NOT NULL, Telephone VARCHAR(30), Cni VARCHAR(50),
            Classe INT NOT NULL, Prix INT NOT NULL, Statut INT NOT NULL,
            INDEX IX_Billets_Depart (DepartId),
            FOREIGN KEY (ReservationId) REFERENCES Reservations(Id), FOREIGN KEY (DepartId) REFERENCES Departs(Id));

        CREATE TABLE IF NOT EXISTS Bagages (
            Id INT AUTO_INCREMENT PRIMARY KEY, BilletId INT NOT NULL,
            Code VARCHAR(40) NOT NULL UNIQUE, Poids DOUBLE NOT NULL, Frais INT NOT NULL,
            FOREIGN KEY (BilletId) REFERENCES Billets(Id));

        CREATE TABLE IF NOT EXISTS Paiements (
            Id INT AUTO_INCREMENT PRIMARY KEY, ReservationId INT NOT NULL,
            Montant INT NOT NULL, Moyen INT NOT NULL, Type INT NOT NULL, Reference VARCHAR(100), Date VARCHAR(19) NOT NULL,
            FOREIGN KEY (ReservationId) REFERENCES Reservations(Id));

        CREATE TABLE IF NOT EXISTS Utilisateurs (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(150) NOT NULL, Login VARCHAR(60) NOT NULL UNIQUE,
            MotDePasseHash VARCHAR(200) NOT NULL, Sel VARCHAR(200) NOT NULL, AgenceId INT NOT NULL,
            Actif INT NOT NULL DEFAULT 1, FOREIGN KEY (AgenceId) REFERENCES Agences(Id));

        CREATE TABLE IF NOT EXISTS UtilisateurRoles (
            UtilisateurId INT NOT NULL, Role INT NOT NULL,
            PRIMARY KEY (UtilisateurId, Role), FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id));

        CREATE TABLE IF NOT EXISTS Audit (
            Id INT AUTO_INCREMENT PRIMARY KEY, UtilisateurId INT NOT NULL, Action VARCHAR(500) NOT NULL,
            Motif VARCHAR(500), Date VARCHAR(19) NOT NULL);

        CREATE TABLE IF NOT EXISTS Parametres (Cle VARCHAR(100) PRIMARY KEY, Valeur INT NOT NULL);

        CREATE TABLE IF NOT EXISTS Promotions (
            Id INT AUTO_INCREMENT PRIMARY KEY, Code VARCHAR(30) NOT NULL UNIQUE, Libelle VARCHAR(200) NOT NULL, Pourcent INT NOT NULL,
            LigneId INT NULL, Classe INT NULL, Debut VARCHAR(19) NOT NULL, Fin VARCHAR(19) NOT NULL,
            Active INT NOT NULL DEFAULT 1, CreeePar INT NULL, CreeeLe VARCHAR(19) NOT NULL);

        CREATE TABLE IF NOT EXISTS Notifications (
            Id INT AUTO_INCREMENT PRIMARY KEY, Cible VARCHAR(100) NOT NULL, Titre VARCHAR(200) NOT NULL, Message VARCHAR(1000) NOT NULL,
            Type VARCHAR(30) NOT NULL, Date VARCHAR(19) NOT NULL);

        CREATE TABLE IF NOT EXISTS NotificationsLues (
            NotificationId INT NOT NULL, Lecteur VARCHAR(100) NOT NULL,
            PRIMARY KEY (NotificationId, Lecteur), FOREIGN KEY (NotificationId) REFERENCES Notifications(Id));

        CREATE TABLE IF NOT EXISTS Colis (
            Id INT AUTO_INCREMENT PRIMARY KEY, Code VARCHAR(20) NOT NULL UNIQUE, DepartId INT NOT NULL,
            ExpNom VARCHAR(150) NOT NULL, ExpTelephone VARCHAR(30) NOT NULL, ExpEmail VARCHAR(150), ExpCni VARCHAR(50),
            DestNom VARCHAR(150) NOT NULL, DestTelephone VARCHAR(30) NOT NULL, DestEmail VARCHAR(150),
            Contenu VARCHAR(200) NOT NULL, Poids DOUBLE NOT NULL, Valeur INT NOT NULL DEFAULT 0, Fragile INT NOT NULL DEFAULT 0,
            Prix INT NOT NULL, Moyen INT NOT NULL, Statut INT NOT NULL DEFAULT 0, Charge INT NOT NULL DEFAULT 0,
            CreeLe VARCHAR(19) NOT NULL, CreePar INT NULL, ParLe VARCHAR(19) NULL, ArriveLe VARCHAR(19) NULL,
            RetireLe VARCHAR(19) NULL, RetirePar INT NULL, RetraitCni VARCHAR(50) NULL,
            INDEX IX_Colis_Depart (DepartId), FOREIGN KEY (DepartId) REFERENCES Departs(Id));

        CREATE TABLE IF NOT EXISTS ListeAttente (
            Id INT AUTO_INCREMENT PRIMARY KEY, ClientId INT NOT NULL, DepartId INT NULL, LigneId INT NOT NULL, Jour VARCHAR(10) NOT NULL,
            AutoProchain INT NOT NULL DEFAULT 0, InscritLe VARCHAR(19) NOT NULL, Statut INT NOT NULL DEFAULT 0,
            ProposeDepartId INT NULL, ProposeSiege INT NULL, Expire VARCHAR(19) NULL,
            INDEX IX_Attente (LigneId, Jour, Statut), FOREIGN KEY (ClientId) REFERENCES Clients(Id));

        CREATE TABLE IF NOT EXISTS RapportsEnvoyes (
            Id INT AUTO_INCREMENT PRIMARY KEY, AgenceId INT NOT NULL, Jour VARCHAR(10) NOT NULL,
            EnvoyePar INT NOT NULL, EnvoyeLe VARCHAR(19) NOT NULL, Billets INT NOT NULL, Montant INT NOT NULL,
            Voyages INT NOT NULL, Remplissage INT NOT NULL, Commentaire VARCHAR(1000), Lu INT NOT NULL DEFAULT 0);
        """;
}
