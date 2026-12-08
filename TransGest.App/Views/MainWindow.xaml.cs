using System.Windows;
using System.Windows.Controls;

namespace TransGest.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var u = Session.Utilisateur!;
        TxtNom.Text = u.Nom;
        TxtRole.Text = u.Role.ToString();
        TxtDate.Text = DateTime.Now.ToString("dddd d MMMM yyyy", new System.Globalization.CultureInfo("fr-FR"));
        ConstruireMenu();
    }

    // >>> FONCTIONNALITE : MENU SELON LE RÔLE
    // POLYMORPHISME : PeutFaire() et EcranAccueil sont différents pour un Caissier, un Administrateur...
    private void ConstruireMenu()
    {
        var u = Session.Utilisateur!;
        if (u.PeutFaire("vendre")) Ajouter("Guichet", () => new BientotView("Guichet", "Réservation, paiement et billet (Sarah, Ompiba)."));
        if (u.PeutFaire("planifier")) Ajouter("Départs", () => new BientotView("Départs", "Créer et clôturer les départs (Louis)."));
        if (u.PeutFaire("embarquer")) Ajouter("Embarquement", () => new BientotView("Embarquement", "Contrôle des billets (bonus)."));
        if (u.PeutFaire("statistiques")) Ajouter("Tableau de bord", () => new BientotView("Tableau de bord", "Ventes et remplissage (bonus)."));
        if (u.PeutFaire("statistiques") || u.PeutFaire("administrer")) Ajouter("Activité en direct", () => new ActiviteView());
        if (u.PeutFaire("administrer"))
        {
            Ajouter("Agences", () => new AgencesView());
            Ajouter("Lignes", () => new BientotView("Lignes", "CRUD des lignes (Tracy)."));
            Ajouter("Employés", () => new BientotView("Employés", "CRUD des employés (Tracy)."));
            Ajouter("Cars", () => new BientotView("Cars", "CRUD des cars (Louis)."));
            Ajouter("Chauffeurs", () => new BientotView("Chauffeurs", "CRUD des chauffeurs (Louis)."));
            Ajouter("Clients", () => new BientotView("Clients", "CRUD des clients (Ompiba)."));
        }
        // Écran d'accueil propre au rôle
        Ouvrir(null, u.EcranAccueil, new BientotView(u.EcranAccueil, $"Bienvenue {u.Nom}. Choisissez un menu à gauche."));
    }

    private Button? _actif;

    /// <summary>Ajoute un bouton au menu latéral. Le bouton cliqué est mis en évidence (Tag = "actif").</summary>
    private void Ajouter(string titre, Func<UserControl> ecran)
    {
        var b = new Button { Content = titre, Style = (Style)FindResource("BoutonMenu") };
        b.Click += (_, _) => Ouvrir(b, titre, ecran());
        Menu.Children.Add(b);
    }

    private void Ouvrir(Button? bouton, string titre, UserControl ecran)
    {
        if (Contenu.Content is IFermable ancien) ancien.Fermer();
        if (_actif != null) _actif.Tag = null;
        _actif = bouton;
        if (bouton != null) bouton.Tag = "actif";
        TxtTitre.Text = titre;
        Contenu.Content = ecran;
    }

    private void OnDeconnexion(object sender, RoutedEventArgs e)
    {
        Session.Utilisateur = null;
        new LoginWindow().Show();
        Close();
    }

    // Fermer la fenêtre avec la croix (sans se déconnecter) quitte l'application.
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (Session.Utilisateur != null) Application.Current.Shutdown();
    }
}

/// <summary>Un écran qui doit libérer quelque chose quand on le quitte (minuteur, abonnement…).</summary>
public interface IFermable
{
    void Fermer();
}
