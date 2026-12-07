using TransGest.Core.Modeles.Paiements;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Sarah (branches feature/reservation-sieges et feature/annulation-report)
// Chaque action importante est notée avec _db.Journaliser(c, "...") (l'admin la voit en direct).
// =====================================================================
public class DepotReservations
{
    private readonly BaseDeDonnees _db;
    public DepotReservations(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : SIÈGES OCCUPÉS d'un départ (pour dessiner le plan)
    public HashSet<int> SiegesOccupes(int departId) => new(); // TODO Sarah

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
