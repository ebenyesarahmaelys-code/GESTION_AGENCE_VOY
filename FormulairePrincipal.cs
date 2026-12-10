using System.Windows.Forms;
using TransGest.Interface.Billets;
using TransGest.Interface.Clients;
using TransGest.Interface.Departs;

namespace TransGest.Interface
{
    /// <summary>Menu principal de TransGest : accès aux écrans. Lancer avec Application.Run(new FormulairePrincipal()).</summary>
    public class FormulairePrincipal : Form
    {
        public FormulairePrincipal()
        {
            AideConstructionFormulaires.ConfigurerFenetre(this, "TransGest - Agence de voyage en bus", 360, 330);
            StartPosition = FormStartPosition.CenterScreen;

            var panneau = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(30, 20, 30, 20), WrapContents = false };
            panneau.Controls.Add(Entree("Clients", () => new FormulaireGestionClients()));
            panneau.Controls.Add(Entree("Départs", () => new FormulaireGestionDeparts()));
            panneau.Controls.Add(Entree("Vente de billet", () => new FormulaireVenteBillet()));
            panneau.Controls.Add(Entree("Annulation de billet", () => new FormulaireAnnulationBillet()));
            panneau.Controls.Add(Entree("Historique des ventes", () => new FormulaireHistoriqueVentes()));
            Controls.Add(panneau);
        }

        private Button Entree(string texte, System.Func<Form> creerFormulaire)
        {
            var bouton = AideConstructionFormulaires.Bouton(texte, (s, e) =>
            {
                using (Form formulaire = creerFormulaire()) formulaire.ShowDialog(this);
            });
            bouton.Width = 280;
            bouton.Height = 40;
            return bouton;
        }
    }
}
