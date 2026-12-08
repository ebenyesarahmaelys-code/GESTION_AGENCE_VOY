using TransGest.Core.Modeles.Paiements;
using TransGest.Core.Modeles.Vehicules;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

/// <summary>Une réservation d'un départ, telle que le guichet la liste (pour annuler ou reporter).</summary>
public record ReservationGuichet(int Id, int Siege, string Client, string Telephone, decimal Montant, StatutReservation Statut)
{
    public string Libelle => $"Siège {Siege:00} · {Client}";
    public string Details => $"{Telephone} · {Montant:N0} FCFA · {Statut}";
    public bool Active => Statut is StatutReservation.EnAttente or StatutReservation.Payee;
}

/// <summary>Un départ tel que le guichet l'affiche : trajet, car (Standard ou VIP), prix et places occupées.</summary>
public record DepartGuichet(int Id, DateTime DateHeure, string Trajet, int LigneId, Vehicule Vehicule, decimal PrixStandard, decimal PrixVip, int Occupes)
{
    /// <summary>POLYMORPHISME : le prix dépend de la classe du car (BusStandard ou BusVip).</summary>
    public decimal Prix => Vehicule.Classe == Classe.Vip ? PrixVip : PrixStandard;
    public int Restantes => Vehicule.Capacite - Occupes;
    public string Libelle => $"{DateHeure:HH:mm} · {Trajet}";
    public string Details => $"{Vehicule.Classe} · {Restantes} place(s) libre(s) · {Prix:N0} FCFA";
}

// =====================================================================
// RÉSERVATION AU GUICHET : Sarah (branches feature/reservation-sieges et feature/annulation-report)
// Chaque action importante est notée avec _db.Journaliser(c, "...") (l'admin la voit en direct).
// =====================================================================
public class DepotReservations
{
    private readonly BaseDeDonnees _db;
    public DepotReservations(BaseDeDonnees db) => _db = db;

    // Une place est prise si sa réservation est « en attente » (paiement en cours) ou « payée »
    private const string Occupee = "r.Statut IN (0, 1)";

    // >>> FONCTIONNALITE : DÉPARTS EN VENTE d'une journée (liste du guichet)
    public List<DepartGuichet> DepartsEnVente(DateTime jour)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, $"""
            SELECT d.Id, d.DateHeure, ao.Ville, ad.Ville, d.LigneId,
                   v.Id, v.Immatriculation, v.Modele, v.Classe, v.Capacite, v.AgenceId,
                   l.PrixStandard, l.PrixVip,
                   (SELECT COUNT(*) FROM Reservations r WHERE r.DepartId = d.Id AND {Occupee})
            FROM Departs d
            JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            JOIN Vehicules v ON v.Id = d.VehiculeId
            WHERE DATE(d.DateHeure) = @j AND d.Statut = 0
            ORDER BY d.DateHeure
            """, ("@j", jour.Date));
        using var r = cmd.ExecuteReader();
        var liste = new List<DepartGuichet>();
        while (r.Read())
        {
            // HÉRITAGE : Vehicule.Creer fabrique un BusStandard ou un BusVip selon la classe lue en base
            var v = Vehicule.Creer((Classe)Convert.ToInt32(r.GetValue(8)));
            v.Id = Convert.ToInt32(r.GetValue(5)); v.Immatriculation = r.GetString(6); v.Modele = r.GetString(7);
            v.Capacite = Convert.ToInt32(r.GetValue(9)); v.AgenceId = Convert.ToInt32(r.GetValue(10));
            liste.Add(new DepartGuichet(Convert.ToInt32(r.GetValue(0)), r.GetDateTime(1), $"{r.GetString(2)} → {r.GetString(3)}",
                Convert.ToInt32(r.GetValue(4)), v, Convert.ToDecimal(r.GetValue(11)), Convert.ToDecimal(r.GetValue(12)), Convert.ToInt32(r.GetValue(13))));
        }
        return liste;
    }

    // >>> FONCTIONNALITE : SIÈGES OCCUPÉS d'un départ (pour dessiner le plan du bus)
    public HashSet<int> SiegesOccupes(int departId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, $"SELECT r.NumeroSiege FROM Reservations r WHERE r.DepartId = @d AND {Occupee}", ("@d", departId));
        using var r = cmd.ExecuteReader();
        var sieges = new HashSet<int>();
        while (r.Read()) sieges.Add(Convert.ToInt32(r.GetValue(0)));
        return sieges;
    }

    // >>> FONCTIONNALITE : RÉSERVER un siège (refuser s'il est déjà pris, dans une transaction)
    // Le départ est VERROUILLÉ (SELECT … FOR UPDATE) pendant la vérification : si deux caisses cliquent
    // le même siège au même moment, la seconde attend, voit le siège pris et reçoit un refus.
    // Renvoie l'erreur (ou null) et le numéro de la réservation créée (en attente de paiement).
    public (string? Erreur, int ReservationId) Reserver(int departId, int siege, string nom, string telephone, string cni, int? vendeurId)
    {
        nom = nom.Trim(); telephone = telephone.Replace(" ", "").Trim(); cni = cni.Trim().ToUpperInvariant();
        if (nom == "") return ("Le nom du passager est obligatoire.", 0);
        if (telephone.Length < 9 || !telephone.All(char.IsDigit)) return ("Le téléphone doit contenir au moins 9 chiffres.", 0);

        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        using (var verrou = Commande(c, """
            SELECT d.Statut, d.DateHeure, v.Capacite, v.Classe, l.PrixStandard, l.PrixVip
            FROM Departs d JOIN Vehicules v ON v.Id = d.VehiculeId JOIN Lignes l ON l.Id = d.LigneId
            WHERE d.Id = @d FOR UPDATE
            """, ("@d", departId)))
        {
            verrou.Transaction = tx;
            using var lu = verrou.ExecuteReader();
            if (!lu.Read()) return ("Départ introuvable.", 0);
            int statut = Convert.ToInt32(lu.GetValue(0));
            DateTime quand = lu.GetDateTime(1);
            int capacite = Convert.ToInt32(lu.GetValue(2));
            var classe = (Classe)Convert.ToInt32(lu.GetValue(3));
            decimal prix = Convert.ToDecimal(lu.GetValue(classe == Classe.Vip ? 5 : 4));
            lu.Close();
            if (statut != (int)StatutDepart.Ouvert || quand <= DateTime.Now) return ("Ce départ n'est plus en vente.", 0);
            if (siege < 1 || siege > capacite) return ($"Le siège {siege} n'existe pas dans ce car.", 0);

            if (Requete(c, tx, $"SELECT COUNT(*) FROM Reservations r WHERE r.DepartId = @d AND r.NumeroSiege = @s AND {Occupee}", ("@d", departId), ("@s", siege)) > 0)
                return ($"Le siège {siege} vient d'être pris par une autre caisse. Choisissez-en un autre.", 0);

            // Le client : retrouvé par sa CNI (ou son téléphone), sinon créé
            long clientId = cni != ""
                ? Requete(c, tx, "SELECT IFNULL(MAX(Id), 0) FROM Clients WHERE NumeroCni = @c", ("@c", cni))
                : Requete(c, tx, "SELECT IFNULL(MAX(Id), 0) FROM Clients WHERE Telephone = @t", ("@t", telephone));
            if (clientId == 0)
            {
                Ecrire(c, tx, "INSERT INTO Clients (Nom, Telephone, NumeroCni) VALUES (@n, @t, @c)", ("@n", nom), ("@t", telephone), ("@c", cni));
                clientId = Requete(c, tx, "SELECT LAST_INSERT_ID()");
            }

            Ecrire(c, tx, """
                INSERT INTO Reservations (DepartId, ClientId, NumeroSiege, Montant, VendeurId, CreeeLe, Statut)
                VALUES (@d, @c, @s, @m, @v, NOW(), @st)
                """, ("@d", departId), ("@c", clientId), ("@s", siege), ("@m", prix), ("@v", vendeurId), ("@st", (int)StatutReservation.EnAttente));
            int id = (int)Requete(c, tx, "SELECT LAST_INSERT_ID()");
            JournaliserDans(c, tx, $"Siège {siege} réservé (départ n°{departId}) pour {nom}");
            tx.Commit();
            return (null, id);
        }
    }

    // ------------------------------------------------------------------
    // Petits outils pour travailler DANS une transaction
    // ------------------------------------------------------------------
    private static long Requete(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction tx, string sql, params (string, object?)[] p)
    {
        using var cmd = Commande(c, sql, p);
        cmd.Transaction = tx;
        return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
    }

    private static int Ecrire(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction tx, string sql, params (string, object?)[] p)
    {
        using var cmd = Commande(c, sql, p);
        cmd.Transaction = tx;
        return cmd.ExecuteNonQuery();
    }

    private void JournaliserDans(MySqlConnector.MySqlConnection c, MySqlConnector.MySqlTransaction tx, string action) =>
        Ecrire(c, tx, "INSERT INTO Activites (DateHeure, EmployeId, Poste, Action) VALUES (NOW(), @e, @p, @a)",
            ("@e", _db.UtilisateurId), ("@p", Environment.MachineName), ("@a", action));

    // >>> FONCTIONNALITE : PAYER une réservation
    // POLYMORPHISME : on reçoit un Paiement (Espèces, Orange Money ou MoMo) et on appelle p.Valider() et p.Frais()
    // sans savoir de quel type il est : chaque sous-classe a ses propres règles.
    public string? Payer(Paiement p, string reference = "")
    {
        string? refus = p.Valider();
        if (refus != null) return refus;

        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        long enAttente = Requete(c, tx, "SELECT COUNT(*) FROM Reservations WHERE Id = @r AND Statut = @s FOR UPDATE",
            ("@r", p.ReservationId), ("@s", (int)StatutReservation.EnAttente));
        if (enAttente == 0) return "Cette réservation n'attend pas de paiement (déjà payée ou annulée).";

        Ecrire(c, tx, """
            INSERT INTO Paiements (ReservationId, Moyen, Montant, Frais, DatePaiement, Reference)
            VALUES (@r, @m, @mt, @f, NOW(), @ref)
            """, ("@r", p.ReservationId), ("@m", p.Moyen), ("@mt", p.Montant), ("@f", p.Frais()), ("@ref", reference));
        Ecrire(c, tx, "UPDATE Reservations SET Statut = @s WHERE Id = @r", ("@s", (int)StatutReservation.Payee), ("@r", p.ReservationId));
        JournaliserDans(c, tx, $"Réservation n°{p.ReservationId} payée : {p.Libelle}");
        tx.Commit();
        return null;
    }

    /// <summary>Si le client ne paie pas (il part, il change d'avis), on libère tout de suite le siège.</summary>
    public void AbandonnerPaiement(int reservationId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Reservations SET Statut = @a WHERE Id = @r AND Statut = @e",
            ("@a", (int)StatutReservation.Annulee), ("@r", reservationId), ("@e", (int)StatutReservation.EnAttente));
    }

    // >>> FONCTIONNALITE : RÉSERVATIONS D'UN DÉPART (liste du guichet)
    public List<ReservationGuichet> DuDepart(int departId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT r.Id, r.NumeroSiege, cl.Nom, IFNULL(cl.Telephone, ''), r.Montant, r.Statut
            FROM Reservations r JOIN Clients cl ON cl.Id = r.ClientId
            WHERE r.DepartId = @d ORDER BY r.NumeroSiege
            """, ("@d", departId));
        using var r = cmd.ExecuteReader();
        var liste = new List<ReservationGuichet>();
        while (r.Read())
            liste.Add(new ReservationGuichet(Convert.ToInt32(r.GetValue(0)), Convert.ToInt32(r.GetValue(1)), r.GetString(2), r.GetString(3),
                Convert.ToDecimal(r.GetValue(4)), (StatutReservation)Convert.ToInt32(r.GetValue(5))));
        return liste;
    }

    // >>> FONCTIONNALITE : ANNULER une réservation
    // Le siège redevient libre (il n'est compté que pour les réservations en attente ou payées) et le billet est annulé.
    public string? Annuler(int reservationId)
    {
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        long active = Requete(c, tx, "SELECT COUNT(*) FROM Reservations WHERE Id = @r AND Statut IN (0, 1) FOR UPDATE", ("@r", reservationId));
        if (active == 0) return "Cette réservation est déjà annulée ou reportée.";
        Ecrire(c, tx, "UPDATE Reservations SET Statut = @s WHERE Id = @r", ("@s", (int)StatutReservation.Annulee), ("@r", reservationId));
        Ecrire(c, tx, "UPDATE Billets SET Statut = @s WHERE ReservationId = @r", ("@s", (int)StatutBillet.Annule), ("@r", reservationId));
        JournaliserDans(c, tx, $"Réservation n°{reservationId} annulée : le siège est libéré");
        tx.Commit();
        return null;
    }

    // >>> FONCTIONNALITE : REPORTER une réservation sur un autre départ (même ligne, autre date ou autre heure)
    // Le nouveau départ est verrouillé pendant la vérification du siège, comme pour une vente.
    public string? Reporter(int reservationId, int nouveauDepartId, int nouveauSiege)
    {
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();

        long ligneActuelle = Requete(c, tx, """
            SELECT IFNULL(MAX(d.LigneId), 0) FROM Reservations r JOIN Departs d ON d.Id = r.DepartId
            WHERE r.Id = @r AND r.Statut IN (0, 1)
            """, ("@r", reservationId));
        if (ligneActuelle == 0) return "Cette réservation ne peut plus être reportée (annulée ou déjà reportée).";

        long ligneNouvelle = Requete(c, tx, "SELECT IFNULL(MAX(LigneId), 0) FROM Departs WHERE Id = @d AND Statut = 0 AND DateHeure > NOW() FOR UPDATE",
            ("@d", nouveauDepartId));
        if (ligneNouvelle == 0) return "Le nouveau départ n'est pas en vente.";
        if (ligneNouvelle != ligneActuelle) return "Le report se fait sur la même ligne (même trajet), à une autre date ou une autre heure.";

        long capacite = Requete(c, tx, "SELECT v.Capacite FROM Departs d JOIN Vehicules v ON v.Id = d.VehiculeId WHERE d.Id = @d", ("@d", nouveauDepartId));
        if (nouveauSiege < 1 || nouveauSiege > capacite) return $"Le siège {nouveauSiege} n'existe pas dans ce car ({capacite} places).";
        if (Requete(c, tx, $"SELECT COUNT(*) FROM Reservations r WHERE r.DepartId = @d AND r.NumeroSiege = @s AND {Occupee}",
                ("@d", nouveauDepartId), ("@s", nouveauSiege)) > 0)
            return $"Le siège {nouveauSiege} est déjà pris sur ce départ.";

        Ecrire(c, tx, "UPDATE Reservations SET DepartId = @d, NumeroSiege = @s WHERE Id = @r",
            ("@d", nouveauDepartId), ("@s", nouveauSiege), ("@r", reservationId));
        JournaliserDans(c, tx, $"Réservation n°{reservationId} reportée sur le départ n°{nouveauDepartId}, siège {nouveauSiege}");
        tx.Commit();
        return null;
    }

    /// <summary>Les autres départs en vente de la même ligne (pour proposer un report).</summary>
    public List<DepartGuichet> DepartsPourReport(int ligneId, int departActuel)
    {
        var liste = new List<DepartGuichet>();
        for (int j = 0; j <= 14; j++)
            liste.AddRange(DepartsEnVente(DateTime.Today.AddDays(j)).Where(d => d.LigneId == ligneId && d.Id != departActuel && d.DateHeure > DateTime.Now && d.Restantes > 0));
        return liste;
    }
}
