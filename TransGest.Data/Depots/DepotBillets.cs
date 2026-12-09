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

    // >>> FONCTIONNALITE : ÉMETTRE UN BILLET après le paiement
    public Billet? Emettre(int reservationId) => null; // TODO

    // >>> FONCTIONNALITE : HISTORIQUE DES VENTES entre deux dates (branche feature/historique-ventes)
    public List<Reservation> Ventes(DateTime debut, DateTime fin) => new(); // TODO

    // ------------------------------------------------------------------
    // Forme du numéro de billet : TG-jjMM-CODEAGENCE-0000 (ex. TG-0712-YDE-0042)
    private static string FormaterNumero(DateTime date, string codeAgence, int rang) =>
        $"TG-{date:ddMM}-{codeAgence.Trim().ToUpperInvariant()}-{rang:0000}";
}