using System.Windows;
using System.Windows.Controls;
using TransGest.App.Services;
using TransGest.Data;

namespace TransGest.App.Views;

/// <summary>Une notification affichée dans la cloche.</summary>
public record NotifAffichee(int Id, string Titre, string Message, string Quand, bool NonLue);

/// <summary>
/// La cloche : elle relit les notifications à chaque changement de la base (Surveillance) et affiche le nombre de non lues.
/// À l'ouverture, ce qu'on a vu est marqué comme lu (pour ce lecteur seulement : « U5 » = employé 5, « C3 » = client 3).
/// </summary>
public partial class Cloche : UserControl
{
    private Func<List<Notification>>? _charger;
    private Func<List<Notification>>? _historique;
    private string _lecteur = "";
    private List<Notification> _notifications = new();

    public Cloche()
    {
        InitializeComponent();
        Bouton.Checked += (_, _) => Afficher();
        Unloaded += (_, _) => Session.Surveillance.DonneesModifiees -= Actualiser;
    }

    /// <summary>À appeler une fois : comment charger les notifications, et qui les lit.</summary>
    public void Configurer(Func<List<Notification>> charger, string lecteur, Func<List<Notification>>? historique = null)
    {
        _charger = charger;
        _historique = historique;
        _lecteur = lecteur;
        Session.Surveillance.DonneesModifiees -= Actualiser;
        Session.Surveillance.DonneesModifiees += Actualiser;
        Actualiser();
    }

    public void Actualiser()
    {
        if (_charger == null) return;
        _notifications = _charger();
        int nonLues = _notifications.Count(n => !n.Lue);
        Badge.Visibility = nonLues > 0 ? Visibility.Visible : Visibility.Collapsed;
        Compte.Text = nonLues > 9 ? "9+" : nonLues.ToString();
        if (Fenetre.IsOpen) Afficher();
    }

    private void Afficher()
    {
        Liste.ItemsSource = _notifications.Select(n => new NotifAffichee(n.Id, n.Titre, n.Message,
            n.Date.Date == DateTime.Today ? n.Date.ToString("HH:mm") : n.Date.ToString("dd/MM HH:mm"), !n.Lue)).ToList();
        Vide.Visibility = _notifications.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>En refermant la liste, tout ce qui a été vu devient « lu ».</summary>
    private void OnFermee(object? sender, EventArgs e)
    {
        Bouton.IsChecked = false;
        if (_notifications.Any(n => !n.Lue)) { Session.Communication.MarquerLues(_lecteur, _notifications.Select(n => n.Id)); Actualiser(); }
    }

    /// <summary>>>> HISTORIQUE DES NOTIFICATIONS : toutes les notifications reçues, avec recherche et filtre par type.</summary>
    private void OnHistorique(object sender, RoutedEventArgs e)
    {
        Bouton.IsChecked = false;
        var toutes = (_historique ?? _charger)?.Invoke() ?? new List<Notification>();
        new HistoriqueNotificationsWindow(toutes) { Owner = Window.GetWindow(this) }.ShowDialog();
        if (toutes.Any(n => !n.Lue)) { Session.Communication.MarquerLues(_lecteur, toutes.Select(n => n.Id)); Actualiser(); }
    }

    private void OnToutLu(object sender, RoutedEventArgs e)
    {
        Session.Communication.MarquerLues(_lecteur, _notifications.Select(n => n.Id));
        Actualiser();
        Afficher();
    }
}
