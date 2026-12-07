using System.Windows.Controls;

namespace TransGest.App.Views;

/// <summary>Écran provisoire pour les parties pas encore faites.</summary>
public partial class BientotView : UserControl
{
    public BientotView(string titre, string description)
    {
        InitializeComponent();
        TxtTitre.Text = titre;
        TxtDescription.Text = description;
    }
}
