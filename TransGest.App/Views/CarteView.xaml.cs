using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;

namespace TransGest.App.Views;

/// <summary>Qui regarde la carte : le chef (les cars de son agence), l'admin (tout le réseau), un client (ses cars).</summary>
public enum ModeCarte { Agence, Reseau, Client }

/// <summary>Une ligne de la liste à droite de la carte (un clic la sélectionne sur la carte).</summary>
public record CarListe(int DepartId, string Titre, string Detail, string Etat, double Pourcentage, Brush Couleur);

/// <summary>
/// La carte des cars, INTERACTIVE : molette pour zoomer (vers la souris), glisser pour se déplacer, clic sur un car
/// ou une ville pour sa fiche (trajet, prochaine étape, chauffeur, passagers / départs et arrivées du jour).
/// Le fond (mer, fleuve, régions, routes, villes) est dessiné une fois ; les cars sont redessinés chaque seconde.
/// Les positions sont SIMULÉES d'après l'horaire (classe Carte) : il n'y a pas de GPS dans les cars.
/// </summary>
public partial class CarteView : UserControl, IFermable
{
    private readonly ModeCarte _mode;
    private readonly int _id;   // l'agence (mode Agence) ou le client (mode Client)
    private readonly DispatcherTimer _minuterie = new() { Interval = TimeSpan.FromSeconds(1) };
    private List<Depart> _voyages = new();
    private List<PositionCar> _positions = new();
    private DateTime _dernierChargement;
    private bool _pret;
    private int? _carChoisi;
    private string? _villeChoisie;

    public CarteView(ModeCarte mode, int id = 0)
    {
        InitializeComponent();
        _mode = mode;
        _id = id;
        Titre.Text = mode switch
        {
            ModeCarte.Client => "SUIVRE MON CAR",
            ModeCarte.Agence => "CARTE DES CARS DE L'AGENCE",
            _ => "CARTE DU RÉSEAU"
        };
        if (mode != ModeCarte.Client) { LegendeClient.Visibility = Visibility.Collapsed; LegendeClientTexte.Visibility = Visibility.Collapsed; }

        if (mode != ModeCarte.Client) BoutonLignes.Content = "Zone des lignes";
        else BoutonLignes.Content = "Mon trajet";
        DessinerFond();
        Charger();
        Dessiner();
        _minuterie.Tick += (_, _) =>
        {
            if ((DateTime.Now - _dernierChargement).TotalSeconds > 30) Charger();
            Dessiner();
        };
        _minuterie.Start();
        Session.Surveillance.DonneesModifiees += Recharger;
        _pret = true;
    }

    private void Recharger() { Charger(); Dessiner(); }

    private void Charger()
    {
        var maintenant = DateTime.Now;
        // Les cars partis : un voyage parti il y a jusqu'à 2 jours peut encore attendre la confirmation d'arrivée
        DateTime du = maintenant.AddDays(-2), au = maintenant.AddHours(1);
        _voyages = _mode switch
        {
            ModeCarte.Client => Session.Departs.DuClient(_id, du, au),
            ModeCarte.Agence => Session.Departs.Periode(du, au, _id),
            _ => Session.Departs.Periode(du, au)
        };
        _dernierChargement = maintenant;
    }

    // ==================================================================
    // Zoom et déplacement
    // ==================================================================

    private Point? _appui;
    private Point _decalageDepart;

    /// <summary>Position de la souris dans la vue (le cadre entier).</summary>
    private Point PointCarte(MouseEventArgs e) => e.GetPosition(Vue);

    /// <summary>L'échelle « tout le Cameroun » : la carte entière tient dans le cadre (recalculée si la fenêtre change de taille).</summary>
    private double _base = 1;
    /// <summary>Le zoom par rapport à « tout le Cameroun » (1 = tout le pays, 8 = au plus près).</summary>
    private double ZoomRelatif => Zoom.ScaleX / _base;
    private Point Centre => new(Vue.ActualWidth / 2, Vue.ActualHeight / 2);

    private void OnTailleVue(object sender, SizeChangedEventArgs e)
    {
        if (Vue.ActualWidth < 10 || Vue.ActualHeight < 10) return;
        double relatif = ZoomRelatif;
        _base = Math.Min(Vue.ActualWidth / Carte.Largeur, Vue.ActualHeight / Carte.Hauteur);
        if (relatif <= 1.0001) Ajuster();
        else { Zoom.ScaleX = Zoom.ScaleY = _base * relatif; Borner(); }
        DessinerFond();
        Dessiner();
    }

    /// <summary>Tout le Cameroun, centré dans le cadre.</summary>
    private void Ajuster()
    {
        Zoom.ScaleX = Zoom.ScaleY = _base;
        Decalage.X = (Vue.ActualWidth - Carte.Largeur * _base) / 2;
        Decalage.Y = (Vue.ActualHeight - Carte.Hauteur * _base) / 2;
    }

    private void OnMolette(object sender, MouseWheelEventArgs e) => Zoomer(e.Delta > 0 ? 1.2 : 1 / 1.2, PointCarte(e));
    private void OnPlus(object sender, RoutedEventArgs e) => Zoomer(1.3, Centre);
    private void OnMoins(object sender, RoutedEventArgs e) => Zoomer(1 / 1.3, Centre);
    private void OnRecentrer(object sender, RoutedEventArgs e) { Ajuster(); DessinerFond(); Dessiner(); }

    /// <summary>Zoom sur le triangle Douala – Yaoundé – Bafoussam (là où roulent les lignes).</summary>
    private void OnZoneLignes(object sender, RoutedEventArgs e)
    {
        var cible = Carte.Projeter(4.55, 10.6);
        double s = _base * 4;
        Zoom.ScaleX = Zoom.ScaleY = s;
        Decalage.X = Centre.X - cible.X * s;
        Decalage.Y = Centre.Y - cible.Y * s;
        Borner();
        DessinerFond();
        Dessiner();
    }

    /// <summary>Zoom vers un point : ce qui est sous la souris reste sous la souris.</summary>
    private void Zoomer(double facteur, Point vers)
    {
        double ancien = Zoom.ScaleX, nouveau = Math.Clamp(ancien * facteur, _base, _base * 8);
        if (Math.Abs(nouveau - ancien) < 0.0001) return;
        double mx = (vers.X - Decalage.X) / ancien, my = (vers.Y - Decalage.Y) / ancien;
        Zoom.ScaleX = Zoom.ScaleY = nouveau;
        Decalage.X = vers.X - mx * nouveau;
        Decalage.Y = vers.Y - my * nouveau;
        Borner();
        DessinerFond();   // les noms gardent leur taille à l'écran, et les petites villes apparaissent quand on zoome
        Dessiner();
    }

    /// <summary>On ne sort pas de la carte : si elle est plus petite que le cadre, elle reste centrée ; sinon elle couvre le cadre.</summary>
    private void Borner()
    {
        double s = Zoom.ScaleX, l = Carte.Largeur * s, h = Carte.Hauteur * s, W = Vue.ActualWidth, H = Vue.ActualHeight;
        Decalage.X = l <= W ? (W - l) / 2 : Math.Clamp(Decalage.X, W - l, 0);
        Decalage.Y = h <= H ? (H - h) / 2 : Math.Clamp(Decalage.Y, H - h, 0);
    }

    private void OnAppui(object sender, MouseButtonEventArgs e)
    {
        _appui = PointCarte(e);
        _decalageDepart = new Point(Decalage.X, Decalage.Y);
        Cadre.CaptureMouse();
    }

    private void OnDeplacement(object sender, MouseEventArgs e)
    {
        if (_appui is not Point depart || e.LeftButton != MouseButtonState.Pressed) return;
        var p = PointCarte(e);
        Decalage.X = _decalageDepart.X + (p.X - depart.X);
        Decalage.Y = _decalageDepart.Y + (p.Y - depart.Y);
        Borner();
    }

    private void OnRelache(object sender, MouseButtonEventArgs e)
    {
        _appui = null;
        Cadre.ReleaseMouseCapture();
    }

    // ==================================================================
    // Le fond : mer, fleuve, régions, routes, villes
    // ==================================================================

    private void DessinerFond()
    {
        Fond.Children.Clear();
        double k = 1 / Zoom.ScaleX;   // les textes et les traits gardent la même taille à l'écran quand on zoome
        bool detail = ZoomRelatif >= 1.6;
        Brush B(byte r, byte g, byte b, byte a = 255) => new SolidColorBrush(Color.FromArgb(a, r, g, b));
        var discret = (Brush)FindResource("Discret");

        // Les pays voisins (vert très pâle) et la mer
        var ocean = new Polygon { Fill = B(0xCF, 0xE3, 0xF1) };
        foreach (var p in Carte.Ocean()) ocean.Points.Add(p);
        Fond.Children.Add(ocean);
        foreach (var (nom, p) in Carte.Voisins()) Texte(Fond, nom, p, 10 * k, B(0x8E, 0x9A, 0x86), centre: true);
        Texte(Fond, "Golfe de Guinée", Carte.Projeter(3.0, 8.6), 10 * k, B(0x5F, 0x8E, 0xB5), italique: true, centre: true);

        // Le Cameroun : du sahel (nord, beige) à la forêt (sud, vert)
        var pays = new Polygon { Stroke = B(0x6B, 0x72, 0x80), StrokeThickness = 1.6 * k, StrokeLineJoin = PenLineJoin.Round };
        pays.Fill = new LinearGradientBrush(new GradientStopCollection
        {
            new(Color.FromRgb(0xF1, 0xE4, 0xC3), 0), new(Color.FromRgb(0xE9, 0xE2, 0xBE), 0.3), new(Color.FromRgb(0xDC, 0xE3, 0xBC), 0.5),
            new(Color.FromRgb(0xC6, 0xDD, 0xB0), 0.68), new(Color.FromRgb(0xAF, 0xD2, 0x9E), 0.82), new(Color.FromRgb(0x9F, 0xC9, 0x8F), 1)
        }, 90);
        foreach (var p in Carte.Frontiere()) pays.Points.Add(p);
        Fond.Children.Add(pays);

        // Les limites des régions, puis leurs noms
        foreach (var limite in Carte.LimitesRegions())
        {
            var l = new Polyline { Stroke = B(0x9A, 0x8F, 0x78), StrokeThickness = 1 * k, StrokeDashArray = new DoubleCollection { 5, 3 } };
            foreach (var p in limite) l.Points.Add(p);
            Fond.Children.Add(l);
        }
        // (les limites sortent un peu du pays : on les cache sous un contour qui ne laisse voir que l'intérieur)
        var geometrie = new PathGeometry(new[] { new PathFigure(Carte.Frontiere()[0], Carte.Frontiere().Skip(1).Select(p => (PathSegment)new LineSegment(p, false)), true) });
        foreach (UIElement el in Fond.Children.OfType<Polyline>().ToList()) el.Clip = geometrie;
        foreach (var (nom, p) in Carte.Regions()) Texte(Fond, nom, p, 9 * k, B(0x7C, 0x74, 0x62, 0xC0), gras: true, centre: true);

        // Les parcs, le relief, les lacs et les fleuves
        foreach (var (nom, c, rx, ry) in Carte.Parcs())
        {
            var parc = new Ellipse { Width = rx * 2, Height = ry * 2, Fill = B(0x9C, 0xC4, 0x8F, 0xC0), Stroke = B(0x4F, 0x7A, 0x43), StrokeThickness = 0.8 * k, IsHitTestVisible = false };
            Canvas.SetLeft(parc, c.X - rx); Canvas.SetTop(parc, c.Y - ry);
            Fond.Children.Add(parc);
            if (detail) Texte(Fond, nom, new Point(c.X, c.Y + ry + 2), 8 * k, B(0x3F, 0x66, 0x36), italique: true, centre: true);
        }
        foreach (var (nom, p) in Carte.Relief()) Texte(Fond, nom, p, 8.5 * k, B(0x7A, 0x6A, 0x52), italique: true, centre: true);
        var m = Carte.MontCameroun;
        var mont = new Polygon { Fill = B(0x8B, 0x7A, 0x63) };
        mont.Points.Add(new Point(m.X - 6 * k, m.Y + 4 * k)); mont.Points.Add(new Point(m.X, m.Y - 7 * k)); mont.Points.Add(new Point(m.X + 6 * k, m.Y + 4 * k));
        Fond.Children.Add(mont);
        foreach (var (nom, c, rx, ry) in Carte.Lacs())
        {
            var lac = new Ellipse { Width = rx * 2, Height = ry * 2, Fill = B(0xA9, 0xCF, 0xE8), IsHitTestVisible = false };
            Canvas.SetLeft(lac, c.X - rx); Canvas.SetTop(lac, c.Y - ry);
            Fond.Children.Add(lac);
            if (detail || nom == "Lac Tchad") Texte(Fond, nom, new Point(c.X, c.Y + ry + 1), 8 * k, B(0x4F, 0x7A, 0xA3), italique: true, centre: true);
        }
        foreach (var (nom, trace) in Carte.Fleuves())
        {
            var f = new Polyline { Stroke = B(0x7D, 0xB3, 0xD8), StrokeThickness = 2 * k, StrokeLineJoin = PenLineJoin.Round };
            foreach (var p in trace) f.Points.Add(p);
            Fond.Children.Add(f);
            if (detail) Texte(Fond, nom, trace[trace.Length / 2], 8 * k, B(0x4F, 0x7A, 0xA3), italique: true);
        }

        // Les routes : d'abord les autres routes du pays (beige), puis les lignes TransGest (bleu)
        foreach (var route in Carte.AutresRoutes())
        {
            var r = new Polyline { Stroke = B(0xC9, 0xB8, 0x9A), StrokeThickness = 1.6 * k, StrokeLineJoin = PenLineJoin.Round };
            foreach (var p in route) r.Points.Add(p);
            Fond.Children.Add(r);
        }
        var dejaTracees = new HashSet<string>();
        foreach (var l in Session.Planning.Lignes())
        {
            string cle = string.Join("|", new[] { Carte.Cle(l.Origine), Carte.Cle(l.Destination) }.OrderBy(v => v));
            if (!dejaTracees.Add(cle)) continue;
            var route = new Polyline { Stroke = (Brush)FindResource("Ambre"), StrokeThickness = 3 * k, StrokeLineJoin = PenLineJoin.Round, Opacity = 0.85,
                                       StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            foreach (var p in Carte.Trace(l.Origine, l.Destination)) route.Points.Add(p);
            Fond.Children.Add(route);
        }
        foreach (var (nom, p) in Carte.RoutesNationales())
        {
            var panneau = new Border
            {
                Background = (Brush)FindResource("Rouge"), CornerRadius = new CornerRadius(2), Padding = new Thickness(3, 0, 3, 0), IsHitTestVisible = false,
                Child = new TextBlock { Text = nom, FontSize = 7.5, FontWeight = FontWeights.Bold, Foreground = Brushes.White },
                RenderTransform = new ScaleTransform(k, k)
            };
            Canvas.SetLeft(panneau, p.X); Canvas.SetTop(panneau, p.Y);
            Fond.Children.Add(panneau);
        }

        // Les villes : les grandes toujours, les petites quand on zoome. Les gares de l'agence sont cliquables.
        var gares = Session.Admin.Agences().ToDictionary(a => Carte.Cle(a.Ville), a => a.Ville);
        foreach (var (cle, p) in Carte.ToutesLesVilles())
        {
            bool grande = Carte.GrandesVilles.Contains(cle) || gares.ContainsKey(cle);
            if (!grande && !detail) continue;
            Rond(Fond, p, (grande ? 7 : 5) * k, (Brush)FindResource("Blanc"), (Brush)FindResource("Texte"), (grande ? 1.6 : 1.1) * k);
            Texte(Fond, Carte.Joli(cle), new Point(p.X + 5 * k, p.Y - 7 * k), (grande ? 11 : 9) * k, (Brush)FindResource("Texte"), gras: grande, halo: true);
        }
        foreach (var a in Session.Admin.Agences())
        {
            var p = Carte.PointVille(a.Ville);
            Rond(Fond, p, 9 * k, (Brush)FindResource("Ambre"), (Brush)FindResource("Blanc"), 2 * k);
            var zone = new Ellipse { Width = 26 * k, Height = 26 * k, Fill = Brushes.Transparent, Cursor = Cursors.Hand, ToolTip = $"{a.Nom} : cliquez pour le détail" };
            Canvas.SetLeft(zone, p.X - 13 * k); Canvas.SetTop(zone, p.Y - 13 * k);
            string ville = a.Ville;
            zone.MouseLeftButtonDown += (_, e) => { e.Handled = true; ChoisirVille(ville); };
            Fond.Children.Add(zone);
        }

        // L'échelle et le nord
        double km100 = (Carte.Projeter(0, 9.9) - Carte.Projeter(0, 9.0)).Length;   // 100 km ≈ 0,9° de longitude à l'équateur
        var bas = new Point((Carte.Largeur - 20 - km100 * k * 1) - 10, Carte.Hauteur - 30);
        if (ZoomRelatif < 1.05)
        {
            Fond.Children.Add(new Rectangle { Width = km100, Height = 4, Fill = (Brush)FindResource("Texte2"), IsHitTestVisible = false });
            Canvas.SetLeft(Fond.Children[^1], bas.X); Canvas.SetTop(Fond.Children[^1], bas.Y);
            Texte(Fond, "100 km", new Point(bas.X, bas.Y + 6), 9, (Brush)FindResource("Texte2"));
            Texte(Fond, "N ↑", new Point(Carte.Largeur - 40, 16), 14, (Brush)FindResource("Texte2"), gras: true);
        }
    }

    // ==================================================================
    // Les cars
    // ==================================================================

    private void Dessiner()
    {
        var maintenant = DateTime.Now;
        Horloge.Text = maintenant.ToString("HH:mm:ss");
        Cars.Children.Clear();
        var liste = new List<CarListe>();
        var ambre = (Brush)FindResource("Ambre");
        var or = (Brush)FindResource("Or");
        var cyan = (Brush)FindResource("Cyan");
        var vert = (Brush)FindResource("Vert");
        var discret = (Brush)FindResource("Discret");
        double echelle = 1 / Zoom.ScaleX;   // les marqueurs gardent leur taille à l'écran quand on zoome

        _positions = _voyages.Select(d => Carte.Positionner(d, maintenant)).Where(p => p != null).Select(p => p!).ToList();
        foreach (var p in _positions)
        {
            var d = p.Depart;
            Brush couleur = _mode == ModeCarte.Client ? cyan : d.Classe == Classe.Vip ? or : ambre;
            bool enRoute = true;
            bool choisi = _carChoisi == d.Id;

            var groupe = new Canvas { Cursor = Cursors.Hand, Background = Brushes.Transparent };
            groupe.RenderTransform = new ScaleTransform(echelle, echelle);
            if (enRoute || choisi)
            {
                var halo = new Ellipse { Width = choisi ? 46 : 34, Height = choisi ? 46 : 34, Fill = couleur, Opacity = choisi ? 0.35 : 0.18 };
                Canvas.SetLeft(halo, choisi ? -23 : -17); Canvas.SetTop(halo, choisi ? -23 : -17);
                groupe.Children.Add(halo);
            }
            var point = new Ellipse { Width = 16, Height = 16, Fill = couleur, Stroke = Brushes.White, StrokeThickness = choisi ? 3 : 2 };
            Canvas.SetLeft(point, -8); Canvas.SetTop(point, -8);
            groupe.Children.Add(point);
            var etiquette = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xE6, 0x11, 0x18, 0x21)), BorderBrush = couleur, BorderThickness = new Thickness(choisi ? 2 : 1),
                CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 3, 7, 3),
                Child = new TextBlock
                {
                    Text = $"{d.Vehicule!.Immatriculation} · {(int)(p.Progression * 100)} %", FontFamily = (FontFamily)FindResource("Mono"),
                    FontSize = 12, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Texte")
                }
            };
            Canvas.SetLeft(etiquette, 12); Canvas.SetTop(etiquette, -30);
            groupe.Children.Add(etiquette);
            Canvas.SetLeft(groupe, p.Position.X); Canvas.SetTop(groupe, p.Position.Y);
            int id = d.Id;
            groupe.MouseLeftButtonDown += (_, e) => { e.Handled = true; ChoisirCar(id); };
            Cars.Children.Add(groupe);

            string detail = $"Parti à {d.ParLe:HH:mm} · prochaine étape : {Carte.ProchaineEtape(d.Ligne!.Origine, d.Ligne.Destination, p.Progression)} · arrivée prévue {p.Arrivee:HH:mm}";
            liste.Add(new CarListe(d.Id, $"{d.Vehicule.Immatriculation} · {d.Ligne}", detail, p.Etat.ToUpperInvariant(), p.Progression * 100, couleur));
        }

        Liste.ItemsSource = liste;
        Resume.Text = _positions.Count == 0
            ? (_mode == ModeCarte.Client ? ProchainVoyageClient() : "Aucun car sur la route en ce moment. Un car apparaît ici dès que le contrôleur appuie sur GO.")
            : $"{_positions.Count} car(s) sur la route";
        MettreAJourFiche();
    }

    private string ProchainVoyageClient()
    {
        var prochain = Session.Departs.DuClient(_id, DateTime.Now, DateTime.Now.AddDays(60)).FirstOrDefault();
        return prochain == null
            ? Langue.T("Aucun voyage à venir. Réservez un trajet pour le suivre ici.", "No upcoming trip. Book a trip to track it here.")
            : Langue.T($"Votre prochain car : {prochain.Ligne}, le {prochain.DateHeure:dd/MM à HH:mm}. Il apparaîtra sur la carte dès son départ.",
                       $"Your next coach: {prochain.Ligne}, on {prochain.DateHeure:dd/MM at HH:mm}. It will appear on the map as soon as it leaves.");
    }

    // ==================================================================
    // La fiche (car ou ville sélectionné)
    // ==================================================================

    private void ChoisirCar(int departId) { _carChoisi = departId; _villeChoisie = null; Dessiner(); }
    private void ChoisirVille(string ville) { _villeChoisie = ville; _carChoisi = null; Dessiner(); }
    private void OnFermerFiche(object sender, RoutedEventArgs e) { _carChoisi = null; _villeChoisie = null; Dessiner(); }
    private void OnCarDansListe(object sender, RoutedEventArgs e) { if (sender is FrameworkElement { Tag: int id }) ChoisirCar(id); }

    private void MettreAJourFiche()
    {
        if (_carChoisi is int id && _positions.FirstOrDefault(p => p.Depart.Id == id) is { } p)
        {
            var d = p.Depart;
            FicheTitre.Text = $"{d.Ligne} · {d.DateHeure:HH:mm}";
            var lignes = new List<string>
            {
                $"{p.Etat} · {(int)(p.Progression * 100)} % du trajet (estimé)",
                $"Parti à {d.ParLe:HH:mm} · prochaine étape : {Carte.ProchaineEtape(d.Ligne!.Origine, d.Ligne.Destination, p.Progression)}",
                $"Arrivée prévue vers {p.Arrivee:HH:mm}",
                $"{d.Vehicule!.Modele} {d.Vehicule.Immatriculation} · {(d.Classe == Classe.Vip ? "VIP" : "Standard")} · vague {d.Vague}",
            };
            if (_mode != ModeCarte.Client)
            {
                var chauffeur = Session.Planning.Chauffeurs(d.AgenceId).FirstOrDefault(c => c.Id == d.ChauffeurId);
                lignes.Add($"Chauffeur : {d.NomChauffeur}" + (chauffeur == null ? "" : $" · {chauffeur.Telephone}"));
                lignes.Add($"Places vendues : {d.PlacesOccupees} / {d.Capacite} ({d.TauxRemplissage} %)");
            }
            FicheTexte.Text = string.Join("\n", lignes.Where(l => l != ""));
            Fiche.Visibility = Visibility.Visible;
        }
        else if (_villeChoisie is string ville && _mode != ModeCarte.Client)
        {
            var aujourdhui = Session.Departs.Periode(DateTime.Today, DateTime.Today.AddDays(1));
            var departs = aujourdhui.Where(d => d.Ligne!.Origine == ville).ToList();
            var arrivees = aujourdhui.Where(d => d.Ligne!.Destination == ville).ToList();
            var prochain = departs.Where(d => d.DateHeure > DateTime.Now).OrderBy(d => d.DateHeure).FirstOrDefault();
            var enApproche = _positions.Count(x => x.Depart.Ligne!.Destination == ville);
            FicheTitre.Text = ville;
            FicheTexte.Text = string.Join("\n", new[]
            {
                $"{departs.Count} départ(s) aujourd'hui · {departs.Sum(d => d.PlacesOccupees)} passager(s)",
                prochain == null ? "Plus de départ aujourd'hui" : $"Prochain départ : {prochain.DateHeure:HH:mm} vers {prochain.Ligne!.Destination} ({prochain.PlacesOccupees}/{prochain.Capacite})",
                $"{arrivees.Count} arrivée(s) prévue(s) aujourd'hui · {enApproche} car(s) en approche",
                $"Cars partis de {ville} et encore sur la route : {_positions.Count(x => x.Depart.Ligne!.Origine == ville)}"
            });
            Fiche.Visibility = Visibility.Visible;
        }
        else Fiche.Visibility = Visibility.Collapsed;
    }

    // ==================================================================
    // Petits outils de dessin
    // ==================================================================

    private static void Rond(Canvas c, Point p, double taille, Brush fond, Brush? contour, double epaisseur = 0)
    {
        var e = new Ellipse { Width = taille, Height = taille, Fill = fond, Stroke = contour, StrokeThickness = epaisseur, IsHitTestVisible = false };
        Canvas.SetLeft(e, p.X - taille / 2); Canvas.SetTop(e, p.Y - taille / 2);
        c.Children.Add(e);
    }

    private void Texte(Canvas c, string texte, Point p, double taille, Brush couleur, bool gras = false, bool mono = false, bool italique = false,
                       bool centre = false, bool halo = false)
    {
        var t = new TextBlock
        {
            Text = texte, FontSize = Math.Max(1, taille), Foreground = couleur, FontWeight = gras ? FontWeights.Bold : FontWeights.Normal,
            FontStyle = italique ? FontStyles.Italic : FontStyles.Normal, IsHitTestVisible = false
        };
        if (mono) t.FontFamily = (FontFamily)FindResource("Mono");
        // un léger halo blanc rend les noms de villes lisibles sur les routes et les couleurs
        if (halo) t.Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.White, BlurRadius = 3, ShadowDepth = 0, Opacity = 1 };
        if (centre)
        {
            t.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            p = new Point(p.X - t.DesiredSize.Width / 2, p.Y - t.DesiredSize.Height / 2);
        }
        Canvas.SetLeft(t, p.X); Canvas.SetTop(t, p.Y);
        c.Children.Add(t);
    }

    public void Fermer()
    {
        _minuterie.Stop();
        Session.Surveillance.DonneesModifiees -= Recharger;
    }
}
