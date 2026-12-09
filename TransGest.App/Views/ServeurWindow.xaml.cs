using System.Windows;

namespace TransGest.App.Views;

/// <summary>Demande l'adresse du serveur MySQL (WAMP) quand celui enregistré ne répond pas.</summary>
public partial class ServeurWindow : Window
{
    public string Serveur => TxtServeur.Text.Trim();

    public ServeurWindow(string serveur, string erreur)
    {
        InitializeComponent();
        TxtServeur.Text = serveur;
        TxtErreur.Text = $"Le serveur « {serveur} » ne répond pas. Vérifiez que WAMP est lancé (icône verte) et que l'adresse est bonne.\n\nDétail : {erreur}";
        TxtServeur.Focus();
        TxtServeur.SelectAll();
    }

    private void OnValider(object sender, RoutedEventArgs e)
    {
        if (Serveur == "") return;
        DialogResult = true;
    }

    private void OnQuitter(object sender, RoutedEventArgs e) => DialogResult = false;
}
