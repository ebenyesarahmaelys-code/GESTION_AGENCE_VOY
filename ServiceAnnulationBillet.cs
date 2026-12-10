using System;
using TransGest.Depots.Billets;
using TransGest.Depots.Departs;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Departs;
using TransGest.Modeles.Paiements;
using TransGest.Services.Paiements;

namespace TransGest.Services.Billets
{
    /// <summary>Annulation d'un billet : libère la place puis rembourse selon CalculateurRemboursement.</summary>
    public class ServiceAnnulationBillet
    {
        private readonly DepotBillets _billets;
        private readonly DepotDeparts _departs;
        private readonly DepotAnnulationsBillets _annulations;
        private readonly ServiceRemboursementMobile _serviceRemboursement;

        public ServiceAnnulationBillet(DepotBillets billets, DepotDeparts departs, DepotAnnulationsBillets annulations,
            ServiceRemboursementMobile serviceRemboursement)
        {
            _billets = billets;
            _departs = departs;
            _annulations = annulations;
            _serviceRemboursement = serviceRemboursement;
        }

        /// <summary>
        /// Annule le billet. L'annulation est définitive dès que la base l'a enregistrée ;
        /// si le remboursement mobile échoue, il reste EN_ATTENTE/ECHEC et peut être relancé
        /// (ServiceRemboursementMobile.RelancerRemboursementsNonAboutis).
        /// </summary>
        public ResultatAnnulationBillet Annuler(string numeroUnique, string motif)
        {
            if (string.IsNullOrWhiteSpace(numeroUnique)) return ResultatAnnulationBillet.Echec("Le numéro de billet est obligatoire.");
            if (string.IsNullOrWhiteSpace(motif)) return ResultatAnnulationBillet.Echec("Le motif d'annulation est obligatoire.");
            if (motif.Trim().Length > 200) return ResultatAnnulationBillet.Echec("Le motif ne doit pas dépasser 200 caractères.");

            Billet billet = _billets.RechercherParNumeroUnique(numeroUnique);
            if (billet == null) return ResultatAnnulationBillet.Echec("Billet introuvable.");
            if (billet.Statut == Billet.StatutAnnule) return ResultatAnnulationBillet.Echec("Ce billet est déjà annulé.");

            Depart depart = _departs.GetById(billet.DepartId);
            if (depart == null) return ResultatAnnulationBillet.Echec("Départ introuvable.");

            DateTime maintenant = DateTime.Now;
            if (!CalculateurRemboursement.AnnulationPossible(depart.DateHeureDepart, maintenant))
                return ResultatAnnulationBillet.Echec("Le départ est déjà passé : annulation impossible.");

            decimal montant = CalculateurRemboursement.Calculer(billet.Montant, depart.DateHeureDepart, maintenant);
            string regle = CalculateurRemboursement.DecrireRegle(depart.DateHeureDepart, maintenant);

            RemboursementMobile remboursement;
            try
            {
                remboursement = _annulations.AnnulerBillet(billet.NumeroUnique, motif, maintenant, montant);
            }
            catch (InvalidOperationException ex)
            {
                return ResultatAnnulationBillet.Echec(ex.Message);
            }

            if (remboursement == null)
                return ResultatAnnulationBillet.Succes("Billet annulé, la place est libérée. " + regle, 0m, false);

            bool rembourse = _serviceRemboursement.Executer(remboursement);
            if (rembourse)
                return ResultatAnnulationBillet.Succes("Billet annulé et " + montant.ToString("N0") + " FCFA remboursés. " + regle, montant, false);

            return ResultatAnnulationBillet.Succes("Billet annulé, la place est libérée. Le remboursement de " + montant.ToString("N0") +
                " FCFA est en attente : il sera relancé ultérieurement. " + regle, montant, true);
        }
    }
}
