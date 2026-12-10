using System;
using TransGest.Modeles.Paiements;

namespace TransGest.Services.Paiements
{
    /// <summary>
    /// Passerelle de DÉVELOPPEMENT : aucun appel réseau, aucun vrai débit.
    /// Simule un refus pour les numéros finissant par "0000" (ex: 677 00 00 00).
    /// </summary>
    public class PasserelleMobileMoneySimulee : IPasserelleMobileMoney
    {
        /// <summary>Permet de simuler une panne de remboursement dans les tests.</summary>
        public bool EchecRemboursementSimule { get; set; }

        public ResultatTransactionMobile DemanderPaiement(PaiementMobile paiement)
        {
            if (paiement == null) throw new ArgumentNullException("paiement");
            if (paiement.NumeroTelephone != null && paiement.NumeroTelephone.EndsWith("0000"))
                return ResultatTransactionMobile.Echec("Solde insuffisant (simulation).");
            return ResultatTransactionMobile.Succes("SIM-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant());
        }

        public ResultatTransactionMobile EffectuerRemboursement(PaiementMobile paiementOrigine, decimal montant, string referenceRemboursement, string motif)
        {
            if (paiementOrigine == null) throw new ArgumentNullException("paiementOrigine");
            if (EchecRemboursementSimule)
                return ResultatTransactionMobile.Echec("Opérateur indisponible (simulation).");
            return ResultatTransactionMobile.Succes("SIM-RBT-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant());
        }
    }
}
