using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Une ligne de l'historique des ventes (un billet vendu, avec tout ce qu'il faut pour retrouver la personne).</summary>
public record LigneVente(
    int BilletId, string Numero, DateTime DateVente, int DepartId, DateTime DateDepart, string Trajet, int Vague, int Siege,
    string Passager, string Telephone, string Cni, Classe Classe, int Prix, int FraisBagages, StatutBillet Statut,
    string Vendeur, MoyenPaiement Moyen, string Canal, string Lettre);

/// <summary>
/// L'historique des ventes : retrouver un billet par numéro, nom, téléphone ou CNI, sur une période.
/// Sert aussi à réimprimer un billet (duplicata).
/// </summary>
public class DepotVentes
{
    private readonly BaseDeDonnees _db;
    public DepotVentes(BaseDeDonnees db) => _db = db;

    /// <summary>
    /// Les billets vendus par l'agence entre deux dates (date de vente), filtrés par un texte libre.
    /// vendeurId : si renseigné, seulement les ventes de ce caissier.
    /// </summary>
    public List<LigneVente> Rechercher(int agenceId, string texte, DateTime du, DateTime au, int? vendeurId = null)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT b.Id, b.Numero, r.Date, d.Id, d.DateHeure, ao.Ville || ' → ' || ad.Ville, d.Vague, b.Siege,
                   b.NomPassager, IFNULL(b.Telephone, ''), IFNULL(b.Cni, ''), b.Classe, b.Prix,
                   (SELECT IFNULL(SUM(g.Frais), 0) FROM Bagages g WHERE g.BilletId = b.Id),
                   b.Statut, IFNULL(u.Nom, 'En ligne'),
                   (SELECT p.Moyen FROM Paiements p WHERE p.ReservationId = r.Id ORDER BY p.Id LIMIT 1), r.Canal, IFNULL(d.Lettre, '')
            FROM Billets b
            JOIN Reservations r ON r.Id = b.ReservationId
            JOIN Departs d ON d.Id = b.DepartId
            JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId
            JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            LEFT JOIN Utilisateurs u ON u.Id = r.VendeurId
            WHERE d.AgenceId = $a AND r.Date >= $du AND r.Date < $au
              AND ($v IS NULL OR r.VendeurId = $v)
              AND ($t = '' OR b.Numero LIKE $like OR b.NomPassager LIKE $like OR b.Telephone LIKE $like OR b.Cni LIKE $like)
            ORDER BY r.Date DESC, b.Id DESC
            LIMIT 500
            """, null,
            ("$a", agenceId), ("$du", Texte(du.Date)), ("$au", Texte(au.Date.AddDays(1))), ("$v", vendeurId),
            ("$t", texte.Trim()), ("$like", "%" + texte.Trim() + "%"));

        var liste = new List<LigneVente>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new LigneVente(
                r.GetInt32(0), r.GetString(1), Date(r.GetString(2)), r.GetInt32(3), Date(r.GetString(4)), r.GetString(5), r.GetInt32(6), r.GetInt32(7),
                r.GetString(8), r.GetString(9), r.GetString(10), (Classe)r.GetInt32(11), r.GetInt32(12), r.GetInt32(13),
                (StatutBillet)r.GetInt32(14), r.GetString(15), r.IsDBNull(16) ? MoyenPaiement.Especes : (MoyenPaiement)r.GetInt32(16), r.GetString(17), r.GetString(18)));
        return liste;
    }

    /// <summary>Un billet et ses bagages (pour le réimprimer).</summary>
    public (Billet Billet, List<Bagage> Bagages)? Billet(int billetId)
    {
        using var c = _db.Ouvrir();
        Billet? billet = null;
        using (var cmd = Commande(c, "SELECT Id, Numero, ReservationId, DepartId, Siege, NomPassager, IFNULL(Telephone, ''), IFNULL(Cni, ''), Classe, Prix, Statut FROM Billets WHERE Id = $b",
                   null, ("$b", billetId)))
        using (var r = cmd.ExecuteReader())
            if (r.Read())
                billet = new Billet
                {
                    Id = r.GetInt32(0), Numero = r.GetString(1), ReservationId = r.GetInt32(2), DepartId = r.GetInt32(3), Siege = r.GetInt32(4),
                    NomPassager = r.GetString(5), Telephone = r.GetString(6), Cni = r.GetString(7),
                    Classe = (Classe)r.GetInt32(8), Prix = r.GetInt32(9), Statut = (StatutBillet)r.GetInt32(10)
                };
        if (billet == null) return null;

        var bagages = new List<Bagage>();
        using (var cmd = Commande(c, "SELECT Id, BilletId, Code, Poids, Frais FROM Bagages WHERE BilletId = $b ORDER BY Id", null, ("$b", billetId)))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                bagages.Add(new Bagage { Id = r.GetInt32(0), BilletId = r.GetInt32(1), Code = r.GetString(2), Poids = r.GetDouble(3), Frais = r.GetInt32(4) });
        return (billet, bagages);
    }
}
