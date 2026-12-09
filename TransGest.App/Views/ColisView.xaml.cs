using System.Windows.Controls;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>Onglet « Colis » du caissier (logique dans ColisViewModel).</summary>
public partial class ColisView : UserControl
{
    private readonly ColisViewModel _vm = new();

    public ColisView()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    public void Fermer() => _vm.Fermer();
}
