using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TransGest.Modeles.Departs;
using TransGest.Services.Departs;

namespace TransGest.Interface.Departs
{
    /// <summary>Écran de gestion des départs de bus : liste, ajout, modification, suppression.</summary>
    public class FormulaireGestionDeparts : Form
    {
        private readonly TextBox _champVilleDepart = AideConstructionFormulaires.ChampTexte(120);
        private readonly TextBox _champVilleArrivee = AideConstructionFormulaires.ChampTexte(120);
        private readonly DateTimePicker _champDateHeure = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm",
            Width = 140,
            Margin = new Padding(3, 5, 3, 3)
        };
        private readonly NumericUpDown _champPrix = new NumericUpDown { Minimum = 0, Maximum = 10000000, Increment = 500, Width = 90, Margin = new Padding(3, 5, 3, 3) };
        private readonly NumericUpDown _champPlaces = new NumericUpDown { Minimum = 1, Maximum = ValidateurDepart.PlacesMaximum, Value = 50, Width = 60, Margin = new Padding(3, 5, 3, 3) };
        private readonly DataGridView _grille = AideConstructionFormulaires.Grille();
        private Depart _departSelectionne;

        public FormulaireGestionDeparts()
        {
            AideConstructionFormulaires.ConfigurerFenetre(this, "TransGest - Départs", 900, 520);

            _champDateHeure.Value = DateTime.Now.Date.AddDays(1).AddHours(8);

            var saisie = AideConstructionFormulaires.BandeauHorizontal();
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("De"));
            saisie.Controls.Add(_champVilleDepart);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Vers"));
            saisie.Controls.Add(_champVilleArrivee);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Date et heure"));
            saisie.Controls.Add(_champDateHeure);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Prix (FCFA)"));
            saisie.Controls.Add(_champPrix);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Places"));
            saisie.Controls.Add(_champPlaces);

            var actions = AideConstructionFormulaires.BandeauHorizontal();
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Ajouter", (s, e) => AjouterDepart()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Modifier", (s, e) => ModifierDepart()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Supprimer", (s, e) => SupprimerDepart()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Actualiser", (s, e) => ChargerDeparts()));

            _grille.SelectionChanged += (s, e) => AfficherDepartSelectionne();

            Controls.Add(_grille);
            Controls.Add(actions);
            Controls.Add(saisie);

            Load += (s, e) => ChargerDeparts();
        }

        private void ChargerDeparts()
        {
            try
            {
                _grille.DataSource = new List<Depart>(ConteneurServicesApplication.Departs.GetAll());
                _departSelectionne = null;
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void AfficherDepartSelectionne()
        {
            if (_grille.CurrentRow == null) return;
            _departSelectionne = _grille.CurrentRow.DataBoundItem as Depart;
            if (_departSelectionne == null) return;
            _champVilleDepart.Text = _departSelectionne.VilleDepart;
            _champVilleArrivee.Text = _departSelectionne.VilleArrivee;
            _champDateHeure.Value = _departSelectionne.DateHeureDepart;
            _champPrix.Value = Math.Min(_champPrix.Maximum, _departSelectionne.Prix);
            _champPlaces.Value = Math.Max(_champPlaces.Minimum, Math.Min(_champPlaces.Maximum, _departSelectionne.NombrePlaces));
        }

        private bool LireDepartSaisi(Depart depart, bool exigerDateFuture)
        {
            depart.VilleDepart = _champVilleDepart.Text;
            depart.VilleArrivee = _champVilleArrivee.Text;
            depart.DateHeureDepart = _champDateHeure.Value;
            depart.Prix = _champPrix.Value;
            depart.NombrePlaces = (int)_champPlaces.Value;

            List<string> erreurs;
            if (ValidateurDepart.Valider(depart, exigerDateFuture, out erreurs)) return true;
            AideAffichageMessages.Avertissement(string.Join(Environment.NewLine, erreurs));
            return false;
        }

        private void AjouterDepart()
        {
            try
            {
                var depart = new Depart();
                if (!LireDepartSaisi(depart, true)) return;
                ConteneurServicesApplication.Departs.Add(depart);
                ChargerDeparts();
                AideAffichageMessages.Info("Départ ajouté.");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void ModifierDepart()
        {
            if (_departSelectionne == null) { AideAffichageMessages.Avertissement("Sélectionnez d'abord un départ dans la liste."); return; }
            try
            {
                var depart = new Depart { Id = _departSelectionne.Id };
                // La date doit rester dans le futur seulement si l'on change la date elle-même.
                bool dateModifiee = _champDateHeure.Value != _departSelectionne.DateHeureDepart;
                if (!LireDepartSaisi(depart, dateModifiee)) return;
                ConteneurServicesApplication.Departs.Update(depart);
                ChargerDeparts();
                AideAffichageMessages.Info("Départ modifié.");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void SupprimerDepart()
        {
            if (_departSelectionne == null) { AideAffichageMessages.Avertissement("Sélectionnez d'abord un départ dans la liste."); return; }
            if (!AideAffichageMessages.Confirmer("Supprimer le départ « " + _departSelectionne + " » ?")) return;
            try
            {
                ConteneurServicesApplication.Departs.Delete(_departSelectionne.Id);
                ChargerDeparts();
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }
    }
}
