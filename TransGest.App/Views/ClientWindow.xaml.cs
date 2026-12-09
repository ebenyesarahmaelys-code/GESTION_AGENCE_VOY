using System.Windows;
using System.Windows.Input;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>
/// La fenêtre de l'espace voyageur (logique dans ClientViewModel).
/// Le code-behind ne fait que passer les mots de passe (un PasswordBox ne se « binde » pas, par sécurité)
/// et changer d'onglet.
/// </summary>
public partial class ClientWindow : Window
{
    private readonly ClientViewModel _vm = new();
    private readonly System.Windows.Threading.DispatcherTimer _traduction = new() { Interval = TimeSpan.FromMilliseconds(700) };
    private int _clocheClient;
    private bool _changementLangue;

    /// <summary>FR / EN : les deux sélecteurs (page de connexion et barre du haut) restent d'accord.</summary>
    private void OnLangue(object sender, RoutedEventArgs e)
    {
        if (_changementLangue || FrConnexion == null || EnConnexion == null || FrEspace == null || EnEspace == null) return;
        bool anglais = sender == EnConnexion || sender == EnEspace;
        _changementLangue = true;
        (anglais ? EnConnexion : FrConnexion).IsChecked = true;
        (anglais ? EnEspace : FrEspace).IsChecked = true;
        _changementLangue = false;
        Services.Langue.Choisir(anglais);
        Title = anglais ? "TransGest — Traveller area" : "TransGest — Espace voyageur";
        _vm.LangueChangee();
        Services.Langue.Traduire(this);
    }
    private CarteView? _carte;
    private int _carteClient;

    public ClientWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Closed += (_, _) =>
        {
            _traduction.Stop();
            _carte?.Fermer();
            _vm.Fermer();              // on rend les sièges gardés et on déconnecte le voyageur
            Services.Langue.Choisir(false);
        };
        // Après connexion : la cloche du client
        _vm.PropertyChanged += (_, e) =>
        {
            if ((e.PropertyName is null or nameof(ClientViewModel.Connecte)) && Services.Session.Client is { } c && _clocheClient != c.Id)
            {
                _clocheClient = c.Id;
                Notifications.Configurer(() => Services.Session.Communication.PourClient(c.Id), $"C{c.Id}",
                    () => Services.Session.Communication.PourClient(c.Id, 2000));
            }
        };
        // En anglais, on retraduit régulièrement (les listes créent de nouveaux éléments)
        _traduction.Tick += (_, _) => { if (Services.Langue.Anglais) Services.Langue.Traduire(this); };
        _traduction.Start();
        // Le VM demande de changer d'onglet (ex. clic sur une destination → « Réserver »)
        _vm.DemandeOnglet += onglet =>
        {
            if (onglet == "Reserver") OngletReserver.IsChecked = true;
            if (onglet == "Carte") OngletCarte.IsChecked = true;
        };
    }

    private void OnConnexionClick(object sender, RoutedEventArgs e)
    {
        _vm.ConnexionCommand.Execute(MotDePasseConnexion.Password);
        MotDePasseConnexion.Clear();
    }

    // >>> FONCTIONNALITE : MOT DE PASSE OUBLIÉ (code par e-mail)
    private void OnMotDePasseOublie(object sender, RoutedEventArgs e)
    {
        var fenetre = new MotDePasseOublieWindow(_vm.Telephone) { Owner = this };
        if (fenetre.ShowDialog() == true) _vm.Telephone = fenetre.TelephoneChange;
        MotDePasseConnexion.Focus();
    }

    private void OnConnexionKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OnConnexionClick(sender, e);
    }

    private void OnInscriptionClick(object sender, RoutedEventArgs e)
    {
        _vm.InscriptionCommand.Execute(MotDePasseInscription.Password);
        MotDePasseInscription.Clear();
    }

    /// <summary>Page de connexion : la ville cliquée s'affiche sur le panneau du car.</summary>
    private void OnVilleClick(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button { Content: string ville }) PanneauVille.Text = ville.ToUpperInvariant();
    }

    private void OnToutVoir(object sender, RoutedEventArgs e) => OngletVoyages.IsChecked = true;

    private void OnOnglet(object sender, RoutedEventArgs e)
    {
        if (ZoneFidelite == null) return;   // pendant InitializeComponent
        ZoneAccueil.Visibility = OngletAccueil.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneReserver.Visibility = OngletReserver.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneVoyages.Visibility = OngletVoyages.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ZoneFidelite.Visibility = OngletFidelite.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (OngletReserver.IsChecked != true) _vm.Rafraichir();

        // La carte du client : recréée si un autre voyageur s'est connecté entre-temps
        bool carte = OngletCarte.IsChecked == true;
        int client = Services.Session.Client?.Id ?? 0;
        if (carte && (_carte == null || _carteClient != client))
        {
            _carte?.Fermer();
            ZoneCarte.Content = _carte = new CarteView(ModeCarte.Client, client);
            _carteClient = client;
        }
        ZoneCarte.Visibility = carte ? Visibility.Visible : Visibility.Collapsed;
    }
}
