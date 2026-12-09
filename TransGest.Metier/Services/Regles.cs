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

    // >>> FONCTIONNALITE : FIDÉLITÉ — des points à chaque voyage, sans aucun code à saisir.
    // Réglage par défaut : 5 points par voyage payé ; à 20 points, le voyage suivant est à -50 % ;
    // à 40 points, le voyage suivant est GRATUIT, puis le compteur repart à 0.
    // Avec 5 points par voyage, un cycle = 9 voyages : 4 plein tarif → 5e à -50 % → 3 plein tarif → 9e gratuit.

    /// <summary>Nombre de voyages dans un cycle complet (jusqu'au voyage gratuit compris).</summary>
    public static int VoyagesParCycle(Parametres p) => Math.Max(1, p.FidelitePalierGratuit / Math.Max(1, p.FidelitePointsParVoyage)) + 1;

    /// <summary>Les points du client d'après le nombre de voyages qu'il a payés (billets non annulés).</summary>
    public static int Points(int voyagesPayes, Parametres p) => voyagesPayes % VoyagesParCycle(p) * p.FidelitePointsParVoyage;

    /// <summary>La réduction du PROCHAIN voyage : 100 (gratuit), le pourcentage du palier 1 (ex. 50), ou 0.</summary>
    public static int RemiseFidelite(int points, Parametres p) =>
        points >= p.FidelitePalierGratuit ? 100
        : points >= p.FidelitePalierReduction && points < p.FidelitePalierReduction + p.FidelitePointsParVoyage ? p.FidelitePourcentReduction
        : 0;

    /// <summary>Ce qu'on affiche au client et à la caisse : « Prochain voyage gratuit », « -50 % sur le prochain voyage »…</summary>
    public static string MessageFidelite(int points, Parametres p)
    {
        int remise = RemiseFidelite(points, p);
        if (remise == 100) return "Le prochain voyage est gratuit (palier fidélité).";
        if (remise > 0) return $"Le prochain voyage est à -{remise} % (palier fidélité).";
        int cible = points < p.FidelitePalierReduction ? p.FidelitePalierReduction : p.FidelitePalierGratuit;
        int voyages = (int)Math.Ceiling((cible - points) / (double)Math.Max(1, p.FidelitePointsParVoyage));
        return cible == p.FidelitePalierReduction
            ? $"Encore {voyages} voyage(s) et le suivant est à -{p.FidelitePourcentReduction} %."
            : $"Encore {voyages} voyage(s) et le suivant est gratuit.";
    }

    /// <summary>La promotion puis la fidélité, l'une après l'autre : 8 000 → -15 % = 6 800 → -50 % = 3 400.</summary>
    public static int PrixAvecRemises(int prix, int pourcentPromo, int pourcentFidelite) =>
        PrixRemise(PrixRemise(prix, pourcentPromo), pourcentFidelite);
    public static int PrixRemise(int prix, int pourcent) => prix - prix * Math.Clamp(pourcent, 0, 100) / 100;

    // >>> FONCTIONNALITE : COLIS — un forfait jusqu'à 5 kg, puis un prix par kilo en plus
    public const double ColisPoidsForfait = 5;
    public static int PrixColis(double poidsKg, Parametres p) =>
        p.ColisForfait + (int)Math.Ceiling(Math.Max(0, poidsKg - ColisPoidsForfait)) * p.ColisPrixKg;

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
