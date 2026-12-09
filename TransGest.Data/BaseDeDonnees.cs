using MySqlConnector;

namespace TransGest.Data;

/// <summary>
/// La base MySQL (WAMP) partagée par toutes les machines du réseau.
/// Une machine fait office de SERVEUR (WAMP lancé) ; les autres s'y connectent avec son adresse IP.
/// Toutes les requêtes utilisent des PARAMÈTRES (@nom), jamais du texte collé dans le SQL (contre l'injection SQL).
/// </summary>
public sealed class BaseDeDonnees
{
    public const string NomBase = "transgest";
    private const string Utilisateur = "transgest";
    private const string MotDePasse = "transgest";

    /// <summary>Adresse du serveur : « localhost » sur la machine qui a WAMP, son IP (ex. 192.168.1.20) sur les autres.</summary>
    public string Serveur { get; }

    /// <summary>L'employé connecté sur CETTE machine (pour le journal d'activité).</summary>
    public int? UtilisateurId { get; set; }

    /// <summary>La base utilisée : « transgest » au départ, « transgest_complet » quand l'application branche les dépôts dessus.</summary>
    public string NomDeLaBase { get; }

    /// <summary>
    /// >>> FONCTIONNALITE : BRANCHEMENT SUR LA VERSION COMPLÈTE
    /// true = les dépôts de l'équipe travaillent dans la base de l'application (transgest_complet) :
    /// le journal va dans la table Audit et chaque écriture augmente le numéro de version, pour que les autres machines se mettent à jour.
    /// </summary>
    public static bool BaseComplete { get; private set; }

    public BaseDeDonnees(string serveur) : this(serveur, NomBase, creerTables: true) { }

    /// <summary>Branche les dépôts sur une base qui existe déjà (celle de l'application), sans créer d'autres tables.</summary>
    public static BaseDeDonnees SurBaseComplete(string serveur, string nomBase)
    {
        BaseComplete = true;
        return new BaseDeDonnees(serveur, nomBase, creerTables: false);
    }

    private BaseDeDonnees(string serveur, string nomBase, bool creerTables)
    {
        Serveur = string.IsNullOrWhiteSpace(serveur) ? "localhost" : serveur.Trim();
        NomDeLaBase = nomBase;
        if (!creerTables) return;
        // 1) Créer la base si elle n'existe pas encore, 2) créer les tables.
        using (var c = new MySqlConnection(Chaine(avecBase: false)))
        {
            c.Open();
            Executer(c, $"CREATE DATABASE IF NOT EXISTS {NomDeLaBase} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci");
        }
        using var c2 = Ouvrir();
        Executer(c2, Schema);
    }

    private string Chaine(bool avecBase) =>
        $"Server={Serveur};Port=3306;User ID={Utilisateur};Password={MotDePasse};" +
        (avecBase ? $"Database={NomDeLaBase};" : "") + "Connection Timeout=5;Persist Security Info=true;AllowPublicKeyRetrieval=true;";

    public MySqlConnection Ouvrir()
    {
        var c = new MySqlConnection(Chaine(avecBase: true));
        c.Open();
        return c;
    }

    // ------------------------------------------------------------------
    // Petits outils utilisés par tous les dépôts
    // ------------------------------------------------------------------

    public static MySqlCommand Commande(MySqlConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (nom, valeur) in parametres) cmd.Parameters.AddWithValue(nom, valeur ?? DBNull.Value);
        return cmd;
    }

    public static int Executer(MySqlConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        int n;
        using (var cmd = Commande(c, sql, parametres)) n = cmd.ExecuteNonQuery();
        // Sur la base de l'application : on signale le changement aux autres machines (elles rechargent leurs écrans)
        if (BaseComplete && EstUneEcriture(sql))
            using (var v = Commande(c, "UPDATE VersionDonnees SET Numero = Numero + 1 WHERE Id = 1")) v.ExecuteNonQuery();
        return n;
    }

    private static bool EstUneEcriture(string sql)
    {
        string debut = sql.TrimStart().ToUpperInvariant();
        return debut.StartsWith("INSERT") || debut.StartsWith("UPDATE") || debut.StartsWith("DELETE");
    }

    public static long Compter(MySqlConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        using var cmd = Commande(c, sql, parametres);
        return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
    }

    public static long DernierId(MySqlConnection c) => Compter(c, "SELECT LAST_INSERT_ID()");

    // >>> FONCTIONNALITE : JOURNAL D'ACTIVITÉ (ce que l'admin voit en direct depuis sa machine)
    /// <summary>Note une action dans la table Activites. Toutes les machines écrivent dans la même table.</summary>
    public void Journaliser(MySqlConnection c, string action)
    {
        if (BaseComplete)   // base de l'application : même journal que le reste (table Audit, vu par l'administrateur)
            Executer(c, "INSERT INTO Audit (UtilisateurId, Action, Motif, Date) VALUES (@u, @a, @p, @d)",
                ("@u", UtilisateurId ?? 0), ("@a", action), ("@p", "Poste " + Environment.MachineName), ("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
        else
            Executer(c, "INSERT INTO Activites (DateHeure, EmployeId, Poste, Action) VALUES (NOW(), @e, @p, @a)",
                ("@e", UtilisateurId), ("@p", Environment.MachineName), ("@a", action));
    }

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Agences (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Ville VARCHAR(100) NOT NULL,
            Code VARCHAR(3) NOT NULL UNIQUE);
        CREATE TABLE IF NOT EXISTS Lignes (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            AgenceDepartId INT NOT NULL, AgenceArriveeId INT NOT NULL,
            PrixStandard DECIMAL(10,0) NOT NULL, PrixVip DECIMAL(10,0) NOT NULL, DureeMinutes INT NOT NULL,
            FOREIGN KEY (AgenceDepartId) REFERENCES Agences(Id), FOREIGN KEY (AgenceArriveeId) REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Employes (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Telephone VARCHAR(20),
            Login VARCHAR(50) NOT NULL UNIQUE, MotDePasseHash VARCHAR(200) NOT NULL, Role INT NOT NULL,
            AgenceId INT NULL, Actif INT NOT NULL DEFAULT 1,
            FOREIGN KEY (AgenceId) REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Vehicules (
            Id INT AUTO_INCREMENT PRIMARY KEY, Immatriculation VARCHAR(20) NOT NULL UNIQUE, Modele VARCHAR(100) NOT NULL,
            Classe INT NOT NULL, Capacite INT NOT NULL, AgenceId INT NOT NULL,
            FOREIGN KEY (AgenceId) REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Chauffeurs (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Telephone VARCHAR(20),
            NumeroPermis VARCHAR(30) NOT NULL, AgenceId INT NOT NULL,
            FOREIGN KEY (AgenceId) REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Departs (
            Id INT AUTO_INCREMENT PRIMARY KEY, LigneId INT NOT NULL, VehiculeId INT NOT NULL, ChauffeurId INT NOT NULL,
            DateHeure DATETIME NOT NULL, Statut INT NOT NULL DEFAULT 0,
            FOREIGN KEY (LigneId) REFERENCES Lignes(Id), FOREIGN KEY (VehiculeId) REFERENCES Vehicules(Id),
            FOREIGN KEY (ChauffeurId) REFERENCES Chauffeurs(Id));
        CREATE TABLE IF NOT EXISTS Clients (
            Id INT AUTO_INCREMENT PRIMARY KEY, Nom VARCHAR(100) NOT NULL, Telephone VARCHAR(20), NumeroCni VARCHAR(30));
        CREATE TABLE IF NOT EXISTS Reservations (
            Id INT AUTO_INCREMENT PRIMARY KEY, DepartId INT NOT NULL, ClientId INT NOT NULL, NumeroSiege INT NOT NULL,
            Montant DECIMAL(10,0) NOT NULL, VendeurId INT NULL, CreeeLe DATETIME NOT NULL, Statut INT NOT NULL DEFAULT 0,
            FOREIGN KEY (DepartId) REFERENCES Departs(Id), FOREIGN KEY (ClientId) REFERENCES Clients(Id),
            FOREIGN KEY (VendeurId) REFERENCES Employes(Id));
        CREATE TABLE IF NOT EXISTS Paiements (
            Id INT AUTO_INCREMENT PRIMARY KEY, ReservationId INT NOT NULL, Moyen VARCHAR(30) NOT NULL,
            Montant DECIMAL(10,0) NOT NULL, Frais DECIMAL(10,0) NOT NULL, DatePaiement DATETIME NOT NULL, Reference VARCHAR(50),
            FOREIGN KEY (ReservationId) REFERENCES Reservations(Id));
        CREATE TABLE IF NOT EXISTS Billets (
            Id INT AUTO_INCREMENT PRIMARY KEY, ReservationId INT NOT NULL, Numero VARCHAR(30) NOT NULL UNIQUE,
            EmisLe DATETIME NOT NULL, Statut INT NOT NULL DEFAULT 0,
            FOREIGN KEY (ReservationId) REFERENCES Reservations(Id));
        CREATE TABLE IF NOT EXISTS Activites (
            Id INT AUTO_INCREMENT PRIMARY KEY, DateHeure DATETIME NOT NULL, EmployeId INT NULL,
            Poste VARCHAR(100) NOT NULL, Action VARCHAR(300) NOT NULL);
        """;
}
