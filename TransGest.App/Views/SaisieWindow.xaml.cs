using System.Windows;
using System.Windows.Input;

namespace TransGest.App.Views;

/// <summary>Demande une valeur à l'utilisateur. Renvoie le texte saisi, ou null s'il annule.</summary>
public partial class SaisieWindow : Window
{
    public SaisieWindow(string titre, string libelle, string valeur)
    {
        InitializeComponent();
        Titre.Text = titre;
        Libelle.Text = libelle;
        Valeur.Text = valeur;
        Loaded += (_, _) => { Valeur.Focus(); Valeur.SelectAll(); };
    }

    public static string? Demander(string titre, string libelle, string valeur = "")
    {
        var fenetre = new SaisieWindow(titre, libelle, valeur) { Owner = Application.Current.MainWindow };
        return fenetre.ShowDialog() == true ? fenetre.Valeur.Text : null;
    }

    private void OnValider(object sender, RoutedEventArgs e) => DialogResult = true;
    private void OnAnnuler(object sender, RoutedEventArgs e) => DialogResult = false;
    private void OnTouche(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) DialogResult = true;
        if (e.Key == Key.Escape) DialogResult = false;
    }
}
