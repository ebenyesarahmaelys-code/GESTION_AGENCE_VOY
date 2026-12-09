using TransGest.Core.Models;
using TransGest.Data;

namespace TransGest.App.Services;

/// <summary>
/// Ce qu'on affiche après un scan, sur le PC comme sur le téléphone.
/// Niveau : « Ok » (vert), « Alerte » (orange), « Erreur » (rouge).
/// </summary>
public record ResultatScan(string Niveau, string Titre, string Details, string Bagages, int BilletId, bool PeutEmbarquer);

/// <summary>
/// Les règles du contrôle à l'embarquement, au même endroit pour l'écran du PC et pour le téléphone :
/// un code « TG-… » est un billet, sinon c'est une étiquette bagage (ex. YDE-DLA-3011-S14-B1).
/// </summary>
public static class Controle
{
    public static ResultatScan Analyser(string code, int departId)
    {
        code = code.Trim().ToUpperInvariant().Replace(" ", "");
        if (code.StartsWith("TG-")) return Billet(code, departId);
        // Code d'embarquement court : une lettre + le siège (ex. A33), donné par le passager
        if (System.Text.RegularExpressions.Regex.IsMatch(code, @"^[A-Z]{1,2}\d{1,2}$"))
            return Resultat(Session.Embarquement.ControlerCode(code, departId), code);
        return Bagage(code, departId);
    }

    private static ResultatScan Billet(string numero, int departId) => Resultat(Session.Embarquement.ControlerBillet(numero, departId), numero);

    private static ResultatScan Resultat(ControleBillet b, string numero)
    {
        string identite = $"{b.Passager} · siège {b.Siege:00}{(b.Classe == Classe.Vip ? " VIP" : "")}\n" +
                          $"CNI : {(string.IsNullOrWhiteSpace(b.Cni) ? "non renseignée" : b.Cni)} · tél. {b.Telephone}";
        string bagages = b.Bagages.Count == 0 ? "" : "Bagages à charger : " + string.Join("  ·  ", b.Bagages.Select(g => $"{g.Code} ({g.Poids:0.#} kg)"));
        return b.Resultat switch
        {
            ResultatControle.Valide => new("Ok", $"Billet valide · {b.Numero}",
                identite + "\nComparez le nom avec la pièce d'identité, puis « Faire monter ».", bagages, b.BilletId, true),
            ResultatControle.DejaEmbarque => new("Erreur", "Billet déjà utilisé",
                identite + "\nCe passager est déjà monté : le billet ne peut pas servir deux fois.", bagages, 0, false),
            ResultatControle.AutreVoyage => new("Alerte", "Mauvais car", identite + $"\nCe billet est pour : {b.AutreVoyage}.", bagages, 0, false),
            ResultatControle.Annule => new("Erreur", "Billet annulé ou reporté", identite + "\nIl n'est plus valable pour voyager.", "", 0, false),
            ResultatControle.NonConfirme => new("Alerte", "Réservation en ligne non confirmée", identite +
                "\nLe passager doit d'abord passer au guichet (CNI vérifiée, billet remis), puis revenir embarquer.", bagages, 0, false),
            _ => new("Erreur", "Billet introuvable", $"Aucun billet pour « {numero} » : vérifiez le code ou le numéro.", "", 0, false)
        };
    }

    private static ResultatScan Bagage(string code, int departId)
    {
        var g = Session.Embarquement.ControlerBagage(code, departId);
        if (!g.Trouve) return new("Erreur", "Étiquette inconnue", $"Aucun bagage « {code} ».", "", 0, false);
        string qui = $"{g.Code} · {g.Passager}, siège {g.Siege:00} · {g.Poids:0.#} kg";
        if (!g.BonVoyage) return new("Erreur", "Bagage d'un autre car", $"{qui}\nIl part sur : {g.AutreVoyage}. Ne pas charger.", "", 0, false);
        if (!g.PassagerABord) return new("Alerte", "Bagage OK, passager pas encore monté", $"{qui}\nOn charge le bagage quand son propriétaire est à bord.", "", 0, false);
        return new("Ok", "Bagage OK · à charger", $"{qui}\nLe siège de l'étiquette correspond au billet.", "", 0, false);
    }

    /// <summary>Fait monter le passager du billet contrôlé.</summary>
    public static ResultatScan Embarquer(int billetId, int controleurId)
    {
        var lu = Session.Ventes.Billet(billetId);
        if (lu == null) return new("Erreur", "Billet introuvable", "", "", 0, false);
        var billet = lu.Value.Billet;
        return Session.Embarquement.Embarquer(billetId, controleurId)
            ? new("Ok", $"{billet.NomPassager} est à bord", $"Siège {billet.Siege:00} · {billet.Numero}", "", 0, false)
            : new("Erreur", "Déjà embarqué", "Ce billet vient d'être utilisé (scanné sur un autre poste ?).", "", 0, false);
    }
}
