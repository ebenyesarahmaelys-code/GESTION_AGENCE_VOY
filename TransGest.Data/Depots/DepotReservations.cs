using TransGest.Core.Modeles.Paiements;
using TransGest.Core.Modeles.Vehicules;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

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
    public string? Reserver(Reservation r) => "Réserver : pas encore fait (Sarah).";

    // >>> FONCTIONNALITE : PAYER une réservation
    // POLYMORPHISME : on reçoit un Paiement (Espèces, Orange Money ou MoMo) et on appelle p.Valider()
    // sans savoir de quel type il est.
    public string? Payer(Paiement p) => "Payer : pas encore fait (Sarah).";

    // >>> FONCTIONNALITE : ANNULER une réservation
    public string? Annuler(int reservationId) => "Annuler : pas encore fait (Sarah).";

    // >>> FONCTIONNALITE : REPORTER une réservation sur un autre départ
    public string? Reporter(int reservationId, int nouveauDepartId, int nouveauSiege) => "Reporter : pas encore fait (Sarah).";
}
