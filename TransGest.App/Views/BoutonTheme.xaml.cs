using System.Windows;
using System.Windows.Controls;

namespace TransGest.App.Views;

/// <summary>Bouton « Mode sombre / Mode clair » : il appelle GestionTheme et met à jour son texte.</summary>
public partial class BoutonTheme : UserControl
{
    public BoutonTheme()
    {
        InitializeComponent();
        MettreAJourTexte();
    }

    private void OnBasculerClick(object sender, RoutedEventArgs e)
    {
        GestionTheme.Basculer();
        MettreAJourTexte();
    }

    private void MettreAJourTexte() =>
        Bouton.Content = GestionTheme.EstSombre ? "Mode clair" : "Mode sombre";
}