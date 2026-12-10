using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using TransGest.Modeles.Billets;

namespace TransGest.Interface.Billets
{
    /// <summary>Historique des ventes sur une période, avec chiffre d'affaires net et détail par jour.</summary>
    public class FormulaireHistoriqueVentes : Form
    {
        private readonly DateTimePicker _debut = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110, Margin = new Padding(3, 5, 3, 3) };
        private readonly DateTimePicker _fin = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110, Margin = new Padding(3, 5, 3, 3) };
        private readonly Label _resume = AideConstructionFormulaires.Etiquette("");
        private readonly DataGridView _grilleVentes = AideConstructionFormulaires.Grille();
        private readonly DataGridView _grilleJours = AideConstructionFormulaires.Grille();

        public FormulaireHistoriqueVentes()
        {
            AideConstructionFormulaires.ConfigurerFenetre(this, "TransGest - Historique des ventes", 980, 560);

            var now = DateTime.Today;
            _debut.Value = new DateTime(now.Year, now.Month, 1);
            _fin.Value = now;

            var filtres = AideConstructionFormulaires.BandeauHorizontal();
            filtres.Controls.Add(AideConstructionFormulaires.Etiquette("Du"));
            filtres.Controls.Add(_debut);
            filtres.Controls.Add(AideConstructionFormulaires.Etiquette("au"));
            filtres.Controls.Add(_fin);
            filtres.Controls.Add(AideConstructionFormulaires.Bouton("Afficher", (s, e) => Charger()));

            var resume = AideConstructionFormulaires.BandeauHorizontal();
            resume.Controls.Add(_resume);

            _grilleJours.Dock = DockStyle.Right;
            _grilleJours.Width = 260;

            // Fill d'abord, puis Right, puis les bandeaux Top.
            Controls.Add(_grilleVentes);
            Controls.Add(_grilleJours);
            Controls.Add(resume);
            Controls.Add(filtres);

            Load += (s, e) => Charger();
        }

        private void Charger()
        {
            try
            {
                var historique = ConteneurServicesApplication.Historique;
                DateTime debut = _debut.Value.Date, fin = _fin.Value.Date;

                _grilleVentes.DataSource = historique.ListerVentes(debut, fin);
                RenommerColonnes();

                var table = new DataTable();
                table.Columns.Add("Jour", typeof(string));
                table.Columns.Add("CA net (FCFA)", typeof(string));
                foreach (KeyValuePair<DateTime, decimal> ligne in historique.CalculerChiffreAffairesParJour(debut, fin))
                    table.Rows.Add(ligne.Key.ToString("dd/MM/yyyy"), ligne.Value.ToString("N0"));
                _grilleJours.DataSource = table;

                _resume.Text = "CA net : " + historique.CalculerChiffreAffaires(debut, fin).ToString("N0") + " FCFA   |   Remboursé : " +
                    historique.CalculerMontantRembourse(debut, fin).ToString("N0") + " FCFA   |   Billets vendus : " +
                    historique.CompterBilletsVendus(debut, fin) + "   |   Billets annulés : " + historique.CompterBilletsAnnules(debut, fin);
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void RenommerColonnes()
        {
            Renommer("NumeroUnique", "N° billet");
            Renommer("NumeroPlace", "Place");
            Renommer("DateEmission", "Émis le");
            Renommer("DateAnnulation", "Annulé le");
            Renommer("MotifAnnulation", "Motif d'annulation");
            Renommer("PaiementId", "Paiement");
            Renommer("ReservationId", "Réservation");
            Renommer("ClientId", "Client");
            Renommer("DepartId", "Départ");
        }

        private void Renommer(string colonne, string titre)
        {
            if (_grilleVentes.Columns[colonne] != null) _grilleVentes.Columns[colonne].HeaderText = titre;
        }
    }
}
