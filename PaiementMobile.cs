using System;

namespace TransGest.Modeles.Paiements
{
    /// <summary>
    /// Classe abstraite de base d'un paiement par Mobile Money (polymorphisme).
    /// Chaque opérateur fournit son code, son nom et son taux de frais.
    /// </summary>
    public abstract class PaiementMobile
    {
        public const string CodeOrangeMoney = "ORANGE_MONEY";
        public const string CodeMtnMomo = "MTN_MOMO";

        public const string StatutEnAttente = "EN_ATTENTE";
        public const string StatutConfirme = "CONFIRME";
        public const string StatutEchec = "ECHEC";

        public int Id { get; set; }
        public int ClientId { get; set; }
        public string NumeroTelephone { get; set; }
        public decimal Montant { get; set; }                    // Prix du billet (hors frais), en FCFA
        public string ReferenceTransaction { get; set; }        // Référence générée par TransGest (envoyée à l'opérateur)
        public string ReferenceOperateur { get; set; }          // Référence retournée par l'opérateur après confirmation
        public string Statut { get; set; } = StatutEnAttente;
        public DateTime DatePaiement { get; set; } = DateTime.Now;

        /// <summary>Code stocké en base (colonne "operateur").</summary>
        public abstract string CodeOperateur { get; }

        /// <summary>Libellé affiché à l'écran.</summary>
        public abstract string NomOperateur { get; }

        /// <summary>Taux de frais appliqué par l'opérateur (ex: 0.01 = 1 %).</summary>
        protected abstract decimal TauxFrais { get; }

        /// <summary>Frais arrondis au FCFA entier (pas de décimales en XAF).</summary>
        public decimal CalculerFrais()
        {
            return Math.Round(Montant * TauxFrais, 0, MidpointRounding.AwayFromZero);
        }

        public decimal MontantTotalDebite
        {
            get { return Montant + CalculerFrais(); }
        }
    }
}
