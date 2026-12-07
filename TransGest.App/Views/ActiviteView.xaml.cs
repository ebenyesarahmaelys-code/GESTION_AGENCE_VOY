using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace TransGest.App.Views;

/// <summary>
/// >>> FONCTIONNALITE : ACTIVITÉ EN DIRECT (machines interconnectées)
/// Relit la table Activites du serveur toutes les 3 secondes : quand la caisse vend un billet
/// sur une autre machine, la ligne apparaît ici.
/// </summary>
public partial class ActiviteView : UserControl
{
    private readonly DispatcherTimer _minuteur = new() { Interval = TimeSpan.FromSeconds(3) };
    private int _dernierId;

    public ActiviteView()
    {
        InitializeComponent();
        _minuteur.Tick += (_, _) => Rafraichir();
        _minuteur.Start();
        Rafraichir();
    }

    private void Rafraichir()
    {
        try
        {
            var liste = Session.Activites.Dernieres();
            int nouveauId = liste.Count > 0 ? liste[0].Id : 0;
            if (nouveauId == _dernierId) return;          // rien de nouveau : on ne touche pas à l'écran
            _dernierId = nouveauId;
            Grille.ItemsSource = liste;
            TxtInfo.Text = $"Ce qui se passe sur toutes les machines du réseau. Dernière mise à jour : {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            TxtInfo.Text = "Serveur injoignable : " + ex.Message;
        }
    }

    private void OnFermeture(object sender, RoutedEventArgs e) => _minuteur.Stop();
}
