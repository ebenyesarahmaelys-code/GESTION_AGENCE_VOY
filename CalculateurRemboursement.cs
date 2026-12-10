using System;

namespace TransGest.Services.Billets
{
    /// <summary>
    /// Règle de remboursement à l'annulation d'un billet, selon le temps restant avant le départ.
    /// TODO : barème PROVISOIRE, à faire valider par l'agence.
    /// Le remboursement porte sur le prix du billet (les frais de l'opérateur ne sont pas remboursés).
    /// </summary>
    public static class CalculateurRemboursement
    {
        public static readonly TimeSpan DelaiRemboursementTotal = TimeSpan.FromHours(24);    // 24 h ou plus : 100 %
        public static readonly TimeSpan DelaiRemboursementPartiel = TimeSpan.FromHours(2);   // de 2 h à 24 h : 50 %
        public const decimal TauxTotal = 1.0m;
        public const decimal TauxPartiel = 0.5m;
        // Moins de 2 h avant le départ : 0 % ; départ passé : annulation impossible.

        public static bool AnnulationPossible(DateTime dateDepart, DateTime maintenant)
        {
            return dateDepart > maintenant;
        }

        /// <summary>Montant remboursé, arrondi au FCFA. Retourne 0 si le départ est passé.</summary>
        public static decimal Calculer(decimal prixBillet, DateTime dateDepart, DateTime maintenant)
        {
            if (!AnnulationPossible(dateDepart, maintenant)) return 0m;
            TimeSpan restant = dateDepart - maintenant;
            decimal taux = restant >= DelaiRemboursementTotal ? TauxTotal
                         : restant >= DelaiRemboursementPartiel ? TauxPartiel
                         : 0m;
            return Math.Round(prixBillet * taux, 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>Texte expliquant la règle appliquée, pour l'écran d'annulation.</summary>
        public static string DecrireRegle(DateTime dateDepart, DateTime maintenant)
        {
            if (!AnnulationPossible(dateDepart, maintenant)) return "Départ passé : annulation impossible.";
            TimeSpan restant = dateDepart - maintenant;
            if (restant >= DelaiRemboursementTotal) return "Plus de 24 h avant le départ : remboursement de 100 % du prix.";
            if (restant >= DelaiRemboursementPartiel) return "Entre 2 h et 24 h avant le départ : remboursement de 50 % du prix.";
            return "Moins de 2 h avant le départ : aucun remboursement.";
        }
    }
}
