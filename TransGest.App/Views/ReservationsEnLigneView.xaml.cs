using System.Windows.Controls;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>Onglet « Réservations en ligne » du guichet (logique dans ReservationsEnLigneViewModel).</summary>
public partial class ReservationsEnLigneView : UserControl
{
    private readonly ReservationsEnLigneViewModel _vm = new();

    public ReservationsEnLigneView()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    public void Fermer() => _vm.Fermer();
}
