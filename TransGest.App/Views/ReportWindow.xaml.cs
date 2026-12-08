using System.Windows;
using System.Windows.Controls;
using TransGest.Data.Depots;

namespace TransGest.App.Views;

/// <summary>Fenêtre de report : autre départ de la même ligne + choix du siège sur le plan du bus.</summary>
public partial class ReportWindow : Window
{
    private readonly ReservationGuichet _reservation;
    private DepartGuichet? _depart;
    private int? _siege;

    public ReportWindow(ReservationGuichet reservation, DepartGuichet departActuel)
    {
        InitializeComponent();
        _reservation = reservation;
        TxtTitre.Text = $"{reservation.Client} · siège {reservation.Siege:00} · {departActuel.Libelle}";
        ListeDeparts.ItemsSource = Session.Reservations.DepartsPourReport(departActuel.LigneId, departActuel.Id);
        Plan.SiegeClique += numero => { _siege = numero; Redessiner(); };
        if (ListeDeparts.Items.Count == 0) TxtMessage.Text = "Aucun autre départ en vente sur cette ligne dans les 15 prochains jours.";
    }

    private void OnDepart(object sender, SelectionChangedEventArgs e)
    {
        _depart = ListeDeparts.SelectedItem as DepartGuichet;
        _siege = null;
        Redessiner();
    }

    private void Redessiner()
    {
        if (_depart == null) { Plan.Vider(); return; }
        Plan.Afficher(_depart.Vehicule, Session.Reservations.SiegesOccupes(_depart.Id), _siege);
        TxtSiege.Text = _siege is int s ? $"SIÈGE CHOISI : {s:00}" : "CHOISISSEZ UN SIÈGE LIBRE";
    }

    private void OnReporter(object sender, RoutedEventArgs e)
    {
        if (_depart == null || _siege is not int siege) { TxtMessage.Text = "Choisissez un départ puis un siège."; return; }
        string? erreur = Session.Reservations.Reporter(_reservation.Id, _depart.Id, siege);
        if (erreur != null) { TxtMessage.Text = erreur; Redessiner(); return; }
        DialogResult = true;
    }

    private void OnAnnuler(object sender, RoutedEventArgs e) => DialogResult = false;
}
