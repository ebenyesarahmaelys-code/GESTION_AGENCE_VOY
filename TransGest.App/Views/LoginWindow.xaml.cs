using System.Windows;

namespace TransGest.App.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        TxtLogin.Focus();
    }

    // >>> FONCTIONNALITE : CONNEXION
    private void OnConnexion(object sender, RoutedEventArgs e)
    {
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
