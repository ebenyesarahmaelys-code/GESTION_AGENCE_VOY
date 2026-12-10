using System;
using System.Drawing;
using System.Windows.Forms;

namespace TransGest.Interface
{
    /// <summary>Petites fabriques de contrôles pour construire les formulaires en code (sans Designer).</summary>
    public static class AideConstructionFormulaires
    {
        public static Label Etiquette(string texte)
        {
            return new Label { Text = texte, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) };
        }

        public static TextBox ChampTexte(int largeur)
        {
            return new TextBox { Width = largeur, Margin = new Padding(3, 5, 3, 3) };
        }

        public static Button Bouton(string texte, EventHandler action)
        {
            var bouton = new Button { Text = texte, AutoSize = true, Margin = new Padding(3, 3, 3, 3), Padding = new Padding(6, 2, 6, 2) };
            bouton.Click += action;
            return bouton;
        }

        public static DataGridView Grille()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                RowHeadersVisible = false
            };
        }

        public static FlowLayoutPanel BandeauHorizontal()
        {
            return new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(6) };
        }

        public static void ConfigurerFenetre(Form fenetre, string titre, int largeur, int hauteur)
        {
            fenetre.Text = titre;
            fenetre.StartPosition = FormStartPosition.CenterParent;
            fenetre.ClientSize = new Size(largeur, hauteur);
        }
    }
}
