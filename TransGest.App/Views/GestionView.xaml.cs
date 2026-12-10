using System.Windows;
using System.Windows.Controls;
using TransGest.App.Services;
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
        EmailExpediteur.Text = Courriel.AdresseExpediteur;
        EmailAdministration.Text = Courriel.AdresseAdministration == Courriel.AdresseExpediteur ? "" : Courriel.AdresseAdministration;
        if (!Courriel.EstConfigure) EmailCodeAide.Text = "Donné par Google : Compte > Sécurité > Mots de passe des applications.";
    }

    /// <summary>>>> ENVOI DES E-MAILS : enregistre le compte Gmail de ce poste puis s'envoie un e-mail de test.</summary>
    private async void OnTesterEmail(object sender, RoutedEventArgs e)
    {
        string? erreur = Courriel.Enregistrer(EmailExpediteur.Text, EmailCode.Password, EmailAdministration.Text);
        if (erreur != null) { Resultat(erreur, false); return; }
        EmailCode.Clear();
        EmailCodeAide.Text = "Laissez vide pour garder celui qui est enregistré.";
        Resultat("Réglage enregistré. Envoi de l'e-mail de test…", true);
        string destinataire = Courriel.AdresseAdministration;
        erreur = await Courriel.EnvoyerAsync(destinataire, "TransGest · E-mail de test",
            $"Bonjour,\n\nL'envoi des e-mails de TransGest fonctionne sur ce poste ({Environment.MachineName}).\n\nTransGest", signaler: false);
        Resultat(erreur == null ? $"E-mail de test envoyé à {destinataire}. Regardez la boîte de réception (ou les spams)." : erreur, erreur == null);
    }

    private void Resultat(string texte, bool ok)
    {
        EmailResultat.Text = texte;
        EmailResultat.Foreground = (System.Windows.Media.Brush)FindResource(ok ? "Vert" : "Rouge");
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
        Zone(OngletLignes, ZoneLignes, ref _lignes, () => new CrudView(new SectionLignes(), new SectionPostes()));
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
