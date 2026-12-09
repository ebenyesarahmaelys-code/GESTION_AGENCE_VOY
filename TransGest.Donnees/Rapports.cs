using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Une ligne du manifeste : un passager d'un voyage, avec ses bagages.</summary>
public record LigneManifeste(int Siege, string Numero, string Passager, string Telephone, string Cni, StatutBillet Statut,
    int NombreBagages, double PoidsBagages, string CodesBagages);

/// <summary>Les chiffres d'un caissier, d'un moyen de paiement ou d'un voyage dans le rapport du jour.</summary>
public record LigneRapport(string Libelle, int Billets, int Montant);
public record VoyageRapport(DateTime Heure, string Ligne, int Vague, string Car, int Occupees, int Capacite, int Recette);

/// <summary>Le rapport du jour d'une agence : la caisse (ventes faites ce jour-là) et les voyages du jour.</summary>
public record RapportJour(DateTime Jour, string Agence, List<LigneRapport> ParCaissier, List<LigneRapport> ParMoyen,
    List<VoyageRapport> Voyages, int TotalBillets, int TotalMontant, int Annulations);

/// <summary>Les documents du chef d'agence : manifeste d'un voyage, rapport du jour.</summary>
public class DepotRapports
{
    private readonly BaseDeDonnees _db;
    public DepotRapports(BaseDeDonnees db) => _db = db;

    /// <summary>La liste des passagers d'un voyage, par numéro de siège (billets annulés exclus).</summary>
    public List<LigneManifeste> Manifeste(int departId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT b.Siege, b.Numero, b.NomPassager, IFNULL(b.Telephone, ''), IFNULL(b.Cni, ''), b.Statut,
                   (SELECT COUNT(*) FROM Bagages g WHERE g.BilletId = b.Id),
                   (SELECT IFNULL(SUM(g.Poids), 0) FROM Bagages g WHERE g.BilletId = b.Id),
                   (SELECT IFNULL(GROUP_CONCAT(g.Code, ' '), '') FROM Bagages g WHERE g.BilletId = b.Id)
            FROM Billets b WHERE b.DepartId = $d AND b.Statut NOT IN ($annule, $reporte) ORDER BY b.Siege
            """, null, ("$d", departId), ("$annule", (int)StatutBillet.Annule), ("$reporte", (int)StatutBillet.Reporte));
        var liste = new List<LigneManifeste>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new LigneManifeste(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
                (StatutBillet)r.GetInt32(5), r.GetInt32(6), r.GetDouble(7), r.GetString(8)));
        return liste;
    }

    public RapportJour Jour(int agenceId, DateTime jour)
    {
        using var c = _db.Ouvrir();
        string du = Texte(jour.Date), au = Texte(jour.Date.AddDays(1));
        string agence = Commande(c, "SELECT Nom FROM Agences WHERE Id = $a", null, ("$a", agenceId)).ExecuteScalar() as string ?? "";

        // La caisse : tous les mouvements d'argent du jour (ventes, excédents bagages, pénalités de report,
        // MOINS les remboursements d'annulation), pour les voyages de cette agence.
        var mouvements = new List<(string Vendeur, MoyenPaiement Moyen, TypePaiement Type, int Montant, int Reservation)>();
        using (var cmd = Commande(c, """
            SELECT IFNULL(u.Nom, 'Vente en ligne'), p.Moyen, p.Type, p.Montant, r.Id
            FROM Paiements p JOIN Reservations r ON r.Id = p.ReservationId JOIN Departs d ON d.Id = r.DepartId
            LEFT JOIN Utilisateurs u ON u.Id = r.VendeurId
            WHERE d.AgenceId = $a AND p.Date >= $du AND p.Date < $au
            """, null, ("$a", agenceId), ("$du", du), ("$au", au)))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) mouvements.Add((r.GetString(0), (MoyenPaiement)r.GetInt32(1), (TypePaiement)r.GetInt32(2), r.GetInt32(3), r.GetInt32(4)));

        // Les billets vendus ce jour-là, par réservation
        var billetsVendus = new Dictionary<int, int>();
        using (var cmd = Commande(c, """
            SELECT r.Id, COUNT(b.Id) FROM Reservations r JOIN Departs d ON d.Id = r.DepartId JOIN Billets b ON b.ReservationId = r.Id
            WHERE d.AgenceId = $a AND r.Date >= $du AND r.Date < $au GROUP BY r.Id
            """, null, ("$a", agenceId), ("$du", du), ("$au", au)))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) billetsVendus[r.GetInt32(0)] = r.GetInt32(1);

        static int Net((string, MoyenPaiement, TypePaiement Type, int Montant, int) m) => m.Type == TypePaiement.Remboursement ? -m.Montant : m.Montant;
        List<LigneRapport> Grouper(Func<(string Vendeur, MoyenPaiement Moyen, TypePaiement Type, int Montant, int Reservation), string> cle) =>
            mouvements.GroupBy(cle)
                .Select(g => new LigneRapport(g.Key,
                    g.Where(m => m.Type == TypePaiement.Encaissement).Select(m => m.Reservation).Distinct().Sum(id => billetsVendus.GetValueOrDefault(id)),
                    g.Sum(Net)))
                .OrderByDescending(l => l.Montant).ToList();
        var parCaissier = Grouper(m => m.Vendeur);
        var parMoyen = Grouper(m => m.Moyen switch { MoyenPaiement.OrangeMoney => "Orange Money", MoyenPaiement.MtnMomo => "MTN MoMo", _ => "Espèces" });

        // Les voyages du jour : remplissage et recette (billets + bagages)
        var voyages = new List<VoyageRapport>();
        using (var cmd = Commande(c, """
            SELECT d.DateHeure, ao.Ville || ' → ' || ad.Ville, d.Vague, v.Immatriculation,
                   (SELECT COUNT(*) FROM PlacesDepart pl WHERE pl.DepartId = d.Id AND pl.Statut = 2), v.Capacite,
                   (SELECT IFNULL(SUM(b.Prix), 0) FROM Billets b WHERE b.DepartId = d.Id AND b.Statut NOT IN (2, 3))
                 + (SELECT IFNULL(SUM(g.Frais), 0) FROM Bagages g JOIN Billets b ON b.Id = g.BilletId WHERE b.DepartId = d.Id AND b.Statut NOT IN (2, 3))
            FROM Departs d JOIN Lignes l ON l.Id = d.LigneId JOIN Agences ao ON ao.Id = l.AgenceDepartId
            JOIN Agences ad ON ad.Id = l.AgenceArriveeId JOIN Vehicules v ON v.Id = d.VehiculeId
            WHERE d.AgenceId = $a AND d.DateHeure >= $du AND d.DateHeure < $au ORDER BY d.DateHeure
            """, null, ("$a", agenceId), ("$du", du), ("$au", au)))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                voyages.Add(new VoyageRapport(Date(r.GetString(0)), r.GetString(1), r.GetInt32(2), r.GetString(3), r.GetInt32(4), r.GetInt32(5), r.GetInt32(6)));

        int annulations = (int)Scalaire(c, """
            SELECT COUNT(*) FROM Billets b JOIN Departs d ON d.Id = b.DepartId JOIN Reservations r ON r.Id = b.ReservationId
            WHERE d.AgenceId = $a AND b.Statut = 2 AND r.Date >= $du AND r.Date < $au
            """, null, ("$a", agenceId), ("$du", du), ("$au", au));

        return new RapportJour(jour.Date, agence, parCaissier, parMoyen, voyages,
            billetsVendus.Values.Sum(), mouvements.Sum(Net), annulations);
    }
}
