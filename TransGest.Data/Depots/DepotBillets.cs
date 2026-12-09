using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// DÉPÔT DES BILLETS : Tracy (branche feature/billets)
// Chaque action importante est notée avec _db.Journaliser(c, "...") (l'admin la voit en direct).
// =====================================================================
public class DepotBillets
{
    private readonly BaseDeDonnees _db;
    public DepotBillets(BaseDeDonnees db) => _db = db;

    // Requête commune pour lire les billets.
    private const string SelectBillets =
        "SELECT Id, ReservationId, Numero, EmisLe, Statut FROM Billets ";

    // >>> FONCTIONNALITE : ÉMETTRE UN BILLET après le paiement
    public Billet? Emettre(int reservationId) => null; // TODO

    // >>> FONCTIONNALITE : RETROUVER UN BILLET PAR RÉSERVATION
    public Billet? TrouverParReservation(int reservationId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectBillets + "WHERE ReservationId = @rid", ("@rid", reservationId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : RETROUVER UN BILLET PAR SON NUMÉRO
    public Billet? TrouverParNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectBillets + "WHERE Numero = @num", ("@num", numero.Trim().ToUpperInvariant()));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : HISTORIQUE DES VENTES entre deux dates (branche feature/historique-ventes)
    public List<Reservation> Ventes(DateTime debut, DateTime fin) => new(); // TODO

    // ------------------------------------------------------------------
    // Forme du numéro de billet : TG-jjMM-CODEAGENCE-0000 (ex. TG-0712-YDE-0042)
    private static string FormaterNumero(DateTime date, string codeAgence, int rang) =>
        $"TG-{date:ddMM}-{codeAgence.Trim().ToUpperInvariant()}-{rang:0000}";

    // Transforme une ligne du résultat SQL en objet Billet.
    // Ordre des colonnes du SELECT : 0 Id, 1 ReservationId, 2 Numero, 3 EmisLe, 4 Statut
    private static Billet Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            ReservationId = r.GetInt32(1),
            Numero = r.GetString(2),
            EmisLe = r.GetDateTime(3),
            Statut = (StatutBillet)r.GetInt32(4)
        };
}