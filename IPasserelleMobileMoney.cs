using TransGest.Modeles.Paiements;

namespace TransGest.Services.Paiements
{
    /// <summary>
    /// Point de branchement vers les API Orange Money / MTN MoMo.
    /// Une implémentation réelle nécessite un compte marchand et ses identifiants (non fournis ici) :
    /// il suffit de l'écrire et de la déclarer dans ConteneurServicesApplication, sans toucher au reste.
    /// Elle ne doit pas lever d'exception pour un refus normal (solde insuffisant...) : retourner ResultatTransactionMobile.Echec.
    /// </summary>
    public interface IPasserelleMobileMoney
    {
        /// <summary>Demande le débit du client. paiement.ReferenceTransaction sert de référence marchande (clé d'idempotence).</summary>
        ResultatTransactionMobile DemanderPaiement(PaiementMobile paiement);

        /// <summary>Rembourse "montant" sur le numéro du paiement d'origine. referenceRemboursement est une clé d'idempotence.</summary>
        ResultatTransactionMobile EffectuerRemboursement(PaiementMobile paiementOrigine, decimal montant, string referenceRemboursement, string motif);
    }
}
