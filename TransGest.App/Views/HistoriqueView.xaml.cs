using System.Windows.Controls;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>L'historique des ventes (logique dans HistoriqueViewModel).</summary>
public partial class HistoriqueView : UserControl
{
    private readonly HistoriqueViewModel _vm = new();

    public HistoriqueView()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    /// <summary>Relit la base (appelé quand on ouvre l'onglet, pour voir les ventes qui viennent d'être faites).</summary>
    public void Actualiser() => _vm.Actualiser();

    public void Fermer() => _vm.Fermer();

    /// <summary>Ouvre la fenêtre de report pour ce billet.</summary>
    private void OnReporterClick(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is not System.Windows.FrameworkElement { Tag: VenteItem v }) return;
        var fenetre = new ReportWindow(v.Vente) { Owner = System.Windows.Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true) _vm.ApresReport(fenetre.Resultat);
    }
}
