using System;
using System.Windows.Forms;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Departs;
using TransGest.Services.Billets;

namespace TransGest.Interface.Billets
{
    /// <summary>Annulation d'un billet avec estimation du remboursement, et relance des remboursements en attente.</summary>
    public class FormulaireAnnulationBillet : Form
    {
        private readonly TextBox _champNumero = AideConstructionFormulaires.ChampTexte(170);
        private readonly TextBox _champMotif = AideConstructionFormulaires.ChampTexte(380);
        private readonly Label _etiquetteBillet = AideConstructionFormulaires.Etiquette("Saisissez un numéro de billet (ex : TG-20261208-K7M2).");
        private readonly Label _etiquetteEstimation = AideConstructionFormulaires.Etiquette("");
        private Billet _billet;

        public FormulaireAnnulationBillet()
        {
            AideConstructionFormulaires.ConfigurerFenetre(this, "TransGest - Annulation de billet", 700, 240);

            var recherche = AideConstructionFormulaires.BandeauHorizontal();
            recherche.Controls.Add(AideConstructionFormulaires.Etiquette("N° de billet"));
            recherche.Controls.Add(_champNumero);
            recherche.Controls.Add(AideConstructionFormulaires.Bouton("Rechercher", (s, e) => RechercherBillet()));

            var infos = AideConstructionFormulaires.BandeauHorizontal();
            infos.Controls.Add(_etiquetteBillet);

            var estimation = AideConstructionFormulaires.BandeauHorizontal();
            estimation.Controls.Add(_etiquetteEstimation);

            var motif = AideConstructionFormulaires.BandeauHorizontal();
            motif.Controls.Add(AideConstructionFormulaires.Etiquette("Motif"));
            motif.Controls.Add(_champMotif);

            var actions = AideConstructionFormulaires.BandeauHorizontal();
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Annuler le billet", (s, e) => AnnulerBillet()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Relancer les remboursements en attente", (s, e) => RelancerRemboursements()));

            Controls.Add(actions);
            Controls.Add(motif);
            Controls.Add(estimation);
            Controls.Add(infos);
            Controls.Add(recherche);
        }

        private void RechercherBillet()
        {
            _billet = null;
            _etiquetteEstimation.Text = "";
            try
            {
                _billet = ConteneurServicesApplication.Billets.RechercherParNumeroUnique(_champNumero.Text);
                if (_billet == null) { _etiquetteBillet.Text = "Billet introuvable."; return; }

                Depart depart = ConteneurServicesApplication.Departs.GetById(_billet.DepartId);
                _etiquetteBillet.Text = "Billet " + _billet.NumeroUnique + " - place " + _billet.NumeroPlace + " - " +
                    _billet.Montant.ToString("N0") + " FCFA - " + _billet.Statut + (depart != null ? " - " + depart : "");

                if (_billet.Statut == Billet.StatutAnnule) { _etiquetteEstimation.Text = "Ce billet est déjà annulé."; return; }
                if (depart == null) return;

                DateTime maintenant = DateTime.Now;
                decimal montant = CalculateurRemboursement.Calculer(_billet.Montant, depart.DateHeureDepart, maintenant);
                _etiquetteEstimation.Text = CalculateurRemboursement.DecrireRegle(depart.DateHeureDepart, maintenant) +
                    " Remboursement estimé : " + montant.ToString("N0") + " FCFA.";
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void AnnulerBillet()
        {
            if (_billet == null) { AideAffichageMessages.Avertissement("Recherchez d'abord un billet."); return; }
            if (string.IsNullOrWhiteSpace(_champMotif.Text)) { AideAffichageMessages.Avertissement("Le motif d'annulation est obligatoire."); return; }
            if (!AideAffichageMessages.Confirmer("Annuler définitivement le billet " + _billet.NumeroUnique + " ?")) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                ResultatAnnulationBillet resultat = ConteneurServicesApplication.ServiceAnnulation.Annuler(_billet.NumeroUnique, _champMotif.Text);
                if (resultat.Reussi) AideAffichageMessages.Info(resultat.Message);
                else AideAffichageMessages.Avertissement(resultat.Message);
                RechercherBillet();
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
            finally { Cursor = Cursors.Default; }
        }

        private void RelancerRemboursements()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                int reussis = ConteneurServicesApplication.ServiceRemboursements.RelancerRemboursementsNonAboutis();
                AideAffichageMessages.Info(reussis + " remboursement(s) effectué(s).");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
            finally { Cursor = Cursors.Default; }
        }
    }
}
