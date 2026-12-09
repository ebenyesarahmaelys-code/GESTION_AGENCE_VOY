using MySqlConnector;
using TransGest.Core.Models;
using TransGest.Core.Services;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Un message à envoyer aussi par e-mail (l'application l'envoie avec Gmail, voir Courriel).</summary>
public record MessageEmail(string Email, string Sujet, string Texte);

/// <summary>Une inscription du voyageur en liste d'attente (pour son espace).</summary>
public record InscriptionAttente(int Id, string Trajet, DateTime Jour, string Depart, StatutAttente Statut, int? Siege, DateTime? Expire, bool AutoProchain);

/// <summary>
/// >>> FONCTIONNALITE : LISTE D'ATTENTE
/// Un départ est complet (ou il n'y a aucun départ ce jour-là) : le voyageur s'inscrit, gratuitement.
/// - Une place se libère (annulation) : la 1re personne de la liste est prévenue et la place lui est GARDÉE 15 min
///   (même verrou que pendant un achat en ligne). Sans paiement, la place passe à la suivante.
/// - L'agence ajoute un car ce jour-là : les inscrits sont servis EN PREMIER (une place leur est gardée tout de suite).
/// - Rien ne bouge : 2 h avant le départ, la liste se ferme. Chacun est prévenu, avec le prochain départ qui a des places
///   (ou une place gardée dessus s'il avait coché « réservez-moi le prochain départ »).
/// Tout est fait par Traiter(), appelé régulièrement par l'application.
/// </summary>
public class DepotAttente
{
    public const int MinutesGardees = 15;
    public const int HeuresFermeture = 2;

    private readonly BaseDeDonnees _db;
    public DepotAttente(BaseDeDonnees db) => _db = db;

    /// <summary>Inscrit le client sur un départ complet (departId) ou sur une ligne et un jour sans départ (departId = null).</summary>
    public string? Inscrire(int clientId, int? departId, int ligneId, DateTime jour, bool autoProchain, DateTime maintenant)
    {
        using var c = _db.Ouvrir();
        if (Scalaire(c, "SELECT COUNT(*) FROM ListeAttente WHERE ClientId = $c AND LigneId = $l AND Jour = $j AND IFNULL(DepartId, 0) = $d AND Statut IN (0, 1)", null,
                ("$c", clientId), ("$l", ligneId), ("$j", Jour(jour)), ("$d", departId ?? 0)) > 0)
            return "Vous êtes déjà inscrit(e) sur cette liste d'attente.";
        Executer(c, "INSERT INTO ListeAttente (ClientId, DepartId, LigneId, Jour, AutoProchain, InscritLe, Statut) VALUES ($c, $d, $l, $j, $a, $m, 0)", null,
            ("$c", clientId), ("$d", departId), ("$l", ligneId), ("$j", Jour(jour)), ("$a", autoProchain ? 1 : 0), ("$m", Texte(maintenant)));
        long rang = Scalaire(c, "SELECT COUNT(*) FROM ListeAttente WHERE LigneId = $l AND Jour = $j AND IFNULL(DepartId, 0) = $d AND Statut = 0", null,
            ("$l", ligneId), ("$j", Jour(jour)), ("$d", departId ?? 0));
        DepotCommunication.Notifier(c, null, $"Client:{clientId}", "Liste d'attente",
            $"Vous êtes inscrit(e), en position {rang}. Vous serez prévenu(e) dès qu'une place se libère.", "attente");
        return null;
    }

    /// <summary>Le nombre de personnes en attente sur un départ (affiché au chef d'agence).</summary>
    public int NombreEnAttente(int departId)
    {
        using var c = _db.Ouvrir();
        return (int)Scalaire(c, """
            SELECT COUNT(*) FROM ListeAttente a JOIN Departs d ON d.Id = $d
            WHERE a.Statut = 0 AND a.LigneId = d.LigneId AND a.Jour = substr(d.DateHeure, 1, 10) AND (a.DepartId IS NULL OR a.DepartId = d.Id)
            """, null, ("$d", departId));
    }

    public List<InscriptionAttente> DuClient(int clientId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT a.Id, ao.Ville || ' → ' || ad.Ville, a.Jour, IFNULL(substr(dp.DateHeure, 12, 5), IFNULL(substr(d.DateHeure, 12, 5), '')),
                   a.Statut, a.ProposeSiege, a.Expire, a.AutoProchain
            FROM ListeAttente a JOIN Lignes l ON l.Id = a.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            LEFT JOIN Departs d ON d.Id = a.DepartId LEFT JOIN Departs dp ON dp.Id = a.ProposeDepartId
            WHERE a.ClientId = $c AND a.Statut IN (0, 1) ORDER BY a.Jour
            """, null, ("$c", clientId));
        var liste = new List<InscriptionAttente>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new InscriptionAttente(r.GetInt32(0), r.GetString(1), JourOuNull(r.GetString(2)) ?? DateTime.Today, r.GetString(3),
                (StatutAttente)r.GetInt32(4), r.IsDBNull(5) ? null : r.GetInt32(5), r.IsDBNull(6) ? null : Date(r.GetString(6)), r.GetInt32(7) == 1));
        return liste;
    }

    public void Retirer(int inscriptionId, int clientId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE ListeAttente SET Statut = $s WHERE Id = $id AND ClientId = $c", null, ("$s", (int)StatutAttente.Close), ("$id", inscriptionId), ("$c", clientId));
    }

    /// <summary>Appelé après un achat en ligne : l'inscription du client sur ce départ est servie.</summary>
    internal static void MarquerServie(MySqlConnection c, MySqlTransaction tx, int clientId, int departId) =>
        Executer(c, """
            UPDATE ListeAttente SET Statut = $s
            WHERE ClientId = $c AND Statut IN (0, 1) AND (ProposeDepartId = $d OR DepartId = $d
               OR (DepartId IS NULL AND LigneId = (SELECT LigneId FROM Departs WHERE Id = $d) AND Jour = (SELECT substr(DateHeure, 1, 10) FROM Departs WHERE Id = $d)))
            """, tx, ("$s", (int)StatutAttente.Servie), ("$c", clientId), ("$d", departId));

    /// <summary>
    /// Le travail régulier de la liste d'attente (toutes les 30 secondes). Renvoie les e-mails à envoyer.
    /// Chaque changement d'état se fait avec « UPDATE … WHERE Statut = ancien » : si deux PC le font en même temps,
    /// un seul réussit (pas de double message).
    /// </summary>
    public List<MessageEmail> Traiter(DateTime maintenant)
    {
        var emails = new List<MessageEmail>();
        using var c = _db.Ouvrir();

        // 1. Les places proposées et pas payées à temps : la personne perd son tour (la place sera proposée à la suivante)
        var expirees = new List<(int Id, int Client)>();
        using (var cmd = Commande(c, "SELECT Id, ClientId FROM ListeAttente WHERE Statut = $s AND Expire < $m", null,
                   ("$s", (int)StatutAttente.PlaceProposee), ("$m", Texte(maintenant))))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) expirees.Add((r.GetInt32(0), r.GetInt32(1)));
        foreach (var (id, client) in expirees)
            if (Executer(c, "UPDATE ListeAttente SET Statut = $close WHERE Id = $id AND Statut = $s", null,
                    ("$close", (int)StatutAttente.Close), ("$id", id), ("$s", (int)StatutAttente.PlaceProposee)) == 1)
                Prevenir(c, client, "Place non payée", "Le délai de 15 minutes est passé : la place a été proposée à la personne suivante.", emails);

        // 2. Les inscrits en attente, du plus ancien au plus récent
        var inscrits = new List<(int Id, int Client, int? Depart, int Ligne, string Jour, bool Auto)>();
        using (var cmd = Commande(c, "SELECT Id, ClientId, DepartId, LigneId, Jour, AutoProchain FROM ListeAttente WHERE Statut = 0 ORDER BY InscritLe, Id", null))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) inscrits.Add((r.GetInt32(0), r.GetInt32(1), r.IsDBNull(2) ? null : r.GetInt32(2), r.GetInt32(3), r.GetString(4), r.GetInt32(5) == 1));

        foreach (var a in inscrits)
        {
            // Les départs qui conviennent : le départ demandé, ou n'importe quel départ de la ligne ce jour-là
            // (un car ajouté par l'agence), encore en vente et à plus de 2 h.
            var candidats = new List<(int Id, string DateHeure)>();
            using (var cmd = Commande(c, """
                       SELECT d.Id, d.DateHeure FROM Departs d
                       WHERE d.LigneId = $l AND substr(d.DateHeure, 1, 10) = $j AND d.Statut = 0 AND d.DateHeure > $limite
                       ORDER BY d.Id = IFNULL($d, 0) DESC, d.DateHeure
                       """, null, ("$l", a.Ligne), ("$j", a.Jour), ("$limite", Texte(maintenant.AddHours(HeuresFermeture))), ("$d", a.Depart)))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) candidats.Add((r.GetInt32(0), r.GetString(1)));

            bool servi = false;
            foreach (var (departId, dateHeure) in candidats)
                if (GarderPlace(c, a.Id, a.Client, departId, maintenant, emails, "Une place s'est libérée")) { servi = true; break; }
            if (servi) continue;

            // 3. Fermeture : le départ demandé (ou la journée) est à moins de 2 h
            string? heureDepart = a.Depart == null ? null : Commande(c, "SELECT DateHeure FROM Departs WHERE Id = $d", null, ("$d", a.Depart)).ExecuteScalar() as string;
            DateTime limite = heureDepart != null ? Date(heureDepart) : (JourOuNull(a.Jour) ?? maintenant).AddDays(1);
            if (limite > maintenant.AddHours(HeuresFermeture)) continue;
            if (Executer(c, "UPDATE ListeAttente SET Statut = $close WHERE Id = $id AND Statut = 0", null, ("$close", (int)StatutAttente.Close), ("$id", a.Id)) != 1) continue;

            // Le prochain départ de la ligne qui a des places
            long prochain = Scalaire(c, """
                SELECT d.Id FROM Departs d WHERE d.LigneId = $l AND d.Statut = 0 AND d.DateHeure > $limite
                  AND EXISTS (SELECT 1 FROM PlacesDepart p WHERE p.DepartId = d.Id AND p.Statut = 0)
                ORDER BY d.DateHeure LIMIT 1
                """, null, ("$l", a.Ligne), ("$limite", Texte(maintenant.AddHours(1))));
            if (prochain > 0 && a.Auto)
            {
                Executer(c, "UPDATE ListeAttente SET Statut = 0 WHERE Id = $id", null, ("$id", a.Id));
                if (GarderPlace(c, a.Id, a.Client, (int)prochain, maintenant, emails, "Aucune place ne s'est libérée : place gardée sur le prochain départ")) continue;
                Executer(c, "UPDATE ListeAttente SET Statut = $close WHERE Id = $id", null, ("$close", (int)StatutAttente.Close), ("$id", a.Id));
            }
            string proposition = prochain > 0 ? $" Prochain départ avec des places : {Resume(c, (int)prochain)}." : "";
            Prevenir(c, a.Client, "Liste d'attente fermée", "Aucune place ne s'est libérée pour votre voyage." + proposition + " Réservez depuis votre espace voyageur.", emails);
        }
        return emails;
    }

    /// <summary>Garde une place libre 15 min pour ce client (même verrou qu'un achat en ligne) et le prévient.</summary>
    private static bool GarderPlace(MySqlConnection c, int inscriptionId, int clientId, int departId, DateTime maintenant, List<MessageEmail> emails, string titre)
    {
        long siege = Scalaire(c, "SELECT Numero FROM PlacesDepart WHERE DepartId = $d AND Statut = 0 ORDER BY Numero LIMIT 1", null, ("$d", departId));
        if (siege == 0) return false;
        DateTime fin = maintenant.AddMinutes(MinutesGardees);
        if (Executer(c, "UPDATE PlacesDepart SET Statut = 1, VerrouilleeJusqua = $f, VerrouilleePar = $u WHERE DepartId = $d AND Numero = $n AND Statut = 0", null,
                ("$f", Texte(fin)), ("$u", -clientId), ("$d", departId), ("$n", siege)) != 1) return false;
        if (Executer(c, "UPDATE ListeAttente SET Statut = $s, ProposeDepartId = $d, ProposeSiege = $n, Expire = $f WHERE Id = $id AND Statut = 0", null,
                ("$s", (int)StatutAttente.PlaceProposee), ("$d", departId), ("$n", siege), ("$f", Texte(fin)), ("$id", inscriptionId)) != 1)
        {
            Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Numero = $n AND VerrouilleePar = $u", null,
                ("$d", departId), ("$n", siege), ("$u", -clientId));
            return false;
        }
        Prevenir(c, clientId, titre,
            $"Le siège {siege:00} vous est gardé jusqu'à {fin:HH:mm} sur {Resume(c, departId)}. Connectez-vous à votre espace voyageur et payez avant cette heure.", emails);
        return true;
    }

    /// <summary>« Yaoundé → Douala, samedi 12/12 à 06:00 ».</summary>
    private static string Resume(MySqlConnection c, int departId)
    {
        using var cmd = Commande(c, """
            SELECT ao.Ville || ' → ' || ad.Ville, d.DateHeure FROM Departs d JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId WHERE d.Id = $d
            """, null, ("$d", departId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? $"{r.GetString(0)}, {Date(r.GetString(1)):dddd dd/MM à HH:mm}" : "";
    }

    /// <summary>Notification dans l'espace du client + e-mail s'il a donné son adresse.</summary>
    private static void Prevenir(MySqlConnection c, int clientId, string titre, string texte, List<MessageEmail> emails)
    {
        DepotCommunication.Notifier(c, null, $"Client:{clientId}", titre, texte, "attente");
        string email = Commande(c, "SELECT IFNULL(Email, '') FROM Clients WHERE Id = $c", null, ("$c", clientId)).ExecuteScalar() as string ?? "";
        if (email.Contains('@')) emails.Add(new MessageEmail(email, "TransGest · " + titre, texte));
    }
}
