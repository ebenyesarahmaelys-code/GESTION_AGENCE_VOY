using System.Windows;

using TransGest.Data;

namespace TransGest.App.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        TxtServeur.Text = Session.DernierServeur();
        TxtLogin.Focus();
    }

    // >>> FONCTIONNALITE : CONNEXION
    private void OnConnexion(object sender, RoutedEventArgs e)
    {
        // 1) Se connecter au serveur MySQL (sur cette machine ou une autre du réseau)
        try
        {
            Session.Initialiser(new BaseDeDonnees(TxtServeur.Text));
            Session.RetenirServeur(TxtServeur.Text);
        }
        catch (Exception ex)
        {
            TxtErreur.Text = $"Impossible de joindre le serveur « {TxtServeur.Text} ». Vérifiez que WAMP est lancé et que l'adresse est bonne.\n({ex.Message})";
            return;
        }

        // 2) Vérifier l'identifiant et le mot de passe
        var employe = Session.Employes.Connecter(TxtLogin.Text, TxtMotDePasse.Password);
        if (employe == null)
        {
            TxtErreur.Text = "Identifiant ou mot de passe incorrect.";
            return;
        }
        Session.Utilisateur = employe;
        new MainWindow().Show();
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (Session.Utilisateur == null) Application.Current.Shutdown();
    }
}
