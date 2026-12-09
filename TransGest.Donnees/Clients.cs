using System.Text.RegularExpressions;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Un client retrouvé à la caisse (téléphone, CNI ou nom), avec ses points et la réduction de son prochain voyage.</summary>
public record ClientReconnu(int Id, string Nom, int Points, int Remise);

/// <summary>Un billet du client, pour « Mes voyages ».</summary>
public record VoyageClient(int BilletId, int ReservationId, int DepartId, string Numero, string Trajet, DateTime Depart, int Vague, int Siege,
    string Passager, Classe Classe, int Prix, StatutBillet Statut, string Canal, MoyenPaiement Moyen, string Code, bool Confirmee, string Lettre)
{
    /// <summary>Le code à donner au contrôleur à l'embarquement (ex. A33).</summary>
    public string CodeEmbarquement => $"{Lettre}{Siege:00}";
}

/// <summary>
/// L'ESPACE CLIENT (voyageur) : créer son compte, se connecter avec son téléphone, chercher un voyage,
/// retrouver ses billets (ceux achetés en ligne ET ceux achetés au guichet avec le même numéro).
/// </summary>
public class DepotClients
{
    private readonly BaseDeDonnees _db;
    public DepotClients(BaseDeDonnees db) => _db = db;

    /// <summary>
    /// Points fidélité d'un client : 5 points par voyage payé (un achat dont au moins un billet n'est pas annulé),
    /// avec les paliers -50 % et voyage gratuit (voir Tarifs). Rien à saisir : tout est calculé ici.
    /// </summary>
    public int Points(int clientId)
    {
        using var c = _db.Ouvrir();
        return Points(c, null, clientId, new DepotParametres(_db).Lire());
    }

    /// <summary>Nombre de voyages payés (achats non annulés) : la base du calcul des points.</summary>
    internal static int VoyagesPayes(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction? tx, int clientId) =>
        (int)Scalaire(c, """
            SELECT COUNT(*) FROM Reservations r WHERE r.ClientId = $c AND r.Statut = $p
              AND EXISTS (SELECT 1 FROM Billets b WHERE b.ReservationId = r.Id AND b.Statut <> $a)
            """, tx, ("$c", clientId), ("$p", (int)StatutReservation.Payee), ("$a", (int)StatutBillet.Annule));

    internal static int Points(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction? tx, int clientId, Parametres regles) =>
        Tarifs.Points(VoyagesPayes(c, tx, clientId), regles);

    /// <summary>Points du client qui a ce téléphone (même recherche que la vente au guichet). 0 si inconnu.</summary>
    public int PointsParTelephone(string telephone) => Reconnaitre(telephone, "", "")?.Points ?? 0;

    /// <summary>
    /// >>> FONCTIONNALITE : LA CAISSE RECONNAÎT LE CLIENT — par son téléphone, sa CNI ou son nom complet.
    /// Renvoie le client et ses points (null si on ne le connaît pas encore).
    /// </summary>
    public ClientReconnu? Reconnaitre(string telephone, string cni, string nom)
    {
        telephone = Normaliser(telephone); cni = (cni ?? "").Trim(); nom = (nom ?? "").Trim();
        if (telephone.Length < 9 && cni.Length < 5 && nom.Length < 5) return null;
        using var c = _db.Ouvrir();
        long id = 0;
        if (telephone.Length >= 9)
            id = Scalaire(c, "SELECT Id FROM Clients WHERE REPLACE(REPLACE(Telephone, ' ', ''), '-', '') = $t ORDER BY Id LIMIT 1", null, ("$t", telephone));
        if (id == 0 && cni.Length >= 5)
            id = Scalaire(c, "SELECT Id FROM Clients WHERE REPLACE(NumeroCni, ' ', '') = $c ORDER BY Id LIMIT 1", null, ("$c", cni.Replace(" ", "")));
        if (id == 0 && nom.Length >= 5 && Scalaire(c, "SELECT COUNT(*) FROM Clients WHERE LOWER(Nom) = LOWER($n)", null, ("$n", nom)) == 1)
            id = Scalaire(c, "SELECT Id FROM Clients WHERE LOWER(Nom) = LOWER($n)", null, ("$n", nom));
        if (id == 0) return null;
        var regles = new DepotParametres(_db).Lire();
        string nomClient = Commande(c, "SELECT Nom FROM Clients WHERE Id = $id", null, ("$id", id)).ExecuteScalar() as string ?? "";
        int points = Points(c, null, (int)id, regles);
        return new ClientReconnu((int)id, nomClient, points, Tarifs.RemiseFidelite(points, regles));
    }

    /// <summary>Le téléphone sert d'identifiant : on garde seulement les chiffres (ex. « 6 77 12 34 56 » → 677123456).</summary>
    public static string Normaliser(string telephone) => Regex.Replace(telephone ?? "", @"\D", "");

    /// <summary>
    /// Crée le compte. Si ce téléphone a déjà acheté au guichet (client sans mot de passe), on ACTIVE ce client :
    /// il retrouve ainsi tous ses anciens billets.
    /// </summary>
    public string? Inscrire(string nom, string telephone, string cni, string email, string motDePasse)
    {
        nom = nom.Trim(); telephone = Normaliser(telephone); cni = cni.Trim(); email = email.Trim();
        if (nom == "") return "Le nom est obligatoire.";
        if (!Regex.IsMatch(telephone, @"^6\d{8}$")) return "Numéro de téléphone camerounais attendu : 9 chiffres commençant par 6.";
        if (motDePasse.Length < 6) return "Le mot de passe doit faire au moins 6 caractères.";

        using var c = _db.Ouvrir();
        var (hash, sel) = MotDePasse.Creer(motDePasse);
        long existant = Scalaire(c, "SELECT Id FROM Clients WHERE REPLACE(REPLACE(Telephone, ' ', ''), '-', '') = $t ORDER BY Id LIMIT 1", null, ("$t", telephone));
        if (existant > 0)
        {
            if (Scalaire(c, "SELECT COUNT(*) FROM Clients WHERE Id = $id AND MotDePasseHash IS NOT NULL", null, ("$id", existant)) > 0)
                return "Un compte existe déjà avec ce numéro. Connectez-vous.";
            Executer(c, "UPDATE Clients SET Nom = $n, NumeroCni = $c, Email = $e, MotDePasseHash = $h, Sel = $s, InscritLe = $d WHERE Id = $id", null,
                ("$n", nom), ("$c", cni), ("$e", email), ("$h", hash), ("$s", sel), ("$d", Texte(DateTime.Now)), ("$id", existant));
            return null;
        }
        Executer(c, "INSERT INTO Clients (Nom, Telephone, NumeroCni, Email, MotDePasseHash, Sel, InscritLe) VALUES ($n, $t, $c, $e, $h, $s, $d)", null,
            ("$n", nom), ("$t", telephone), ("$c", cni), ("$e", email), ("$h", hash), ("$s", sel), ("$d", Texte(DateTime.Now)));
        return null;
    }

    public Client? Connecter(string telephone, string motDePasse)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT Id, Nom, Telephone, IFNULL(NumeroCni, ''), IFNULL(Email, ''), MotDePasseHash, Sel
            FROM Clients WHERE REPLACE(REPLACE(Telephone, ' ', ''), '-', '') = $t AND MotDePasseHash IS NOT NULL ORDER BY Id LIMIT 1
            """, null, ("$t", Normaliser(telephone)));
        using var r = cmd.ExecuteReader();
        if (!r.Read() || !MotDePasse.Verifier(motDePasse, r.GetString(5), r.GetString(6))) return null;
        return new Client { Id = r.GetInt32(0), Nom = r.GetString(1), Telephone = r.GetString(2), Cni = r.GetString(3), Email = r.GetString(4) };
    }

    // ------------------------------------------------------------------
    // >>> FONCTIONNALITE : MOT DE PASSE OUBLIÉ (code à 6 chiffres envoyé par e-mail, valable 15 minutes)
    // Le code n'est jamais rangé en clair : seulement son empreinte (comme les mots de passe). 5 essais au maximum.
    // ------------------------------------------------------------------

    public const int MinutesCode = 15, EssaisCode = 5;

    /// <summary>Le compte voyageur de ce téléphone (null s'il n'existe pas ou n'a pas de mot de passe).</summary>
    public (int Id, string Nom, string Email)? CompteParTelephone(string telephone)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT Id, Nom, IFNULL(Email, '') FROM Clients
            WHERE REPLACE(REPLACE(Telephone, ' ', ''), '-', '') = $t AND MotDePasseHash IS NOT NULL ORDER BY Id LIMIT 1
            """, null, ("$t", Normaliser(telephone)));
        using var r = cmd.ExecuteReader();
        return r.Read() ? (r.GetInt32(0), r.GetString(1), r.GetString(2)) : null;
    }

    /// <summary>Crée un nouveau code pour ce client (l'ancien ne marche plus) et le renvoie pour l'envoyer par e-mail.</summary>
    public string CreerCode(int clientId, DateTime maintenant)
    {
        string code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var (hash, sel) = MotDePasse.Creer(code);
        using var c = _db.Ouvrir();
        Executer(c, "REPLACE INTO CodesClients (ClientId, CodeHash, Sel, Expire, Essais) VALUES ($c, $h, $s, $e, 0)", null,
            ("$c", clientId), ("$h", hash), ("$s", sel), ("$e", Texte(maintenant.AddMinutes(MinutesCode))));
        return code;
    }

    /// <summary>Vérifie le code et, s'il est bon, enregistre le nouveau mot de passe. Renvoie null si tout est bon, sinon le problème.</summary>
    public string? ChangerAvecCode(string telephone, string code, string nouveauMotDePasse, DateTime maintenant)
    {
        if (nouveauMotDePasse.Length < 6) return "Le mot de passe doit faire au moins 6 caractères.";
        var compte = CompteParTelephone(telephone);
        if (compte == null) return "Aucun compte voyageur avec ce numéro.";
        using var c = _db.Ouvrir();
        string? hash = null, sel = null, expire = null; int essais = 0;
        using (var cmd = Commande(c, "SELECT CodeHash, Sel, Expire, Essais FROM CodesClients WHERE ClientId = $c", null, ("$c", compte.Value.Id)))
        using (var r = cmd.ExecuteReader())
            if (r.Read()) { hash = r.GetString(0); sel = r.GetString(1); expire = r.GetString(2); essais = r.GetInt32(3); }
        if (hash == null) return "Demandez d'abord un code.";
        if (Date(expire!) < maintenant) return "Ce code a expiré : demandez-en un nouveau.";
        if (essais >= EssaisCode) return "Trop d'essais : demandez un nouveau code.";
        if (!MotDePasse.Verifier(code.Trim(), hash, sel!))
        {
            Executer(c, "UPDATE CodesClients SET Essais = Essais + 1 WHERE ClientId = $c", null, ("$c", compte.Value.Id));
            return $"Code incorrect. Il reste {EssaisCode - essais - 1} essai(s).";
        }
        Enregistrer(c, compte.Value.Id, nouveauMotDePasse);
        Executer(c, "DELETE FROM CodesClients WHERE ClientId = $c", null, ("$c", compte.Value.Id));
        return null;
    }

    /// <summary>
    /// Solution de secours au guichet (pas d'e-mail ou pas d'internet) : l'agent vérifie la CNI du client
    /// et lui donne un nouveau mot de passe. Le client sans compte en reçoit un : il peut alors se connecter.
    /// </summary>
    public string? DefinirMotDePasse(int clientId, string nouveauMotDePasse)
    {
        if (nouveauMotDePasse.Length < 6) return "Le mot de passe doit faire au moins 6 caractères.";
        using var c = _db.Ouvrir();
        Enregistrer(c, clientId, nouveauMotDePasse);
        Executer(c, "DELETE FROM CodesClients WHERE ClientId = $c", null, ("$c", clientId));
        return null;
    }

    private static void Enregistrer(MySqlConnector.MySqlConnection c, int clientId, string motDePasse)
    {
        var (hash, sel) = MotDePasse.Creer(motDePasse);
        Executer(c, "UPDATE Clients SET MotDePasseHash = $h, Sel = $s, InscritLe = IFNULL(InscritLe, $d) WHERE Id = $c", null,
            ("$h", hash), ("$s", sel), ("$d", Texte(DateTime.Now)), ("$c", clientId));
    }

    /// <summary>Les voyages encore en vente sur une ligne (ville de départ → ville d'arrivée) un jour donné.</summary>
    /// <summary>Le nombre de départs en vente ce jour-là sur ce trajet (bande des 7 jours de la recherche).</summary>
    public int CompterDeparts(int agenceDepart, int agenceArrivee, DateTime jour, DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        return (int)Scalaire(c, """
            SELECT COUNT(*) FROM Departs d JOIN Lignes l ON l.Id = d.LigneId
            WHERE l.AgenceDepartId = $a AND l.AgenceArriveeId = $b AND d.Statut = 0
              AND d.DateHeure >= $debut AND d.DateHeure < $fin AND d.DateHeure > $m
            """, null, ("$a", agenceDepart), ("$b", agenceArrivee), ("$debut", Texte(jour.Date)), ("$fin", Texte(jour.Date.AddDays(1))), ("$m", Texte(maintenant)));
    }

    public List<Depart> Rechercher(int agenceDepart, int agenceArrivee, DateTime jour, DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        var ids = new List<int>();
        using (var cmd = Commande(c, """
            SELECT d.Id FROM Departs d JOIN Lignes l ON l.Id = d.LigneId
            WHERE l.AgenceDepartId = $a AND l.AgenceArriveeId = $b AND d.Statut = 0
              AND d.DateHeure >= $debut AND d.DateHeure < $fin AND d.DateHeure > $m
            ORDER BY d.DateHeure
            """, null, ("$a", agenceDepart), ("$b", agenceArrivee), ("$debut", Texte(jour.Date)), ("$fin", Texte(jour.Date.AddDays(1))), ("$m", Texte(maintenant))))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) ids.Add(r.GetInt32(0));
        var depots = new DepotDeparts(_db);
        return ids.Select(depots.ParId).Where(d => d != null).Select(d => d!).ToList();
    }

    /// <summary>Tous les billets achetés par ce client (en ligne ou au guichet), les plus récents d'abord.</summary>
    public List<VoyageClient> MesVoyages(int clientId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT b.Id, r.Id, d.Id, b.Numero, ao.Ville || ' → ' || ad.Ville, d.DateHeure, d.Vague, b.Siege, b.NomPassager, b.Classe, b.Prix,
                   b.Statut, r.Canal, (SELECT p.Moyen FROM Paiements p WHERE p.ReservationId = r.Id ORDER BY p.Id LIMIT 1),
                   IFNULL(r.Code, ''), r.Canal <> 'EnLigne' OR r.ConfirmeeLe IS NOT NULL, IFNULL(d.Lettre, '')
            FROM Billets b JOIN Reservations r ON r.Id = b.ReservationId JOIN Departs d ON d.Id = b.DepartId
            JOIN Lignes l ON l.Id = d.LigneId JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            WHERE r.ClientId = $c ORDER BY d.DateHeure DESC, b.Siege
            """, null, ("$c", clientId));
        var liste = new List<VoyageClient>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new VoyageClient(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetString(4), Date(r.GetString(5)), r.GetInt32(6),
                r.GetInt32(7), r.GetString(8), (Classe)r.GetInt32(9), r.GetInt32(10), (StatutBillet)r.GetInt32(11), r.GetString(12),
                r.IsDBNull(13) ? MoyenPaiement.Especes : (MoyenPaiement)r.GetInt32(13), r.GetString(14), r.GetInt64(15) == 1, r.GetString(16)));
        return liste;
    }
}
