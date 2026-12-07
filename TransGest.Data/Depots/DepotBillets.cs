using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// À COMPLÉTER : Ompiba (branches feature/billets et feature/historique-ventes)
// Chaque action importante est notée avec _db.Journaliser(c, "...") (l'admin la voit en direct).
// =====================================================================
public class DepotBillets
{
    private readonly BaseDeDonnees _db;
    public DepotBillets(BaseDeDonnees db) => _db = db;

    // >>> FONCTIONNALITE : ÉMETTRE UN BILLET après le paiement
    // TODO Ompiba : générer un numéro unique, ex. TG-0712-YDE-0042 (jour, mois, code agence, numéro),
    // l'enregistrer dans la table Billets et renvoyer le billet.
    public Billet? Emettre(int reservationId) => null;

    // >>> FONCTIONNALITE : HISTORIQUE DES VENTES entre deux dates
    // TODO Ompiba : réservations payées entre debut et fin, avec le client, le trajet, le montant et le vendeur.
    public List<Reservation> Ventes(DateTime debut, DateTime fin) => new();
}
