using System.Windows;
using System.Windows.Controls;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>L'espace du caissier : onglet « Vendre » (GuichetViewModel) et onglet « Historique des ventes ».</summary>
public partial class GuichetView : UserControl, IFermable
{
    private readonly GuichetViewModel _vm = new();

    public GuichetView()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    /// <summary>Passage d'un onglet à l'autre. L'historique est relu à chaque ouverture (pour voir la dernière vente).</summary>
    private void OnOngletChange(object sender, RoutedEventArgs e)
    {
        if (ZoneVente == null || ZoneHistorique == null || ZoneReservations == null || ZoneColis == null) return;   // pendant InitializeComponent
        bool vente = OngletVendre.IsChecked == true, historique = OngletHistorique.IsChecked == true;
        ZoneVente.Visibility = vente ? Visibility.Visible : Visibility.Collapsed;
        ChoixJour.Visibility = vente ? Visibility.Visible : Visibility.Collapsed;
        ZoneHistorique.Visibility = historique ? Visibility.Visible : Visibility.Collapsed;
        ZoneReservations.Visibility = OngletReservations.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneColis.Visibility = OngletColis.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (historique) ZoneHistorique.Actualiser();
    }

    /// <summary>Appelé par MainWindow à la déconnexion : on rend les sièges verrouillés.</summary>
    public void Fermer()
    {
        _vm.Fermer();
        ZoneHistorique.Fermer();
        ZoneReservations.Fermer();
        ZoneColis.Fermer();
    }
}
