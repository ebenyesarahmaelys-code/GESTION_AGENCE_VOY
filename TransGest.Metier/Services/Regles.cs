using System.Globalization;
using System.Security.Cryptography;
using TransGest.Core.Models;

namespace TransGest.Core.Services;

/// <summary>
/// Mots de passe : on ne stocke JAMAIS le mot de passe lui-même, seulement son « empreinte » (hash).
/// PBKDF2 = on mélange le mot de passe avec un sel aléatoire 100 000 fois (lent exprès contre les pirates).
/// </summary>
public static class MotDePasse
{
    private const int Iterations = 100_000;

    public static (string Hash, string Sel) Creer(string motDePasse)
    {
        byte[] sel = RandomNumberGenerator.GetBytes(16);
        return (Convert.ToBase64String(Calculer(motDePasse, sel)), Convert.ToBase64String(sel));
    }

    public static bool Verifier(string motDePasse, string hash, string sel)
    {
        byte[] attendu = Convert.FromBase64String(hash);
        byte[] calcule = Calculer(motDePasse, Convert.FromBase64String(sel));
        return CryptographicOperations.FixedTimeEquals(attendu, calcule); // comparaison à temps constant
    }

    private static byte[] Calculer(string motDePasse, byte[] sel) =>
        Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, 32);
}

/// <summary>Tous les calculs d'argent au même endroit : prix, bagages, pénalité de report, remboursement.</summary>
public static class Tarifs
{
    public static int PrixBillet(Ligne ligne, Classe classe) => classe == Classe.Vip ? ligne.PrixVip : ligne.PrixStandard;

    // >>> FONCTIONNALITE : FIDÉLITÉ — 1 point par tranche de 1 000 FCFA dépensés (billets non annulés)
    public const int SeuilArgent = 40, SeuilOr = 100;
    public static int Points(int totalDepense) => totalDepense / 1000;
    public static string Niveau(int points) => points >= SeuilOr ? "OR" : points >= SeuilArgent ? "ARGENT" : "BRONZE";
    /// <summary>Réduction automatique selon le niveau : Argent -5 %, Or -10 %.</summary>
    public static int RemiseFidelite(int points) => points >= SeuilOr ? 10 : points >= SeuilArgent ? 5 : 0;
    /// <summary>Promotion + fidélité s'additionnent, sans dépasser 50 %.</summary>
    public static int PourcentRemise(int promo, int fidelite) => Math.Min(50, promo + fidelite);
    public static int PrixRemise(int prix, int pourcent) => prix - prix * pourcent / 100;

    /// <summary>Frais de bagage : gratuit jusqu'à la franchise (15 kg), forfait au-delà.</summary>
    public static int FraisBagage(double poidsKg, Parametres p) => poidsKg > p.FranchiseBagageKg ? p.FraisBagageExcedent : 0;

    public static int PenaliteReport(int prixBillet, Parametres p) => prixBillet * p.PenaliteReportPourcent / 100;

    /// <summary>Remboursement d'une annulation : le pourcentage fixé par l'admin (90 %) tant que le car n'est pas parti, rien après.</summary>
    public static int Remboursement(int prixBillet, DateTime depart, DateTime maintenant, Parametres p)
    {
        if (maintenant >= depart) return 0;
        return prixBillet * p.RemboursementPourcent / 100;
    }

    /// <summary>6500 → « 6 500 FCFA ».</summary>
    public static string Fcfa(int montant) =>
        montant.ToString("#,0", new NumberFormatInfo { NumberGroupSeparator = " " }) + " FCFA";
}

/// <summary>Fabrique les codes lisibles : numéro de billet et code bagage lié au siège.</summary>
public static class Codes
{
    /// <summary>TG-3011-YD-0814 : jour+mois, 2 lettres de l'agence, numéro du jour.</summary>
    public static string NumeroBillet(DateTime date, string codeAgence, int numeroDuJour) =>
        $"TG-{date:ddMM}-{codeAgence[..Math.Min(2, codeAgence.Length)]}-{numeroDuJour:0000}";

    /// <summary>YDE-DLA-3011-S14-B1 : origine, destination, date, siège, n° du bagage.</summary>
    public static string CodeBagage(string origine, string destination, DateTime date, int siege, int numeroBagage) =>
        $"{origine}-{destination}-{date:ddMM}-S{siege:00}-B{numeroBagage}";

    /// <summary>Contrôle à l'embarquement : le code bagage correspond-il bien au siège du passager ?</summary>
    public static bool BagageCorrespond(string codeBagage, int siege) => codeBagage.Contains($"-S{siege:00}-");
}

/// <summary>Une case du plan du car : un siège ou l'allée.</summary>
public record CasePlan(int Numero, bool EstAllee, PositionSiege Position);

/// <summary>Dessine le plan du car : 2+2 (Standard) ou 2+1 (VIP), avec l'allée au milieu.</summary>
public static class PlanDuCar
{
    /// <summary>Nombre de colonnes à l'écran : les sièges d'une rangée + 1 pour l'allée.</summary>
    public static int Colonnes(Vehicule v) => v.SiegesParRangee + 1;

    public static List<CasePlan> Cases(Vehicule v)
    {
        var cases = new List<CasePlan>();
        int parRangee = v.SiegesParRangee;
        for (int n = 1; n <= v.Capacite; n++)
        {
            int col = (n - 1) % parRangee;             // 0,1 | allée | 2,3   (ou 0,1 | allée | 2 en VIP)
            if (col == 2) cases.Add(new CasePlan(0, true, PositionSiege.Couloir));
            bool fenetre = col == 0 || col == parRangee - 1;
            cases.Add(new CasePlan(n, false, fenetre ? PositionSiege.Fenetre : PositionSiege.Couloir));
            // Dernière rangée incomplète : on complète la ligne pour garder l'alignement
            if (n == v.Capacite)
            {
                int restant = (parRangee + 1) - ((col < 2 ? col + 1 : col + 2));
                for (int i = 0; i < restant; i++) cases.Add(new CasePlan(0, true, PositionSiege.Couloir));
            }
        }
        return cases;
    }
}
