using System.Windows;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;

namespace TransGest.App.Views;

/// <summary>
/// La fenêtre principale : elle affiche l'espace qui correspond au RÔLE ACTIF de la session.
/// Caissier → Guichet (vendre + historique). Chef d'agence → Pilotage (programmer les voyages). Les autres arrivent ensuite.
/// </summary>
public partial class MainWindow : Window
{
    private readonly DispatcherTimer _horloge = new() { Interval = TimeSpan.FromSeconds(1) };
    private bool _deconnexion;

    public MainWindow()
    {
        InitializeComponent();
        var u = Session.Utilisateur!;
        Utilisateur.Text = $"{u.Nom} · {Session.NomRole(Session.RoleActif)}";
        Agence.Text = u.Agence?.Nom ?? "";
        Title = $"TransGest — {Session.NomRole(Session.RoleActif)}";

        _horloge.Tick += (_, _) => Horloge.Text = DateTime.Now.ToString("HH:mm:ss");
        _horloge.Start();
        Horloge.Text = DateTime.Now.ToString("HH:mm:ss");

        // Chaque rôle a SON espace (contrôle d'accès : le rôle vient de la session, pas d'un choix libre)
        (TitreEspace.Text, Espace.Content) = Session.RoleActif switch
        {
            Role.Caissier => ("Guichet", (object)new GuichetView()),
            Role.ChefAgence => ("Pilotage · Voyages", new PilotageView()),
            Role.Controleur => ("Embarquement", new EmbarquementView()),
            _ => ("Administration", new GestionView())
        };

        // La cloche : notifications du rôle et de l'agence de l'employé
        Notifications.Configurer(() => Session.Communication.PourEmploye(u, Session.RoleActif), $"U{u.Id}",
            () => Session.Communication.PourEmploye(u, Session.RoleActif, 2000));
        // Les promotions en cours s'affichent à la caisse et chez le chef d'agence
        if (Session.RoleActif is Role.Caissier or Role.ChefAgence)
        {
            AfficherPromos();
            Session.Surveillance.DonneesModifiees += AfficherPromos;
        }

        Closing += (_, _) =>
        {
            Session.Surveillance.DonneesModifiees -= AfficherPromos;
            _horloge.Stop();
            (Espace.Content as IFermable)?.Fermer();   // ex. le guichet libère ses sièges verrouillés
            Session.Fermer();
        };
        Closed += (_, _) => { if (!_deconnexion) Application.Current.Shutdown(); };
    }

    private void AfficherPromos()
    {
        var promos = Session.Communication.PromotionsEnCours(DateTime.Now);
        BandeauPromo.Visibility = promos.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        TextePromo.Text = string.Join("     ·     ", promos.Select(p => $"{p.Libelle} : {p.Resume}"));
    }

    private void OnDeconnexionClick(object sender, RoutedEventArgs e)
    {
        _deconnexion = true;
        new LoginWindow().Show();
        Close();
    }
}

/// <summary>Un espace qui doit faire du ménage quand on le quitte.</summary>
public interface IFermable
{
    void Fermer();
}
