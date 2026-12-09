using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using TransGest.App.ViewModels;

namespace TransGest.App.Views;

/// <summary>L'écran Embarquement (logique dans EmbarquementViewModel).</summary>
public partial class EmbarquementView : UserControl, IFermable
{
    private readonly EmbarquementViewModel _vm = new();

    public EmbarquementView()
    {
        InitializeComponent();
        DataContext = _vm;
        Loaded += (_, _) => Scan.Focus();
    }

    /// <summary>Après chaque clic, le curseur revient dans la zone de scan (la douchette peut enchaîner).</summary>
    private void OnRefocus(object sender, RoutedEventArgs e) =>
        Dispatcher.InvokeAsync(() => Scan.Focus(), DispatcherPriority.Input);

    /// <summary>Embarquement des passagers ou chargement des colis (la colonne du milieu change).</summary>
    private void OnOnglet(object sender, RoutedEventArgs e)
    {
        if (ZoneScan == null || ZoneColis == null) return;   // pendant InitializeComponent
        bool colis = OngletColis.IsChecked == true;
        ZoneColis.Visibility = colis ? Visibility.Visible : Visibility.Collapsed;
        ZoneScan.Visibility = colis ? Visibility.Collapsed : Visibility.Visible;
    }

    public void Fermer() => _vm.Fermer();
}
