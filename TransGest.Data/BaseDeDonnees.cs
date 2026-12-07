using Microsoft.Data.Sqlite;

namespace TransGest.Data;

/// <summary>
/// Le fichier SQLite (transgest.db) : ouverture et création des tables au premier lancement.
/// Toutes les requêtes utilisent des PARAMÈTRES ($nom), jamais du texte collé dans le SQL (contre l'injection SQL).
/// </summary>
public sealed class BaseDeDonnees
{
    public string Chemin { get; }

    public BaseDeDonnees(string chemin)
    {
        Chemin = chemin;
        Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
        using var c = Ouvrir();
        Executer(c, Schema);
    }

    /// <summary>Emplacement par défaut : %AppData%\TransGest\transgest.db</summary>
    public static string CheminParDefaut() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "transgest.db");

    public SqliteConnection Ouvrir()
    {
        var c = new SqliteConnection($"Data Source={Chemin}");
        c.Open();
        Executer(c, "PRAGMA foreign_keys = ON;");
        return c;
    }

    // ------------------------------------------------------------------
    // Petits outils utilisés par tous les dépôts
    // ------------------------------------------------------------------

    public static SqliteCommand Commande(SqliteConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (nom, valeur) in parametres) cmd.Parameters.AddWithValue(nom, valeur ?? DBNull.Value);
        return cmd;
    }

    public static int Executer(SqliteConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        using var cmd = Commande(c, sql, parametres);
        return cmd.ExecuteNonQuery();
    }

    public static long Compter(SqliteConnection c, string sql, params (string nom, object? valeur)[] parametres)
    {
        using var cmd = Commande(c, sql, parametres);
        return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
    }

    public static long DernierId(SqliteConnection c) => Compter(c, "SELECT last_insert_rowid()");

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Agences (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL, Ville TEXT NOT NULL, Code TEXT NOT NULL UNIQUE);
        CREATE TABLE IF NOT EXISTS Lignes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            AgenceDepartId INTEGER NOT NULL REFERENCES Agences(Id), AgenceArriveeId INTEGER NOT NULL REFERENCES Agences(Id),
            PrixStandard REAL NOT NULL, PrixVip REAL NOT NULL, DureeMinutes INTEGER NOT NULL);
        CREATE TABLE IF NOT EXISTS Employes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL, Telephone TEXT, Login TEXT NOT NULL UNIQUE,
            MotDePasseHash TEXT NOT NULL, Role INTEGER NOT NULL, AgenceId INTEGER REFERENCES Agences(Id), Actif INTEGER NOT NULL DEFAULT 1);
        CREATE TABLE IF NOT EXISTS Vehicules (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Immatriculation TEXT NOT NULL UNIQUE, Modele TEXT NOT NULL,
            Classe INTEGER NOT NULL, Capacite INTEGER NOT NULL, AgenceId INTEGER NOT NULL REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Chauffeurs (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL, Telephone TEXT, NumeroPermis TEXT NOT NULL,
            AgenceId INTEGER NOT NULL REFERENCES Agences(Id));
        CREATE TABLE IF NOT EXISTS Departs (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, LigneId INTEGER NOT NULL REFERENCES Lignes(Id),
            VehiculeId INTEGER NOT NULL REFERENCES Vehicules(Id), ChauffeurId INTEGER NOT NULL REFERENCES Chauffeurs(Id),
            DateHeure TEXT NOT NULL, Statut INTEGER NOT NULL DEFAULT 0);
        CREATE TABLE IF NOT EXISTS Clients (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL, Telephone TEXT, NumeroCni TEXT);
        CREATE TABLE IF NOT EXISTS Reservations (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, DepartId INTEGER NOT NULL REFERENCES Departs(Id),
            ClientId INTEGER NOT NULL REFERENCES Clients(Id), NumeroSiege INTEGER NOT NULL, Montant REAL NOT NULL,
            VendeurId INTEGER REFERENCES Employes(Id), CreeeLe TEXT NOT NULL, Statut INTEGER NOT NULL DEFAULT 0);
        CREATE TABLE IF NOT EXISTS Paiements (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, ReservationId INTEGER NOT NULL REFERENCES Reservations(Id),
            Moyen TEXT NOT NULL, Montant REAL NOT NULL, Frais REAL NOT NULL, Date TEXT NOT NULL, Reference TEXT);
        CREATE TABLE IF NOT EXISTS Billets (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, ReservationId INTEGER NOT NULL REFERENCES Reservations(Id),
            Numero TEXT NOT NULL UNIQUE, EmisLe TEXT NOT NULL, Statut INTEGER NOT NULL DEFAULT 0);
        """;
}
