using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TransGest.Core.Modeles.Vehicules;

namespace TransGest.App.Controls;

/// <summary>
/// Le plan du bus. POLYMORPHISME : on demande au car combien de sièges il a par rangée
/// (Vehicule.SiegesParRangee vaut 4 pour un BusStandard et 3 pour un BusVip), sans tester son type.
/// </summary>
public partial class PlanBus : UserControl
{
    /// <summary>Le caissier a cliqué sur un siège libre.</summary>
    public event Action<int>? SiegeClique;

    public PlanBus() => InitializeComponent();

    public void Vider()
    {
        Sieges.Children.Clear();
        Sieges.RowDefinitions.Clear();
        Sieges.ColumnDefinitions.Clear();
        TxtCar.Text = "";
    }

    public void Afficher(Vehicule car, HashSet<int> occupes, int? choisi)
    {
        Vider();
        TxtCar.Text = $"{car.Modele} {car.Immatriculation} · {car.Classe} · {car.Capacite} places";

        int parRangee = car.SiegesParRangee;       // 4 (2+2) ou 3 (2+1)
        int gauche = 2;                            // toujours 2 sièges à gauche de l'allée
        int colonnes = parRangee + 1;              // + 1 colonne pour l'allée
        for (int col = 0; col < colonnes; col++)
            Sieges.ColumnDefinitions.Add(new ColumnDefinition { Width = col == gauche ? new GridLength(26) : GridLength.Auto });

        int numero = 1;
        for (int rangee = 0; numero <= car.Capacite; rangee++)
        {
            Sieges.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int place = 0; place < parRangee && numero <= car.Capacite; place++, numero++)
            {
                int col = place < gauche ? place : place + 1;   // on saute l'allée
                var bouton = Siege(numero, occupes.Contains(numero), numero == choisi);
                Grid.SetRow(bouton, rangee);
                Grid.SetColumn(bouton, col);
                Sieges.Children.Add(bouton);
            }
        }
    }

    private Button Siege(int numero, bool vendu, bool choisi)
    {
        var fond = choisi ? (Brush)FindResource("Ambre") : vendu ? (Brush)FindResource("Bordure") : (Brush)FindResource("Panneau2");
        var texte = choisi ? Brushes.White : vendu ? (Brush)FindResource("Discret") : (Brush)FindResource("Texte");
        var bouton = new Button
        {
            Width = 46, Height = 40, Margin = new Thickness(3),
            Cursor = vendu ? null : System.Windows.Input.Cursors.Hand,
            IsEnabled = !vendu,
            ToolTip = vendu ? $"Siège {numero} : vendu" : $"Siège {numero} : libre",
            Template = Modele(fond, texte),
            Content = numero.ToString("00")
        };
        bouton.Click += (_, _) => SiegeClique?.Invoke(numero);
        return bouton;
    }

    /// <summary>Un siège arrondi (dossier plus haut que l'assise).</summary>
    private ControlTemplate Modele(Brush fond, Brush texte)
    {
        var bord = new FrameworkElementFactory(typeof(Border));
        bord.SetValue(Border.BackgroundProperty, fond);
        bord.SetValue(Border.BorderBrushProperty, (Brush)FindResource("Bordure2"));
        bord.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        bord.SetValue(Border.CornerRadiusProperty, new CornerRadius(10, 10, 5, 5));
        var contenu = new FrameworkElementFactory(typeof(TextBlock));
        contenu.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Content") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        contenu.SetValue(TextBlock.ForegroundProperty, texte);
        contenu.SetValue(TextBlock.FontWeightProperty, FontWeights.SemiBold);
        contenu.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        contenu.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
        bord.AppendChild(contenu);
        return new ControlTemplate(typeof(Button)) { VisualTree = bord };
    }
}
