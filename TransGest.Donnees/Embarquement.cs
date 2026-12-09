using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Ce que le contrôle d'un billet a trouvé.</summary>
/// NonConfirme : réservation faite en ligne mais pas encore confirmée au guichet (CNI non vérifiée, billet non retiré).
public enum ResultatControle { Valide, Introuvable, Annule, AutreVoyage, DejaEmbarque, NonConfirme }

/// <summary>Le billet scanné et ce qu'il faut afficher au contrôleur.</summary>
public record ControleBillet(ResultatControle Resultat, int BilletId, string Numero, string Passager, string Cni, string Telephone,
    int Siege, Classe Classe, string AutreVoyage, List<Bagage> Bagages);

/// <summary>L'étiquette bagage scannée : à qui elle appartient, et si c'est bien le bon car.</summary>
public record ControleBagage(bool Trouve, bool BonVoyage, string Code, string Passager, int Siege, double Poids, bool PassagerABord, string AutreVoyage);

/// <summary>
/// Le CONTRÔLEUR à l'embarquement : vérifier un billet (bon voyage, pas annulé, pas déjà utilisé),
/// faire monter le passager (le billet passe à « Utilisé »), vérifier qu'un bagage va dans le bon car.
/// </summary>
public class DepotEmbarquement
{
    private readonly BaseDeDonnees _db;
    public DepotEmbarquement(BaseDeDonnees db) => _db = db;

    public ControleBillet ControlerBillet(string numero, int departId)
    {
        numero = numero.Trim().ToUpperInvariant();
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT b.Id, b.Numero, b.NomPassager, IFNULL(b.Cni, ''), IFNULL(b.Telephone, ''), b.Siege, b.Classe, b.Statut, b.DepartId,
                   ao.Ville || ' → ' || ad.Ville || ' · ' || DATE_FORMAT(d.DateHeure, '%d/%m %H:%i'),
                   (SELECT r.Canal = 'EnLigne' AND r.ConfirmeeLe IS NULL FROM Reservations r WHERE r.Id = b.ReservationId)
            FROM Billets b JOIN Departs d ON d.Id = b.DepartId JOIN Lignes l ON l.Id = d.LigneId
            JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            WHERE b.Numero = $n
            """, null, ("$n", numero));
        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return new ControleBillet(ResultatControle.Introuvable, 0, numero, "", "", "", 0, Classe.Standard, "", new());

        int billetId = r.GetInt32(0);
        var statut = (StatutBillet)r.GetInt32(7);
        bool memeVoyage = r.GetInt32(8) == departId;
        var resultat =
            statut == StatutBillet.Annule || statut == StatutBillet.Reporte ? ResultatControle.Annule
            : !memeVoyage ? ResultatControle.AutreVoyage
            : statut == StatutBillet.Utilise ? ResultatControle.DejaEmbarque
            : !r.IsDBNull(10) && r.GetInt64(10) == 1 ? ResultatControle.NonConfirme
            : ResultatControle.Valide;
        var controle = new ControleBillet(resultat, billetId, r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
            r.GetInt32(5), (Classe)r.GetInt32(6), memeVoyage ? "" : r.GetString(9), new());
        r.Close();

        using var bag = Commande(c, "SELECT Id, BilletId, Code, Poids, Frais FROM Bagages WHERE BilletId = $b ORDER BY Id", null, ("$b", billetId));
        using var rb = bag.ExecuteReader();
        while (rb.Read())
            controle.Bagages.Add(new Bagage { Id = rb.GetInt32(0), BilletId = rb.GetInt32(1), Code = rb.GetString(2), Poids = rb.GetDouble(3), Frais = rb.GetInt32(4) });
        return controle;
    }

    /// <summary>
    /// Contrôle par CODE D'EMBARQUEMENT (ex. A33 = voyage A du poste ce jour-là, siège 33), quand on ne peut pas scanner.
    /// On retrouve le billet correspondant, puis on applique exactement le même contrôle qu'avec le numéro du billet.
    /// Si la lettre est celle d'un autre voyage du jour, le contrôle répond « Mauvais car ».
    /// </summary>
    public ControleBillet ControlerCode(string code, int departId)
    {
        code = code.Trim().ToUpperInvariant();
        var m = System.Text.RegularExpressions.Regex.Match(code, @"^([A-Z]{1,2})(\d{1,2})$");
        if (!m.Success) return new ControleBillet(ResultatControle.Introuvable, 0, code, "", "", "", 0, Classe.Standard, "", new());
        string lettre = m.Groups[1].Value;
        int siege = int.Parse(m.Groups[2].Value);

        using var c = _db.Ouvrir();
        // le voyage qui porte cette lettre, dans le même poste et le même jour que le voyage contrôlé
        long voyage = Scalaire(c, """
            SELECT IFNULL((SELECT d2.Id FROM Departs d JOIN Departs d2 ON d2.AgenceId = d.AgenceId
                           AND substr(d2.DateHeure, 1, 10) = substr(d.DateHeure, 1, 10) AND d2.Lettre = $l
                           WHERE d.Id = $d), 0)
            """, null, ("$d", departId), ("$l", lettre));
        string? numero = voyage == 0 ? null : Commande(c,
            "SELECT Numero FROM Billets WHERE DepartId = $v AND Siege = $s AND Statut IN (0, 1) ORDER BY Id DESC LIMIT 1", null,
            ("$v", voyage), ("$s", siege)).ExecuteScalar() as string;
        return numero == null
            ? new ControleBillet(ResultatControle.Introuvable, 0, code, "", "", "", 0, Classe.Standard, "", new())
            : ControlerBillet(numero, departId);
    }

    /// <summary>Fait monter le passager. Faux si le billet n'était plus « Valide » (déjà scanné ailleurs entre-temps).</summary>
    public bool Embarquer(int billetId, int controleurId)
    {
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        int ok = Executer(c, "UPDATE Billets SET Statut = $u WHERE Id = $b AND Statut = $v", tx,
            ("$u", (int)StatutBillet.Utilise), ("$b", billetId), ("$v", (int)StatutBillet.Valide));
        if (ok == 1)
        {
            string numero = Commande(c, "SELECT Numero FROM Billets WHERE Id = $b", tx, ("$b", billetId)).ExecuteScalar() as string ?? "";
            DepotAudit.Ajouter(c, tx, controleurId, $"Embarquement {numero}", "", DateTime.Now);
        }
        tx.Commit();
        return ok == 1;
    }

    public ControleBagage ControlerBagage(string code, int departId)
    {
        code = code.Trim().ToUpperInvariant();
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT g.Code, b.NomPassager, b.Siege, g.Poids, b.Statut, b.DepartId,
                   ao.Ville || ' → ' || ad.Ville || ' · ' || DATE_FORMAT(d.DateHeure, '%d/%m %H:%i')
            FROM Bagages g JOIN Billets b ON b.Id = g.BilletId JOIN Departs d ON d.Id = b.DepartId
            JOIN Lignes l ON l.Id = d.LigneId JOIN Agences ao ON ao.Id = l.AgenceDepartId JOIN Agences ad ON ad.Id = l.AgenceArriveeId
            WHERE g.Code = $c
            """, null, ("$c", code));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new ControleBagage(false, false, code, "", 0, 0, false, "");
        bool bon = r.GetInt32(5) == departId;
        return new ControleBagage(true, bon, r.GetString(0), r.GetString(1), r.GetInt32(2), r.GetDouble(3),
            (StatutBillet)r.GetInt32(4) == StatutBillet.Utilise, bon ? "" : r.GetString(6));
    }
}
