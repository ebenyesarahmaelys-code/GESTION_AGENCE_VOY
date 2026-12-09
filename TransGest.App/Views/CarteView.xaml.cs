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

    private bool ModeDemo => Demonstration?.IsChecked == true;

    private void OnModeChange(object sender, RoutedEventArgs e)
    {
        if (!_pret) return;
        _minuterie.Interval = TimeSpan.FromMilliseconds(ModeDemo ? 250 : 1000);
        Recharger();
    }

    private void Recharger() { Charger(); Dessiner(); }

    private void Charger()
    {
        var maintenant = DateTime.Now;
        DateTime du = ModeDemo ? DateTime.Today : maintenant.AddHours(-12), au = ModeDemo ? DateTime.Today.AddDays(1) : maintenant.AddHours(3);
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

    /// <summary>Position de la souris en coordonnées de la carte (1000 × 786), avant zoom.</summary>
    private Point PointCarte(MouseEventArgs e) => e.GetPosition((UIElement)Monde.Parent);

    private void OnMolette(object sender, MouseWheelEventArgs e) => Zoomer(e.Delta > 0 ? 1.2 : 1 / 1.2, PointCarte(e));
    private void OnPlus(object sender, RoutedEventArgs e) => Zoomer(1.3, new Point(500, 393));
    private void OnMoins(object sender, RoutedEventArgs e) => Zoomer(1 / 1.3, new Point(500, 393));
    private void OnRecentrer(object sender, RoutedEventArgs e) { Zoom.ScaleX = Zoom.ScaleY = 1; Decalage.X = Decalage.Y = 0; Dessiner(); }

    /// <summary>Zoom vers un point : ce qui est sous la souris reste sous la souris.</summary>
    private void Zoomer(double facteur, Point vers)
    {
        double ancien = Zoom.ScaleX, nouveau = Math.Clamp(ancien * facteur, 1, 6);
        if (nouveau == ancien) return;
        // point du monde sous la souris
        double mx = (vers.X - Decalage.X) / ancien, my = (vers.Y - Decalage.Y) / ancien;
        Zoom.ScaleX = Zoom.ScaleY = nouveau;
        Decalage.X = vers.X - mx * nouveau;
        Decalage.Y = vers.Y - my * nouveau;
        Borner();
        Dessiner();   // les étiquettes gardent leur taille à l'écran
    }

    private void Borner()
    {
        double s = Zoom.ScaleX;
        Decalage.X = Math.Clamp(Decalage.X, 1000 - 1000 * s, 0);
        Decalage.Y = Math.Clamp(Decalage.Y, 786 - 786 * s, 0);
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
        var discret = (Brush)FindResource("Discret");
        var grille = new SolidColorBrush(Color.FromRgb(0xDD, 0xE5, 0xEE));
        for (int x = 0; x <= 1000; x += 50) Fond.Children.Add(new Line { X1 = x, Y1 = 0, X2 = x, Y2 = 786, Stroke = grille, StrokeThickness = 1 });
        for (int y = 0; y <= 786; y += 50) Fond.Children.Add(new Line { X1 = 0, Y1 = y, X2 = 1000, Y2 = y, Stroke = grille, StrokeThickness = 1 });

        // Régions (grandes lettres discrètes)
        foreach (var (nom, p) in Carte.Regions())
            Texte(Fond, nom, new Point(p.X - 40, p.Y - 10), 20, new SolidColorBrush(Color.FromRgb(0xC4, 0xCE, 0xDA)), gras: true);

        // Océan
        var ocean = new Polygon { Fill = new SolidColorBrush(Color.FromRgb(0xCF, 0xE0, 0xF2)), Stroke = new SolidColorBrush(Color.FromRgb(0xA9, 0xC4, 0xE0)), StrokeThickness = 2 };
        foreach (var p in Carte.Ocean()) ocean.Points.Add(p);
        Fond.Children.Add(ocean);
        Texte(Fond, "Océan Atlantique", Carte.Projeter(3.45, 8.78), 13, new SolidColorBrush(Color.FromRgb(0x4F, 0x7A, 0xA3)), italique: true);

        // Le fleuve Sanaga
        var fleuve = new Polyline { Stroke = new SolidColorBrush(Color.FromRgb(0x8D, 0xB3, 0xD9)), StrokeThickness = 3, StrokeLineJoin = PenLineJoin.Round };
        foreach (var p in Carte.Sanaga()) fleuve.Points.Add(p);
        Fond.Children.Add(fleuve);
        var milieu = Carte.Projeter(4.12, 11.15);
        Texte(Fond, "Sanaga", new Point(milieu.X, milieu.Y + 6), 11, new SolidColorBrush(Color.FromRgb(0x4F, 0x7A, 0xA3)), italique: true);

        // Le mont Cameroun
        var m = Carte.MontCameroun;
        var mont = new Polygon { Fill = new SolidColorBrush(Color.FromRgb(0xE6, 0xE1, 0xD8)), Stroke = new SolidColorBrush(Color.FromRgb(0xBC, 0xB3, 0xA4)), StrokeThickness = 1.5 };
        mont.Points.Add(new Point(m.X - 14, m.Y + 10)); mont.Points.Add(new Point(m.X, m.Y - 12)); mont.Points.Add(new Point(m.X + 14, m.Y + 10));
        Fond.Children.Add(mont);
        Texte(Fond, "Mont Cameroun", new Point(m.X - 40, m.Y + 12), 10, discret, italique: true);

        // Les routes de toutes les lignes (un seul trait par paire de villes)
        var dejaTracees = new HashSet<string>();
        foreach (var l in Session.Planning.Lignes())
        {
            string cle = string.Join("|", new[] { Carte.Cle(l.Origine), Carte.Cle(l.Destination) }.OrderBy(v => v));
            if (!dejaTracees.Add(cle)) continue;
            var route = new Polyline { Stroke = new SolidColorBrush(Color.FromRgb(0xC9, 0xCF, 0xD8)), StrokeThickness = 7, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            var axe = new Polyline { Stroke = new SolidColorBrush(Color.FromArgb(0x90, 0xFF, 0xB0, 0x20)), StrokeThickness = 1.2, StrokeDashArray = new DoubleCollection { 4, 4 } };
            foreach (var p in Carte.Trace(l.Origine, l.Destination)) { route.Points.Add(p); axe.Points.Add(p); }
            Fond.Children.Add(route);
            Fond.Children.Add(axe);
        }

        // Autres villes (repères), villes étapes, puis les villes des agences (cliquables)
        foreach (var (nom, p) in Carte.AutresVilles())
        {
            Rond(Fond, p, 4, new SolidColorBrush(Color.FromRgb(0x9A, 0xA3, 0xAF)), null);
            Texte(Fond, nom, new Point(p.X + 6, p.Y - 7), 10, new SolidColorBrush(Color.FromRgb(0x5B, 0x64, 0x72)));
        }
        foreach (var etape in Carte.VillesEtapes)
        {
            var p = Carte.PointEtape(etape);
            Rond(Fond, p, 6, new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80)), null);
            Texte(Fond, Carte.Joli(etape), new Point(p.X + 8, p.Y - 8), 11, discret);
        }
        foreach (var a in Session.Admin.Agences())
        {
            var p = Carte.PointVille(a.Ville);
            var zone = new Ellipse { Width = 40, Height = 40, Fill = Brushes.Transparent, Cursor = Cursors.Hand, ToolTip = $"{a.Nom} : cliquez pour le détail" };
            Canvas.SetLeft(zone, p.X - 20); Canvas.SetTop(zone, p.Y - 20);
            string ville = a.Ville;
            zone.MouseLeftButtonDown += (_, e) => { e.Handled = true; ChoisirVille(ville); };
            Rond(Fond, p, 20, (Brush)FindResource("Fond"), (Brush)FindResource("Texte"), 2.5);
            Rond(Fond, p, 7, (Brush)FindResource("Texte"), null);
            Texte(Fond, a.Ville, new Point(p.X + 14, p.Y - 28), 19, (Brush)FindResource("Texte"), gras: true);
            Texte(Fond, $"{a.Code} · {a.Nom.Split('—').Last().Trim()}", new Point(p.X + 14, p.Y - 5), 11, discret, mono: true);
            Fond.Children.Add(zone);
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

        _positions = _voyages.Select(d => Carte.Positionner(d, maintenant, ModeDemo)).Where(p => p != null).Select(p => p!).ToList();
        foreach (var p in _positions.OrderBy(p => p.Etat.StartsWith("En route") ? 0 : 1))
        {
            var d = p.Depart;
            Brush couleur = _mode == ModeCarte.Client ? cyan : d.Classe == Classe.Vip ? or : ambre;
            bool enRoute = p.Etat.StartsWith("En route");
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

            string detail = p.Etat switch
            {
                "À quai" => $"Départ à {d.DateHeure:HH:mm} · {d.Vehicule.Immatriculation} · {d.PlacesOccupees}/{d.Capacite} places",
                "Arrivé" => $"Arrivé vers {p.Arrivee:HH:mm} · {d.Vehicule.Immatriculation}",
                _ => $"Prochaine étape : {Carte.ProchaineEtape(d.Ligne!.Origine, d.Ligne.Destination, p.Progression)} · arrivée {p.Arrivee:HH:mm}"
            };
            liste.Add(new CarListe(d.Id, $"{d.DateHeure:HH:mm} · {d.Ligne}", detail, p.Etat.ToUpperInvariant(), p.Progression * 100,
                enRoute ? couleur : p.Etat == "Arrivé" ? vert : discret));
        }

        Liste.ItemsSource = liste;
        int enRouteNb = _positions.Count(p => p.Etat.StartsWith("En route"));
        Resume.Text = _positions.Count == 0
            ? (_mode == ModeCarte.Client ? ProchainVoyageClient() : "Aucun car sur la route en ce moment. Essayez le mode Démonstration.")
            : $"{enRouteNb} car(s) sur la route · {_positions.Count(p => p.Etat == "À quai")} à quai · {_positions.Count(p => p.Etat == "Arrivé")} arrivé(s)";
        MettreAJourFiche();
    }

    private string ProchainVoyageClient()
    {
        var prochain = Session.Departs.DuClient(_id, DateTime.Now, DateTime.Now.AddDays(60)).FirstOrDefault();
        return prochain == null
            ? Langue.T("Aucun voyage à venir. Réservez un trajet pour le suivre ici.", "No upcoming trip. Book a trip to track it here.")
            : Langue.T($"Votre prochain car : {prochain.Ligne}, le {prochain.DateHeure:dd/MM à HH:mm}. Il apparaîtra sur la carte 3 h avant le départ.",
                       $"Your next coach: {prochain.Ligne}, on {prochain.DateHeure:dd/MM at HH:mm}. It will appear on the map 3 h before departure.");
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
                $"{p.Etat} · {(int)(p.Progression * 100)} % du trajet",
                p.Etat.StartsWith("En route") ? $"Prochaine étape : {Carte.ProchaineEtape(d.Ligne!.Origine, d.Ligne.Destination, p.Progression)}" : "",
                $"Arrivée prévue à {p.Arrivee:HH:mm}",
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
            var enApproche = _positions.Count(x => x.Depart.Ligne!.Destination == ville && x.Etat.StartsWith("En route"));
            FicheTitre.Text = ville;
            FicheTexte.Text = string.Join("\n", new[]
            {
                $"{departs.Count} départ(s) aujourd'hui · {departs.Sum(d => d.PlacesOccupees)} passager(s)",
                prochain == null ? "Plus de départ aujourd'hui" : $"Prochain départ : {prochain.DateHeure:HH:mm} vers {prochain.Ligne!.Destination} ({prochain.PlacesOccupees}/{prochain.Capacite})",
                $"{arrivees.Count} arrivée(s) prévue(s) aujourd'hui · {enApproche} car(s) en approche",
                $"Bus à quai : {_positions.Count(x => x.Depart.Ligne!.Origine == ville && x.Etat == "À quai")}"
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

    private void Texte(Canvas c, string texte, Point p, double taille, Brush couleur, bool gras = false, bool mono = false, bool italique = false)
    {
        var t = new TextBlock
        {
            Text = texte, FontSize = taille, Foreground = couleur, FontWeight = gras ? FontWeights.Bold : FontWeights.Normal,
            FontStyle = italique ? FontStyles.Italic : FontStyles.Normal, IsHitTestVisible = false
        };
        if (mono) t.FontFamily = (FontFamily)FindResource("Mono");
        Canvas.SetLeft(t, p.X); Canvas.SetTop(t, p.Y);
        c.Children.Add(t);
    }

    public void Fermer()
    {
        _minuterie.Stop();
        Session.Surveillance.DonneesModifiees -= Recharger;
    }
}
