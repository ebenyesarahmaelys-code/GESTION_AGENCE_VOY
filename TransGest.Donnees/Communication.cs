using System.Text.RegularExpressions;
using MySqlConnector;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Un code promo créé par l'administrateur.</summary>
public record Promotion(int Id, string Code, string Libelle, int Pourcent, int? LigneId, string Ligne, Classe? Classe,
    DateTime Debut, DateTime Fin, bool Active)
{
    public bool EnCours(DateTime maintenant) => Active && maintenant >= Debut && maintenant < Fin;

    /// <summary>« -15 % · Yaoundé → Douala · VIP · jusqu'au 31/12 » (plus de code à taper : la promo s'applique toute seule).</summary>
    public string Resume => $"-{Pourcent} % · {(Ligne == "" ? "toutes les lignes" : Ligne)}" +
                            (Classe == null ? "" : Classe == Core.Models.Classe.Vip ? " · VIP" : " · Standard") + $" · jusqu'au {Fin.AddSeconds(-1):dd/MM}";
}

/// <summary>Une notification (cloche) : une promo, un rapport reçu, une réservation confirmée…</summary>
public record Notification(int Id, string Titre, string Message, string Type, DateTime Date, bool Lue);

/// <summary>Un rapport du jour envoyé par un chef d'agence à l'administration.</summary>
public record RapportEnvoye(int Id, int AgenceId, string Agence, DateTime Jour, string EnvoyePar, DateTime EnvoyeLe,
    int Billets, int Montant, int Voyages, int Remplissage, string Commentaire, bool Lu);

/// <summary>
/// La COMMUNICATION entre les espaces : codes promo (admin → caisse, chef, clients), notifications (la cloche),
/// rapports du jour (chef → admin).
/// Cible d'une notification : « Clients », « Client:5 », « Employes », « Role:1 » (chefs), « Role:3 » (admins),
/// « Agence:2 » (tous les employés de l'agence 2), « Utilisateur:7 ».
/// </summary>
public class DepotCommunication
{
    private readonly BaseDeDonnees _db;
    public DepotCommunication(BaseDeDonnees db) => _db = db;

    // ==================================================================
    // Notifications
    // ==================================================================

    internal static void Notifier(MySqlConnection c, MySqlTransaction? tx, string cible, string titre, string message, string type) =>
        Executer(c, "INSERT INTO Notifications (Cible, Titre, Message, Type, Date) VALUES ($c, $t, $m, $ty, $d)", tx,
            ("$c", cible), ("$t", titre), ("$m", message), ("$ty", type), ("$d", Texte(DateTime.Now)));

    public void Notifier(string cible, string titre, string message, string type = "info")
    {
        using var c = _db.Ouvrir();
        Notifier(c, null, cible, titre, message, type);
    }

    /// <summary>Les dernières notifications d'un employé (selon son rôle et son agence) : 50 pour la cloche, plus pour l'historique.</summary>
    public List<Notification> PourEmploye(Utilisateur u, Role role, int limite = 50) =>
        Lire($"U{u.Id}", limite, "Employes", $"Role:{(int)role}", $"Agence:{u.AgenceId}", $"Utilisateur:{u.Id}");

    public List<Notification> PourClient(int clientId, int limite = 50) => Lire($"C{clientId}", limite, "Clients", $"Client:{clientId}");

    private List<Notification> Lire(string lecteur, int limite, params string[] cibles)
    {
        using var c = _db.Ouvrir();
        var parametres = cibles.Select((x, i) => ($"$c{i}", (object?)x)).Append(("$l", lecteur)).ToArray();
        using var cmd = Commande(c, $"""
            SELECT n.Id, n.Titre, n.Message, n.Type, n.Date,
                   EXISTS (SELECT 1 FROM NotificationsLues l WHERE l.NotificationId = n.Id AND l.Lecteur = $l)
            FROM Notifications n WHERE n.Cible IN ({string.Join(", ", cibles.Select((_, i) => $"$c{i}"))})
            ORDER BY n.Id DESC LIMIT {Math.Clamp(limite, 1, 5000)}
            """, null, parametres);
        var liste = new List<Notification>();
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(new Notification(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), Date(r.GetString(4)), r.GetInt64(5) == 1));
        return liste;
    }

    public void MarquerLues(string lecteur, IEnumerable<int> ids)
    {
        using var c = _db.Ouvrir();
        foreach (int id in ids)
            Executer(c, "INSERT IGNORE INTO NotificationsLues (NotificationId, Lecteur) VALUES ($n, $l)", null, ("$n", id), ("$l", lecteur));
    }

    // ==================================================================
    // Codes promo
    // ==================================================================

    /// <summary>
    /// Crée une promotion. Plus de code promo à donner aux clients : elle s'applique TOUTE SEULE au paiement
    /// (en ligne et au guichet) sur la bonne ligne et la bonne classe. Le code n'est plus qu'une référence interne.
    /// </summary>
    public string? CreerPromotion(string libelle, int pourcent, int? ligneId, Classe? classe, DateTime debut, DateTime fin, int adminId) =>
        CreerPromotion("", libelle, pourcent, ligneId, classe, debut, fin, adminId);

    public string? CreerPromotion(string code, string libelle, int pourcent, int? ligneId, Classe? classe, DateTime debut, DateTime fin, int adminId)
    {
        code = code.Trim().ToUpperInvariant(); libelle = libelle.Trim();
        if (code == "")
        {
            using var c0 = _db.Ouvrir();
            code = "PROMO" + (Scalaire(c0, "SELECT IFNULL(MAX(Id), 0) + 1 FROM Promotions") );
            while (Scalaire(c0, "SELECT COUNT(*) FROM Promotions WHERE Code = $c", null, ("$c", code)) > 0) code += "X";
        }
        if (!Regex.IsMatch(code, "^[A-Z0-9]{4,14}$")) return "La référence fait 4 à 14 lettres ou chiffres, sans espace.";
        if (libelle == "") return "Donnez un nom à la promotion (ex. Fêtes de fin d'année).";
        if (pourcent < 1 || pourcent > 90) return "La réduction va de 1 à 90 %.";
        if (fin <= debut) return "La date de fin doit être après la date de début.";

        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM Promotions WHERE Code = $c", null, ("$c", code)) > 0) return $"Le code {code} existe déjà.";
        using var tx = c.BeginTransaction();
        Executer(c, "INSERT INTO Promotions (Code, Libelle, Pourcent, LigneId, Classe, Debut, Fin, Active, CreeePar, CreeeLe) VALUES ($c, $l, $p, $li, $cl, $d, $f, 1, $u, $n)", tx,
            ("$c", code), ("$l", libelle), ("$p", pourcent), ("$li", ligneId), ("$cl", classe == null ? null : (int)classe),
            ("$d", Texte(debut)), ("$f", Texte(fin)), ("$u", adminId), ("$n", Texte(DateTime.Now)));
        int id = DernierId(c, tx);
        var promo = LirePromotions(c, tx, "WHERE p.Id = $id", ("$id", id)).First();
        // Tout le monde est prévenu : les clients (pour réserver), les caissiers et les chefs (pour l'appliquer / l'annoncer)
        string message = $"{libelle} : {promo.Resume}.";
        Notifier(c, tx, "Clients", "Nouvelle promotion", message + " La réduction s'applique automatiquement au paiement.", "promo");
        Notifier(c, tx, $"Role:{(int)Role.Caissier}", "Nouvelle promotion", message + " La réduction s'applique automatiquement à la caisse.", "promo");
        Notifier(c, tx, $"Role:{(int)Role.ChefAgence}", "Nouvelle promotion", message, "promo");
        DepotAudit.Ajouter(c, tx, adminId, $"Promotion créée : {code}", promo.Resume, DateTime.Now);
        tx.Commit();
        return null;
    }

    public void DesactiverPromotion(int id, int adminId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Promotions SET Active = 0 WHERE Id = $id", null, ("$id", id));
        DepotAudit.Ajouter(c, null, adminId, $"Promotion #{id} arrêtée", "", DateTime.Now);
    }

    public List<Promotion> Promotions()
    {
        using var c = _db.Ouvrir();
        return LirePromotions(c, null, "");
    }

    public List<Promotion> PromotionsEnCours(DateTime maintenant) => Promotions().Where(p => p.EnCours(maintenant)).ToList();

    private static List<Promotion> LirePromotions(MySqlConnection c, MySqlTransaction? tx, string where, params (string, object?)[] p)
    {
        using var cmd = Commande(c, $"""
            SELECT p.Id, p.Code, p.Libelle, p.Pourcent, p.LigneId, IFNULL(ao.Ville || ' → ' || ad.Ville, ''), p.Classe, p.Debut, p.Fin, p.Active
            FROM Promotions p LEFT JOIN Lignes l ON l.Id = p.LigneId
            LEFT JOIN Agences ao ON ao.Id = l.AgenceDepartId LEFT JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            {where} ORDER BY p.Id DESC
            """, tx, p);
        var liste = new List<Promotion>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Promotion(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.IsDBNull(4) ? null : r.GetInt32(4), r.GetString(5),
                r.IsDBNull(6) ? null : (Classe)r.GetInt32(6), Date(r.GetString(7)), Date(r.GetString(8)), r.GetInt32(9) == 1));
        return liste;
    }

    /// <summary>
    /// >>> FONCTIONNALITE : PROMOTION AUTOMATIQUE — la meilleure promotion en cours pour ce voyage
    /// (bonne ligne, bonne classe, bonnes dates). Elle s'applique toute seule, sans code à taper.
    /// </summary>
    public Promotion? PromoAuto(Depart depart, DateTime maintenant) =>
        PromotionsEnCours(maintenant)
            .Where(p => (p.LigneId == null || p.LigneId == depart.LigneId) && (p.Classe == null || p.Classe == depart.Classe))
            .OrderByDescending(p => p.Pourcent).FirstOrDefault();

    /// <summary>
    /// Vérifie un code promo pour un voyage. Renvoie la promotion, ou un message qui explique pourquoi elle ne s'applique pas.
    /// </summary>
    public (Promotion? Promo, string? Erreur) Verifier(string code, Depart depart, DateTime maintenant)
    {
        code = code.Trim().ToUpperInvariant();
        if (code == "") return (null, null);
        using var c = _db.Ouvrir();
        var promo = LirePromotions(c, null, "WHERE p.Code = $c", ("$c", code)).FirstOrDefault();
        if (promo == null) return (null, $"Le code {code} n'existe pas.");
        if (!promo.EnCours(maintenant)) return (null, $"Le code {code} n'est pas valable aujourd'hui.");
        if (promo.LigneId != null && promo.LigneId != depart.LigneId) return (null, $"Le code {code} est réservé à la ligne {promo.Ligne}.");
        if (promo.Classe != null && promo.Classe != depart.Classe) return (null, $"Le code {code} est réservé aux voyages {(promo.Classe == Classe.Vip ? "VIP" : "Standard")}.");
        return (promo, null);
    }

    // ==================================================================
    // Rapports du jour envoyés par les chefs à l'administration
    // ==================================================================

    public string? EnvoyerRapport(RapportJour rapport, int agenceId, string commentaire, int chefId, string nomChef)
    {
        int remplissage = rapport.Voyages.Count == 0 ? 0 : (int)rapport.Voyages.Average(v => v.Capacite == 0 ? 0 : v.Occupees * 100.0 / v.Capacite);
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        // Un seul rapport par agence et par jour : un nouvel envoi remplace le précédent
        // Jour est une colonne de 10 caractères : on y range « 2026-12-09 » (et non la date avec l'heure, qui était coupée)
        string jour = rapport.Jour.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Executer(c, "DELETE FROM RapportsEnvoyes WHERE AgenceId = $a AND Jour = $j", tx, ("$a", agenceId), ("$j", jour));
        Executer(c, "INSERT INTO RapportsEnvoyes (AgenceId, Jour, EnvoyePar, EnvoyeLe, Billets, Montant, Voyages, Remplissage, Commentaire, Lu) VALUES ($a, $j, $u, $d, $b, $m, $v, $r, $c, 0)", tx,
            ("$a", agenceId), ("$j", jour), ("$u", chefId), ("$d", Texte(DateTime.Now)), ("$b", rapport.TotalBillets),
            ("$m", rapport.TotalMontant), ("$v", rapport.Voyages.Count), ("$r", remplissage), ("$c", commentaire.Trim()));
        Notifier(c, tx, $"Role:{(int)Role.Administrateur}", $"Rapport reçu : {rapport.Agence}",
            $"{nomChef} a envoyé le rapport du {rapport.Jour:dd/MM} : {rapport.TotalBillets} billet(s), {Tarifs.Fcfa(rapport.TotalMontant)}, remplissage {remplissage} %." +
            (commentaire.Trim() == "" ? "" : $" « {commentaire.Trim()} »"), "rapport");
        DepotAudit.Ajouter(c, tx, chefId, $"Rapport du {rapport.Jour:dd/MM} envoyé à l'administration", rapport.Agence, DateTime.Now);
        tx.Commit();
        return null;
    }

    public List<RapportEnvoye> RapportsRecus()
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT r.Id, r.AgenceId, a.Nom, r.Jour, IFNULL(u.Nom, ''), r.EnvoyeLe, r.Billets, r.Montant, r.Voyages, r.Remplissage, IFNULL(r.Commentaire, ''), r.Lu
            FROM RapportsEnvoyes r JOIN Agences a ON a.Id = r.AgenceId LEFT JOIN Utilisateurs u ON u.Id = r.EnvoyePar
            ORDER BY r.EnvoyeLe DESC LIMIT 200
            """, null);
        var liste = new List<RapportEnvoye>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new RapportEnvoye(r.GetInt32(0), r.GetInt32(1), r.GetString(2), JourDe(r.GetString(3)), r.GetString(4), Date(r.GetString(5)),
                r.GetInt32(6), r.GetInt32(7), r.GetInt32(8), r.GetInt32(9), r.GetString(10), r.GetInt32(11) == 1));
        return liste;
    }

    /// <summary>Lit « 2026-12-09 » (ou une ancienne valeur coupée) sans planter.</summary>
    private static DateTime JourDe(string s) =>
        DateTime.ParseExact(s.Length >= 10 ? s[..10] : s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    public void MarquerRapportLu(int id)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE RapportsEnvoyes SET Lu = 1 WHERE Id = $id", null, ("$id", id));
    }
}
