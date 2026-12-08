using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TransGest.Core.Modeles.Paiements;
using TransGest.Data.Depots;

namespace TransGest.App.Views;

/// <summary>
/// >>> FONCTIONNALITE : GUICHET (vente d'un billet)
/// Le plan se met à jour tout seul toutes les 3 secondes : un siège vendu sur une autre caisse devient gris ici.
/// </summary>
public partial class GuichetView : UserControl, IFermable
{
    private static readonly CultureInfo Fr = new("fr-FR");
    private DateTime _jour = DateTime.Today;
    private DepartGuichet? _depart;
    private int? _siege;
    private readonly System.Windows.Threading.DispatcherTimer _minuteur = new() { Interval = TimeSpan.FromSeconds(3) };

    public GuichetView()
    {
        InitializeComponent();
        Plan.SiegeClique += OnSiege;
        _minuteur.Tick += (_, _) => RedessinerPlan();
        _minuteur.Start();
        ChargerDeparts();
    }

    public void Fermer() => _minuteur.Stop();

    // ------------------------------------------------------------------
    // 1. Départs
    // ------------------------------------------------------------------
    private void ChargerDeparts()
    {
        TxtJour.Text = _jour == DateTime.Today ? "Aujourd'hui" : _jour.ToString("ddd d MMM", Fr);
        int? garde = _depart?.Id;
        ListeDeparts.ItemsSource = Session.Reservations.DepartsEnVente(_jour);
        ListeDeparts.SelectedItem = ListeDeparts.Items.OfType<DepartGuichet>().FirstOrDefault(d => d.Id == garde);
    }

    private void OnJourPrecedent(object sender, RoutedEventArgs e) { if (_jour > DateTime.Today) { _jour = _jour.AddDays(-1); ChargerDeparts(); } }
    private void OnJourSuivant(object sender, RoutedEventArgs e) { if (_jour < DateTime.Today.AddDays(30)) { _jour = _jour.AddDays(1); ChargerDeparts(); } }

    private void OnDepart(object sender, SelectionChangedEventArgs e)
    {
        _depart = ListeDeparts.SelectedItem as DepartGuichet;
        _siege = null;
        RedessinerPlan();
        MettreAJourResume();
    }

    // ------------------------------------------------------------------
    // 2. Plan du bus
    // ------------------------------------------------------------------
    private void RedessinerPlan()
    {
        TxtAucunDepart.Visibility = _depart == null ? Visibility.Visible : Visibility.Collapsed;
        if (_depart == null) { Plan.Vider(); ListeReservations.ItemsSource = null; return; }
        var occupes = Session.Reservations.SiegesOccupes(_depart.Id);
        if (_siege is int s && occupes.Contains(s))
        {
            Message($"Le siège {s} vient d'être vendu sur une autre caisse. Choisissez-en un autre.", false);
            _siege = null;
            MettreAJourResume();
        }
        Plan.Afficher(_depart.Vehicule, occupes, _siege);
        ChargerReservations();
    }

    // ------------------------------------------------------------------
    // Annuler / reporter (feature/annulation-report)
    // ------------------------------------------------------------------
    private void ChargerReservations()
    {
        int? garde = (ListeReservations.SelectedItem as ReservationGuichet)?.Id;
        ListeReservations.ItemsSource = _depart == null ? null : Session.Reservations.DuDepart(_depart.Id);
        ListeReservations.SelectedItem = ListeReservations.Items.OfType<ReservationGuichet>().FirstOrDefault(r => r.Id == garde);
    }

    private ReservationGuichet? ReservationChoisie()
    {
        if (ListeReservations.SelectedItem is ReservationGuichet r && r.Active) return r;
        Message("Choisissez une réservation active dans la liste « Réservations de ce départ ».", false);
        return null;
    }

    // >>> FONCTIONNALITE : ANNULER UNE RÉSERVATION (avec confirmation)
    private void OnAnnulerReservation(object sender, RoutedEventArgs e)
    {
        if (ReservationChoisie() is not ReservationGuichet r) return;
        if (MessageBox.Show($"Annuler la réservation de {r.Client} (siège {r.Siege:00}) ?", "TransGest", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        string? erreur = Session.Reservations.Annuler(r.Id);
        Message(erreur ?? $"Réservation annulée : le siège {r.Siege:00} est de nouveau libre.", erreur == null);
        ChargerDeparts();
        RedessinerPlan();
    }

    // >>> FONCTIONNALITE : REPORTER UNE RÉSERVATION
    private void OnReporterReservation(object sender, RoutedEventArgs e)
    {
        if (ReservationChoisie() is not ReservationGuichet r || _depart == null) return;
        var fenetre = new ReportWindow(r, _depart) { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() != true) return;
        Message($"Réservation de {r.Client} reportée.", true);
        ChargerDeparts();
        RedessinerPlan();
    }

    private void OnSiege(int numero)
    {
        _siege = _siege == numero ? null : numero;
        Message("", true);
        RedessinerPlan();
        MettreAJourResume();
    }

    private void MettreAJourResume()
    {
        TxtSiege.Text = _siege is int s && _depart != null ? $"Siège {s:00} · {_depart.Libelle}" : "Aucun siège choisi";
        TxtTotal.Text = _depart != null && _siege != null ? $"{CreerPaiement().Total:N0} FCFA" : "—";
    }

    // ------------------------------------------------------------------
    // 3. Paiement
    // ------------------------------------------------------------------
    private void OnMoyen(object sender, RoutedEventArgs e)
    {
        if (ZoneEspeces == null || ZoneMobile == null) return;   // pendant InitializeComponent
        bool especes = RadEspeces.IsChecked == true;
        ZoneEspeces.Visibility = especes ? Visibility.Visible : Visibility.Collapsed;
        ZoneMobile.Visibility = especes ? Visibility.Collapsed : Visibility.Visible;
        MettreAJourResume();
    }

    /// <summary>
    /// POLYMORPHISME : on fabrique le bon type de Paiement selon le choix du caissier.
    /// Ensuite, la réservation appelle Valider() et Frais() sans savoir de quel type il s'agit.
    /// </summary>
    private Paiement CreerPaiement()
    {
        decimal.TryParse(TxtRecu.Text.Replace(" ", ""), out decimal recu);
        Paiement p = RadOrange.IsChecked == true ? new PaiementOrangeMoney { NumeroTelephone = TxtNumeroMobile.Text.Trim(), CodeTransaction = TxtCodeTransaction.Text.Trim() }
                   : RadMomo.IsChecked == true ? new PaiementMtnMomo { NumeroTelephone = TxtNumeroMobile.Text.Trim(), CodeTransaction = TxtCodeTransaction.Text.Trim() }
                   : new PaiementEspeces { SommeRecue = recu };
        p.Montant = _depart?.Prix ?? 0;
        return p;
    }

    // >>> FONCTIONNALITE : VENDRE (réserver le siège, puis encaisser)
    private void OnEncaisser(object sender, RoutedEventArgs e)
    {
        if (_depart == null || _siege is not int siege) { Message("Choisissez un départ puis un siège.", false); return; }

        var (erreur, reservationId) = Session.Reservations.Reserver(_depart.Id, siege, TxtNom.Text, TxtTelephone.Text, TxtCni.Text, Session.Utilisateur?.Id);
        if (erreur != null) { Message(erreur, false); RedessinerPlan(); return; }

        var paiement = CreerPaiement();
        paiement.ReservationId = reservationId;
        string reference = paiement is PaiementEspeces ? "" : TxtCodeTransaction.Text.Trim();
        string? refus = Session.Reservations.Payer(paiement, reference);
        if (refus != null)
        {
            Session.Reservations.AbandonnerPaiement(reservationId);   // le siège est libéré tout de suite
            Message("Paiement refusé : " + refus, false);
            RedessinerPlan();
            return;
        }

        var billet = Session.Billets.Emettre(reservationId);
        string monnaie = paiement is PaiementEspeces especes && especes.Monnaie > 0 ? $" Monnaie à rendre : {especes.Monnaie:N0} FCFA." : "";
        Message(billet != null
            ? $"Vendu ! Billet {billet.Numero} · siège {siege:00}.{monnaie}"
            : $"Vendu ! Réservation n°{reservationId} · siège {siege:00}.{monnaie} (Billet : émission à brancher.)", true);

        _siege = null;
        TxtNom.Text = TxtTelephone.Text = TxtCni.Text = TxtRecu.Text = TxtNumeroMobile.Text = TxtCodeTransaction.Text = "";
        ChargerDeparts();
        RedessinerPlan();
        MettreAJourResume();
    }

    // >>> FONCTIONNALITE : SCAN DE LA CNI au guichet (la saisie manuelle reste toujours possible)
    private void OnScanCni(object sender, RoutedEventArgs e)
    {
        var fenetre = ScanCniWindow.Creer();
        if (fenetre.ShowDialog() != true) return;
        if (fenetre.NomLu != "") TxtNom.Text = fenetre.NomLu;
        if (fenetre.CniLue != "") TxtCni.Text = fenetre.CniLue;
        Message("CNI lue : vérifiez le nom et le numéro, puis complétez le téléphone.", true);
    }

    private void Message(string texte, bool ok)
    {
        TxtMessage.Text = texte;
        TxtMessage.Foreground = (Brush)FindResource(ok ? "Vert" : "Rouge");
    }
}
