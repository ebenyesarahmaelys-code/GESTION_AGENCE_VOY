using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Un passager dans la liste en direct du voyage.</summary>
public class PassagerBord
{
    public LigneManifeste Ligne { get; }
    public PassagerBord(LigneManifeste l) => Ligne = l;
    public string Siege => Ligne.Siege.ToString("00");
    public string Nom => Ligne.Passager;
    public string Bagages => Ligne.NombreBagages == 0 ? "sans bagage" : $"{Ligne.NombreBagages} bagage(s) · {Ligne.PoidsBagages:0.#} kg";
    public bool ABord => Ligne.Statut == StatutBillet.Utilise;
    public string Etat => ABord ? "À BORD" : "ATTENDU";
}

/// <summary>Un colis du voyage, à cocher quand il est dans la soute.</summary>
public class ColisBord
{
    public Colis Colis { get; }
    public ColisBord(Colis k) => Colis = k;
    public string Code => Colis.Code;
    public string Qui => $"{Colis.ExpediteurNom} → {Colis.DestinataireNom}";
    public string Detail => $"{Colis.Contenu} · {Colis.Poids:0.#} kg" + (Colis.Fragile ? " · FRAGILE" : "");
    public bool Charge => Colis.Charge || Colis.Statut != StatutColis.Enregistre;
    public string Etat => Colis.Statut switch
    {
        StatutColis.EnRoute => "EN ROUTE",
        StatutColis.Arrive => "ARRIVÉ",
        StatutColis.Retire => "RETIRÉ",
        _ => Colis.Charge ? "DANS LA SOUTE" : "À CHARGER"
    };
}

/// <summary>
/// L'écran du CONTRÔLEUR : choisir le voyage, scanner (ou taper) le n° du billet ou le code d'une étiquette bagage.
/// Un code qui commence par « TG- » est un billet ; sinon c'est une étiquette bagage (ex. YDE-DLA-3011-S14-B1).
/// Option : le TÉLÉPHONE comme scanner (ServeurMobile) ; ses scans s'affichent ici en direct.
/// </summary>
public class EmbarquementViewModel : ViewModelBase
{
    private readonly DispatcherTimer _rafraichir = new() { Interval = TimeSpan.FromSeconds(8) };
    private readonly DispatcherTimer _seconde = new() { Interval = TimeSpan.FromSeconds(1) };
    private int Moi => Session.Utilisateur!.Id;

    public ObservableCollection<VoyageItem> Voyages { get; } = new();
    public ObservableCollection<PassagerBord> Passagers { get; } = new();

    public ICommand ChoisirVoyageCommand { get; }
    public ICommand ScannerCommand { get; }
    public ICommand EmbarquerCommand { get; }
    public ICommand ActiverTelephoneCommand { get; }
    public ICommand DesactiverTelephoneCommand { get; }

    public EmbarquementViewModel()
    {
        ChoisirVoyageCommand = new Commande(p => { if (p is VoyageItem v) ChoisirVoyage(v); });
        ScannerCommand = new Commande(Scanner);
        EmbarquerCommand = new Commande(Embarquer, () => PeutEmbarquer);
        ActiverTelephoneCommand = new Commande(ActiverTelephone);
        CocherColisCommand = new Commande(p => { if (p is ColisBord k) CocherColis(k); });
        GoCommand = new Commande(Go, () => PeutPartir);
        DesactiverTelephoneCommand = new Commande(DesactiverTelephone);

        ChargerVoyages();
        // On propose le prochain départ (ou le dernier parti s'il n'y en a plus aujourd'hui)
        var prochain = Voyages.FirstOrDefault(v => v.Depart.DateHeure >= DateTime.Now.AddMinutes(-30)) ?? Voyages.LastOrDefault();
        if (prochain != null) ChoisirVoyage(prochain);
        _rafraichir.Tick += (_, _) => { ChargerVoyages(); ChargerPassagers(); };
        _rafraichir.Start();
        _seconde.Tick += (_, _) => SurveillerTelephone();
        _seconde.Start();
        Session.Surveillance.DonneesModifiees += SurModification;
    }

    // ------------------------------------------------------------------
    // Le voyage contrôlé
    // ------------------------------------------------------------------

    private VoyageItem? _voyage;
    public VoyageItem? Voyage { get => _voyage; private set => Changer(ref _voyage, value); }
    public bool AucunVoyage => Voyages.Count == 0;
    public string TitreVoyage => Voyage == null ? "Aucun voyage aujourd'hui" : $"{Voyage.Heure} · {Voyage.Ligne} · {Voyage.Vague}";
    public string SousTitreVoyage => Voyage == null ? "" : $"{Voyage.Vehicule} · chauffeur {Voyage.Chauffeur}";

    private void ChargerVoyages()
    {
        int? choisi = Voyage?.Depart.Id;
        Voyages.Clear();
        foreach (var d in Session.Departs.DuJour(Session.Utilisateur!.AgenceId, DateTime.Today)) Voyages.Add(new VoyageItem(d));
        if (choisi != null) _voyage = Voyages.FirstOrDefault(v => v.Depart.Id == choisi) ?? _voyage;
        OnPropertyChanged(nameof(AucunVoyage));
    }

    private void ChoisirVoyage(VoyageItem v)
    {
        Voyage = v;
        OnPropertyChanged(nameof(TitreVoyage)); OnPropertyChanged(nameof(SousTitreVoyage));
        EffacerResultat();
        ChargerPassagers();
        MessageDepart = "";
    }

    // ------------------------------------------------------------------
    // >>> FONCTIONNALITE : COLIS ET GO — le contrôleur coche les colis chargés, puis appuie sur GO :
    // le car part (il apparaît sur la carte), les colis cochés sont « en route », les autres passent au départ suivant.
    // Un e-mail part à chaque expéditeur et destinataire.
    // ------------------------------------------------------------------

    public ObservableCollection<ColisBord> ColisVoyage { get; } = new();
    public ICommand CocherColisCommand { get; }
    public ICommand GoCommand { get; }
    public string CompteurColis => $"{ColisVoyage.Count(k => k.Charge)} / {ColisVoyage.Count}";
    public bool AucunColis => ColisVoyage.Count == 0;
    public bool PeutPartir => Voyage != null && Voyage.Depart.Statut < StatutDepart.Parti;
    public bool DejaParti => Voyage != null && Voyage.Depart.Statut >= StatutDepart.Parti;
    public string LibelleGo => DejaParti ? $"Parti à {Voyage!.Depart.ParLe:HH:mm} ✓" : "GO · le car part";
    private string _messageDepart = "";
    public string MessageDepart { get => _messageDepart; private set => Changer(ref _messageDepart, value); }
    public string ConseilDepart => Voyage == null ? ""
        : DejaParti ? "Le car est sur la route : il apparaît sur la carte. Le chef d'agence confirmera son arrivée."
        : ColisVoyage.Any(k => !k.Charge) ? $"{ColisVoyage.Count(k => !k.Charge)} colis pas encore chargé(s) : ils partiront avec le départ suivant si vous appuyez sur GO."
        : "Quand tout le monde est à bord et les colis chargés, appuyez sur GO.";

    private void ChargerColis()
    {
        ColisVoyage.Clear();
        if (Voyage != null) foreach (var k in Session.Colis.DuDepart(Voyage.Depart.Id)) ColisVoyage.Add(new ColisBord(k));
        foreach (var n in new[] { nameof(CompteurColis), nameof(AucunColis), nameof(PeutPartir), nameof(DejaParti), nameof(LibelleGo), nameof(ConseilDepart) })
            OnPropertyChanged(n);
    }

    private void CocherColis(ColisBord k)
    {
        if (k.Colis.Statut != StatutColis.Enregistre) return;
        Session.Colis.Cocher(k.Colis.Id, !k.Colis.Charge);
        ChargerColis();
    }

    private void Go()
    {
        if (Voyage == null) return;
        int restants = ColisVoyage.Count(k => !k.Charge);
        var reponse = System.Windows.MessageBox.Show(
            $"Le car {Voyage.Vehicule} part maintenant ?\n\n{Passagers.Count(p => p.ABord)} passager(s) à bord sur {Passagers.Count}, " +
            $"{ColisVoyage.Count(k => k.Charge)} colis chargé(s)" + (restants > 0 ? $", {restants} colis pour le départ suivant." : "."),
            "GO", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
        if (reponse != System.Windows.MessageBoxResult.Yes) return;
        var (resultat, erreur) = Session.Suivi.Partir(Voyage.Depart.Id, Moi, DateTime.Now);
        if (resultat == null) { MessageDepart = erreur ?? ""; return; }
        MailsColis.EnRoute(resultat.ColisPartis);
        MailsColis.Reportes(resultat.ColisReportes);
        MessageDepart = $"Parti à {DateTime.Now:HH:mm} avec {resultat.ColisPartis.Count} colis. Expéditeurs et destinataires prévenus par e-mail.";
        int id = Voyage.Depart.Id;
        ChargerVoyages();
        var v = Voyages.FirstOrDefault(x => x.Depart.Id == id);
        if (v != null) { Voyage = v; OnPropertyChanged(nameof(TitreVoyage)); OnPropertyChanged(nameof(SousTitreVoyage)); }
        ChargerColis();
    }

    /// <summary>Un billet vendu, un voyage ajouté… ailleurs : on recharge la liste.</summary>
    private void SurModification()
    {
        ChargerVoyages();
        ChargerPassagers();
    }

    private void ChargerPassagers()
    {
        ChargerColis();
        Passagers.Clear();
        if (Voyage == null) { MettreAJourCompteur(); return; }
        // Les attendus d'abord (c'est eux qu'on cherche), puis ceux déjà à bord
        foreach (var p in Session.Rapports.Manifeste(Voyage.Depart.Id).OrderBy(p => p.Statut == StatutBillet.Utilise).ThenBy(p => p.Siege))
            Passagers.Add(new PassagerBord(p));
        MettreAJourCompteur();
    }

    private void MettreAJourCompteur()
    {
        OnPropertyChanged(nameof(Compteur)); OnPropertyChanged(nameof(Pourcentage)); OnPropertyChanged(nameof(AucunPassager));
    }

    public string Compteur => $"{Passagers.Count(p => p.ABord)} / {Passagers.Count} à bord";
    public double Pourcentage => Passagers.Count == 0 ? 0 : Passagers.Count(p => p.ABord) * 100.0 / Passagers.Count;
    public bool AucunPassager => Passagers.Count == 0;

    // ------------------------------------------------------------------
    // Le scan
    // ------------------------------------------------------------------

    private string _code = "";
    /// <summary>Ce que la douchette (ou le clavier) a tapé. Entrée = contrôler.</summary>
    public string Code { get => _code; set => Changer(ref _code, value); }

    private ResultatScan? _resultat;

    // Le résultat affiché : un titre, une couleur (Ok / Alerte / Erreur), des détails
    private string _titre = "", _details = "", _niveau = "", _detailsBagages = "";
    public string TitreResultat { get => _titre; private set => Changer(ref _titre, value); }
    public string DetailsResultat { get => _details; private set => Changer(ref _details, value); }
    public string DetailsBagages { get => _detailsBagages; private set => Changer(ref _detailsBagages, value); }
    /// <summary>Ok (vert), Alerte (ambre), Erreur (rouge) ou vide (rien à afficher).</summary>
    public string Niveau { get => _niveau; private set { if (Changer(ref _niveau, value)) OnPropertyChanged(nameof(ResultatVisible)); } }
    public bool ResultatVisible => Niveau != "";
    public bool PeutEmbarquer => _resultat?.PeutEmbarquer == true;

    private void EffacerResultat()
    {
        _resultat = null;
        TitreResultat = ""; DetailsResultat = ""; DetailsBagages = ""; Niveau = "";
        OnPropertyChanged(nameof(PeutEmbarquer));
    }

    private void Scanner()
    {
        string code = Code.Trim().ToUpperInvariant();
        Code = "";
        if (code == "") return;
        if (Voyage == null) { Afficher(new ResultatScan("Erreur", "Choisissez d'abord le voyage", "", "", 0, false)); return; }
        Afficher(Controle.Analyser(code, Voyage.Depart.Id));
    }

    private void Embarquer()
    {
        if (_resultat == null || !_resultat.PeutEmbarquer) return;
        Afficher(Controle.Embarquer(_resultat.BilletId, Moi));
        ChargerPassagers();
    }

    /// <summary>Affiche un résultat (venant du PC ou du téléphone : prefixe « Téléphone · »).</summary>
    private void Afficher(ResultatScan r, bool duTelephone = false)
    {
        _resultat = duTelephone ? null : r;   // le bouton « Faire monter » est sur le téléphone qui a scanné
        Niveau = r.Niveau;
        TitreResultat = (duTelephone ? "Téléphone · " : "") + r.Titre;
        DetailsResultat = r.Details;
        DetailsBagages = r.Bagages;
        OnPropertyChanged(nameof(PeutEmbarquer));
    }

    // ------------------------------------------------------------------
    // Le téléphone comme scanner
    // ------------------------------------------------------------------

    private ServeurMobile? _serveur;
    private DateTime _dernierContact;

    public bool TelephoneActif => _serveur != null;
    public bool TelephoneInactif => _serveur == null;
    private string _adresse = "", _etatTelephone = "";
    public string AdresseTelephone { get => _adresse; private set => Changer(ref _adresse, value); }
    public string EtatTelephone { get => _etatTelephone; private set => Changer(ref _etatTelephone, value); }
    private System.Windows.Media.ImageSource? _qr;
    /// <summary>Le QR code à scanner avec l'appareil photo du téléphone (il contient l'adresse + le jeton secret).</summary>
    public System.Windows.Media.ImageSource? QrTelephone { get => _qr; private set => Changer(ref _qr, value); }

    private async void ActiverTelephone()
    {
        if (_serveur != null) return;
        var serveur = new ServeurMobile(
            () => Voyage == null ? null : (Voyage.Depart.Id, TitreVoyage, Compteur), Moi);
        serveur.Scan += r => System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            Afficher(r, duTelephone: true);
            ChargerPassagers();
        });
        serveur.TelephoneVu += () => _dernierContact = DateTime.Now;
        try
        {
            await serveur.DemarrerAsync();
        }
        catch (Exception ex)
        {
            Afficher(new ResultatScan("Erreur", "Impossible d'activer le téléphone",
                $"Le port {ServeurMobile.Port} est peut-être déjà utilisé.\n{ex.Message}", "", 0, false));
            return;
        }
        _serveur = serveur;
        AdresseTelephone = serveur.Adresse;
        QrTelephone = ImageQr(serveur.Adresse);
        EtatTelephone = "En attente du téléphone…";
        Session.Audit.Ajouter(Moi, "Téléphone scanner activé", serveur.Adresse.Split('?')[0]);
        OnPropertyChanged(nameof(TelephoneActif)); OnPropertyChanged(nameof(TelephoneInactif));
    }

    private async void DesactiverTelephone()
    {
        var serveur = _serveur;
        _serveur = null;
        QrTelephone = null;
        OnPropertyChanged(nameof(TelephoneActif)); OnPropertyChanged(nameof(TelephoneInactif));
        if (serveur != null) await serveur.ArreterAsync();
    }

    private void SurveillerTelephone()
    {
        if (_serveur == null) return;
        EtatTelephone = (DateTime.Now - _dernierContact).TotalSeconds < 8 ? "Téléphone connecté" : "En attente du téléphone…";
    }

    private static System.Windows.Media.ImageSource ImageQr(string texte)
    {
        using var generateur = new QRCoder.QRCodeGenerator();
        using var donnees = generateur.CreateQrCode(texte, QRCoder.QRCodeGenerator.ECCLevel.M);
        byte[] png = new QRCoder.PngByteQRCode(donnees).GetGraphic(8);
        var image = new System.Windows.Media.Imaging.BitmapImage();
        image.BeginInit();
        image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
        image.StreamSource = new System.IO.MemoryStream(png);
        image.EndInit();
        image.Freeze();
        return image;
    }

    public void Fermer()
    {
        _rafraichir.Stop();
        _seconde.Stop();
        Session.Surveillance.DonneesModifiees -= SurModification;
        DesactiverTelephone();
    }
}
