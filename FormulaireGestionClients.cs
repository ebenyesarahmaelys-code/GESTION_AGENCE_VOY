using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TransGest.Modeles.Clients;
using TransGest.Services.Clients;

namespace TransGest.Interface.Clients
{
    /// <summary>Écran de gestion des clients : liste, recherche CNI/téléphone, ajout, modification, suppression.</summary>
    public class FormulaireGestionClients : Form
    {
        private readonly TextBox _champNom = AideConstructionFormulaires.ChampTexte(180);
        private readonly TextBox _champTelephone = AideConstructionFormulaires.ChampTexte(120);
        private readonly TextBox _champCni = AideConstructionFormulaires.ChampTexte(120);
        private readonly TextBox _champRecherche = AideConstructionFormulaires.ChampTexte(140);
        private readonly DataGridView _grille = AideConstructionFormulaires.Grille();
        private Client _clientSelectionne;

        public FormulaireGestionClients()
        {
            AideConstructionFormulaires.ConfigurerFenetre(this, "TransGest - Clients", 820, 520);

            var saisie = AideConstructionFormulaires.BandeauHorizontal();
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Nom"));
            saisie.Controls.Add(_champNom);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("Téléphone"));
            saisie.Controls.Add(_champTelephone);
            saisie.Controls.Add(AideConstructionFormulaires.Etiquette("N° CNI"));
            saisie.Controls.Add(_champCni);

            var actions = AideConstructionFormulaires.BandeauHorizontal();
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Ajouter", (s, e) => AjouterClient()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Modifier", (s, e) => ModifierClient()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Supprimer", (s, e) => SupprimerClient()));
            actions.Controls.Add(AideConstructionFormulaires.Etiquette("Recherche (CNI ou téléphone)"));
            actions.Controls.Add(_champRecherche);
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Rechercher", (s, e) => RechercherClient()));
            actions.Controls.Add(AideConstructionFormulaires.Bouton("Tout afficher", (s, e) => ChargerTousLesClients()));

            _grille.SelectionChanged += (s, e) => AfficherClientSelectionne();

            // Ordre d'ajout : Fill d'abord, puis les bandeaux Top (le dernier ajouté se place en haut).
            Controls.Add(_grille);
            Controls.Add(actions);
            Controls.Add(saisie);

            Load += (s, e) => ChargerTousLesClients();
        }

        private void ChargerTousLesClients()
        {
            try { AfficherClients(ConteneurServicesApplication.Clients.GetAll()); }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void AfficherClients(IEnumerable<Client> clients)
        {
            _grille.DataSource = new List<Client>(clients);
            if (_grille.Columns["NumeroCNI"] != null) _grille.Columns["NumeroCNI"].HeaderText = "N° CNI";
            _clientSelectionne = null;
        }

        private void AfficherClientSelectionne()
        {
            if (_grille.CurrentRow == null) return;
            _clientSelectionne = _grille.CurrentRow.DataBoundItem as Client;
            if (_clientSelectionne == null) return;
            _champNom.Text = _clientSelectionne.Nom;
            _champTelephone.Text = _clientSelectionne.Telephone;
            _champCni.Text = _clientSelectionne.NumeroCNI;
        }

        private bool LireClientSaisi(Client client)
        {
            client.Nom = _champNom.Text;
            client.Telephone = _champTelephone.Text;
            client.NumeroCNI = _champCni.Text;

            List<string> erreurs;
            if (ValidateurClient.Valider(client, out erreurs)) return true;
            AideAffichageMessages.Avertissement(string.Join(Environment.NewLine, erreurs));
            return false;
        }

        private void AjouterClient()
        {
            try
            {
                var client = new Client();
                if (!LireClientSaisi(client)) return;
                ConteneurServicesApplication.Clients.Add(client);
                ChargerTousLesClients();
                AideAffichageMessages.Info("Client ajouté.");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void ModifierClient()
        {
            if (_clientSelectionne == null) { AideAffichageMessages.Avertissement("Sélectionnez d'abord un client dans la liste."); return; }
            try
            {
                var client = new Client { Id = _clientSelectionne.Id };
                if (!LireClientSaisi(client)) return;
                ConteneurServicesApplication.Clients.Update(client);
                ChargerTousLesClients();
                AideAffichageMessages.Info("Client modifié.");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void SupprimerClient()
        {
            if (_clientSelectionne == null) { AideAffichageMessages.Avertissement("Sélectionnez d'abord un client dans la liste."); return; }
            if (!AideAffichageMessages.Confirmer("Supprimer le client « " + _clientSelectionne.Nom + " » ?")) return;
            try
            {
                ConteneurServicesApplication.Clients.Delete(_clientSelectionne.Id);
                ChargerTousLesClients();
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }

        private void RechercherClient()
        {
            string saisie = _champRecherche.Text.Trim();
            if (saisie.Length == 0) { ChargerTousLesClients(); return; }
            try
            {
                Client trouve = ConteneurServicesApplication.Clients.RechercherParCNI(saisie)
                             ?? ConteneurServicesApplication.Clients.RechercherParTelephone(saisie);
                var resultat = new List<Client>();
                if (trouve != null) resultat.Add(trouve);
                AfficherClients(resultat);
                if (trouve == null) AideAffichageMessages.Info("Aucun client trouvé.");
            }
            catch (Exception ex) { AideAffichageMessages.Erreur(ex); }
        }
    }
}
