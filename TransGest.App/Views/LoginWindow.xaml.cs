using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using TransGest.App.Services;

namespace TransGest.App.Views;

/// <summary>
/// Connexion des employés (style « Pro clair »). Un employé = UN rôle, donné par l'administrateur :
/// après le mot de passe, il arrive directement dans l'espace de son rôle.
/// À gauche : la date, une horloge, les prochains départs du jour (vraies données) et un car qui fait le trajet.
/// </summary>
public partial class LoginWindow : Window
{
    private bool _connecte;
    private readonly DispatcherTimer _horloge = new() { Interval = TimeSpan.FromSeconds(1) };
    private static readonly CultureInfo Fr = new("fr-FR");

    /// <summary>Une ligne du tableau « Prochains départs ».</summary>
    public record LigneDepart(string Lettre, string Heure, string Ligne, double Largeur, Brush Couleur, string Restantes);

    public LoginWindow()
    {
        InitializeComponent();

        DateDuJour.Text = DateTime.Now.ToString("dddd d MMMM yyyy", Fr);
        Horloge.Text = DateTime.Now.ToString("HH:mm:ss");
        _horloge.Tick += (_, _) => Horloge.Text = DateTime.Now.ToString("HH:mm:ss");
        _horloge.Start();

        ChargerDeparts();

        Loaded += (_, _) => Login.Focus();
        Closed += (_, _) =>
        {
            _horloge.Stop();
            if (!_connecte) Application.Current.Shutdown(); // fermer la connexion sans se connecter = quitter
        };
    }

    /// <summary>Les 4 prochains départs du jour, tous postes confondus, avec les places restantes.</summary>
    private void ChargerDeparts()
    {
        var maintenant = DateTime.Now;
        var departs = Session.Admin.Agences()
            .SelectMany(a => Session.Departs.DuJour(a.Id, DateTime.Today))
            .Where(d => d.DateHeure >= maintenant.AddMinutes(-30))
            .OrderBy(d => d.DateHeure)
            .ToList();

        var bleu = (Brush)FindResource("Ambre");
        var orange = (Brush)FindResource("Orange");
        var lignes = departs.Take(4).Select(d =>
        {
            int restantes = Math.Max(0, d.Capacite - d.PlacesOccupees);
            return new LigneDepart(d.Lettre, d.DateHeure.ToString("HH:mm"),
                d.Ligne == null ? "" : $"{d.Ligne.Origine} → {d.Ligne.Destination}",
                90.0 * Math.Min(100, d.TauxRemplissage) / 100, d.TauxRemplissage >= 85 ? orange : bleu,
                restantes + (restantes > 1 ? " places" : " place"));
        }).ToList();

        ListeDeparts.ItemsSource = lignes;
        AucunDepart.Visibility = lignes.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        int total = departs.Sum(d => Math.Max(0, d.Capacite - d.PlacesOccupees));
        ResumeDeparts.Text = departs.Count == 0 ? "" : $"{departs.Count} départ{(departs.Count > 1 ? "s" : "")} · {total} places restantes";
    }

    /// <summary>Dès qu'on retape, on efface les erreurs et le cadre rouge.</summary>
    private void OnSaisie(object sender, RoutedEventArgs e)
    {
        Erreur(ErreurLogin, null, Login);
        Erreur(ErreurMotDePasse, null, MotDePasse, MotDePasseVisible);
    }

    /// <summary>Affiche (ou efface si message = null) l'erreur sous un champ et colore son cadre.</summary>
    private void Erreur(TextBlock zone, string? message, params Control[] champs)
    {
        zone.Text = message ?? "";
        zone.Visibility = message == null ? Visibility.Collapsed : Visibility.Visible;
        foreach (var c in champs)
        {
            c.BorderBrush = (Brush)FindResource(message == null ? "Bordure" : "Rouge");
            c.Background = (Brush)FindResource(message == null ? "Blanc" : "RougeDoux");
        }
    }

    /// <summary>Avertit si la touche Majuscules est activée pendant la saisie du mot de passe.</summary>
    private void OnTouche(object sender, KeyEventArgs e) =>
        AlerteMajuscules.Visibility = Keyboard.IsKeyToggled(Key.CapsLock) ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>L'œil : on bascule entre le PasswordBox (masqué) et un TextBox (en clair).</summary>
    private void OnOeilClick(object sender, RoutedEventArgs e)
    {
        bool afficher = MotDePasseVisible.Visibility != Visibility.Visible;
        if (afficher)
        {
            MotDePasseVisible.Text = MotDePasse.Password;
            MotDePasseVisible.Visibility = Visibility.Visible;
            MotDePasse.Visibility = Visibility.Collapsed;
            MotDePasseVisible.Focus();
            MotDePasseVisible.CaretIndex = MotDePasseVisible.Text.Length;
        }
        else
        {
            MotDePasse.Password = MotDePasseVisible.Text;
            MotDePasse.Visibility = Visibility.Visible;
            MotDePasseVisible.Visibility = Visibility.Collapsed;
            MotDePasse.Focus();
        }
        BoutonOeil.ToolTip = afficher ? "Masquer le mot de passe" : "Afficher le mot de passe";
    }

    private string MotDePasseSaisi => MotDePasseVisible.Visibility == Visibility.Visible ? MotDePasseVisible.Text : MotDePasse.Password;

    private void OnMotDePasseKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OnConnexionClick(sender, e);
    }

    private void OnConnexionClick(object sender, RoutedEventArgs e) => Connecter(Login.Text, MotDePasseSaisi);

    /// <summary>Ouvre l'espace voyageur ; quand il se ferme, on revient à cette fenêtre.</summary>
    private void OnEspaceClientClick(object sender, RoutedEventArgs e)
    {
        var espace = new ClientWindow();
        espace.Closed += (_, _) => Show();
        Hide();
        espace.Show();
    }

    private void Connecter(string login, string motDePasse)
    {
        bool manque = false;
        if (string.IsNullOrWhiteSpace(login)) { Erreur(ErreurLogin, "Entrez votre identifiant.", Login); manque = true; }
        if (string.IsNullOrEmpty(motDePasse)) { Erreur(ErreurMotDePasse, "Entrez votre mot de passe.", MotDePasse, MotDePasseVisible); manque = true; }
        if (manque) return;

        var u = Session.Utilisateurs.Connecter(login, motDePasse);
        if (u == null)
        {
            MotDePasse.Clear();
            MotDePasseVisible.Clear();
            Erreur(ErreurMotDePasse, "Identifiant ou mot de passe incorrect, ou compte désactivé.", MotDePasse, MotDePasseVisible);
            return;
        }
        if (u.Roles.Count == 0)
        {
            Erreur(ErreurMotDePasse, "Aucun rôle n'est attribué à ce compte. Contactez l'administrateur.", MotDePasse, MotDePasseVisible);
            return;
        }

        // Un employé = un rôle : il arrive directement dans son espace
        Session.Ouvrir(u, u.Roles[0]);
        _connecte = true;
        new MainWindow().Show();
        Close();
    }
}
