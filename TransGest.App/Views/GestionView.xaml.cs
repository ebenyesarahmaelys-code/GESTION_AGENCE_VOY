using System.Windows;
using System.Windows.Controls;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>L'espace de l'administrateur (logique dans GestionViewModel). Ici : seulement le changement d'onglet.</summary>
public partial class GestionView : UserControl, IFermable
{
    private readonly GestionViewModel _vm = new();
    private CarteView? _carte;
    private CrudView? _lignes, _cars, _clients;

    public GestionView()
    {
        InitializeComponent();
        DataContext = _vm;
        _vm.ConversationAjoutee += () => DefilementConversation.ScrollToEnd();
    }

    public void Fermer()
    {
        _vm.Fermer();
        _carte?.Fermer();
        _lignes?.Fermer(); _cars?.Fermer(); _clients?.Fermer();
    }

    /// <summary>Affiche une zone de gestion si son onglet est choisi (l'écran n'est créé qu'au premier clic).</summary>
    private static void Zone(RadioButton onglet, ContentControl zone, ref CrudView? vue, Func<CrudView> creer)
    {
        bool choisi = onglet.IsChecked == true;
        if (choisi && vue == null) zone.Content = vue = creer();
        zone.Visibility = choisi ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnOnglet(object sender, RoutedEventArgs e)
    {
        if (ZoneJournal == null || ZoneCarte == null || ZoneClients == null) return;   // pendant InitializeComponent
        Zone(OngletLignes, ZoneLignes, ref _lignes, () => new CrudView(new SectionPostes(), new SectionLignes()));
        Zone(OngletCars, ZoneCars, ref _cars, () => new CrudView(new SectionCars(), new SectionChauffeurs()));
        Zone(OngletClients, ZoneClients, ref _clients, () => new CrudView(new SectionClients()));
        ZoneAssistant.Visibility = OngletAssistant.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneRapports.Visibility = OngletRapports.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZonePromos.Visibility = OngletPromos.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneComptes.Visibility = OngletComptes.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneRegles.Visibility = OngletRegles.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneJournal.Visibility = OngletJournal.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        bool carte = OngletCarte.IsChecked == true;
        if (carte && _carte == null) ZoneCarte.Content = _carte = new CarteView(ModeCarte.Reseau);
        ZoneCarte.Visibility = carte ? Visibility.Visible : Visibility.Collapsed;
    }
}
