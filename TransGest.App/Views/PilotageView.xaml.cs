using System.Windows;
using System.Windows.Controls;
using TransGest.App.Services;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>L'espace du chef d'agence (logique dans PilotageViewModel) : onglets « Voyages » et « Carte des cars ».</summary>
public partial class PilotageView : UserControl, IFermable
{
    private readonly PilotageViewModel _vm = new();
    private CarteView? _carte;
    private CrudView? _flotte;

    public PilotageView()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private void OnOnglet(object sender, RoutedEventArgs e)
    {
        if (ZoneVoyages == null || ZoneCarte == null || ZoneFlotte == null || ZonePrevisions == null || ZoneSuivi == null) return;   // pendant InitializeComponent
        ZoneSuivi.Visibility = OngletSuivi.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (OngletSuivi.IsChecked == true) _vm.ChargerSuivi();
        ZonePrevisions.Visibility = OngletPrevisions.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (OngletPrevisions.IsChecked == true) _vm.ChargerPrevisions();
        bool carte = OngletCarte.IsChecked == true;
        bool flotte = OngletFlotte.IsChecked == true;
        int agence = Session.Utilisateur!.AgenceId;
        if (flotte && _flotte == null) ZoneFlotte.Content = _flotte = new CrudView(new SectionCars(agence), new SectionChauffeurs(agence));
        ZoneFlotte.Visibility = flotte ? Visibility.Visible : Visibility.Collapsed;
        // La carte n'est créée qu'au premier clic (elle a sa propre minuterie)
        if (carte && _carte == null) ZoneCarte.Content = _carte = new CarteView(ModeCarte.Agence, Session.Utilisateur!.AgenceId);
        ZoneCarte.Visibility = carte ? Visibility.Visible : Visibility.Collapsed;
        ZoneVoyages.Visibility = OngletVoyages.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
    }

    public void Fermer()
    {
        _vm.Fermer();
        _carte?.Fermer();
        _flotte?.Fermer();
    }
}
