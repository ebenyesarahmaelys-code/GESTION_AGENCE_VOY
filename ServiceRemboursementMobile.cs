using System;
using TransGest.Depots.Paiements;
using TransGest.Modeles.Paiements;

namespace TransGest.Services.Paiements
{
    /// <summary>
    /// Exécute les remboursements enregistrés (EN_ATTENTE ou ECHEC) via la passerelle Mobile Money
    /// et met à jour leur statut. Un remboursement REUSSI n'est jamais rejoué.
    /// </summary>
    public class ServiceRemboursementMobile
    {
        private readonly DepotPaiementsMobiles _paiements;
        private readonly DepotRemboursementsMobiles _remboursements;
        private readonly IPasserelleMobileMoney _passerelle;

        public ServiceRemboursementMobile(DepotPaiementsMobiles paiements, DepotRemboursementsMobiles remboursements, IPasserelleMobileMoney passerelle)
        {
            _paiements = paiements;
            _remboursements = remboursements;
            _passerelle = passerelle;
        }

        /// <summary>Vrai si le remboursement a abouti. En cas d'échec, il reste à reprendre (statut ECHEC).</summary>
        public bool Executer(RemboursementMobile remboursement)
        {
            if (remboursement == null) throw new ArgumentNullException("remboursement");
            if (remboursement.Statut == RemboursementMobile.StatutReussi) return true;

            PaiementMobile paiement = _paiements.GetById(remboursement.PaiementId);
            if (paiement == null)
            {
                _remboursements.MarquerEchec(remboursement.Id);
                return false;
            }

            ResultatTransactionMobile resultat;
            try
            {
                resultat = _passerelle.EffectuerRemboursement(paiement, remboursement.Montant,
                    "TG-RBT-" + remboursement.Id, remboursement.Motif);
            }
            catch (Exception ex)
            {
                resultat = ResultatTransactionMobile.Echec("Passerelle indisponible : " + ex.Message);
            }

            if (resultat.Reussi)
            {
                _remboursements.MarquerReussi(remboursement.Id, resultat.ReferenceOperateur);
                remboursement.Statut = RemboursementMobile.StatutReussi;
                return true;
            }

            _remboursements.MarquerEchec(remboursement.Id);
            remboursement.Statut = RemboursementMobile.StatutEchec;
            return false;
        }

        /// <summary>Relance tous les remboursements EN_ATTENTE ou ECHEC. Retourne le nombre de réussites.</summary>
        public int RelancerRemboursementsNonAboutis()
        {
            int reussis = 0;
            foreach (RemboursementMobile r in _remboursements.ListerParStatut(RemboursementMobile.StatutEnAttente))
                if (Executer(r)) reussis++;
            foreach (RemboursementMobile r in _remboursements.ListerParStatut(RemboursementMobile.StatutEchec))
                if (Executer(r)) reussis++;
            return reussis;
        }
    }
}
