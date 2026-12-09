using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Un départ dans la liste de gauche du guichet.</summary>
public class DepartItem : ViewModelBase
{
    public Depart Depart { get; }
    public DepartItem(Depart d) => Depart = d;

    public string Heure => Depart.DateHeure.ToString("HH:mm");
    public string Titre => $"Vague {Depart.Vague}{(Depart.Classe == Classe.Vip ? " · VIP" : "")}";
    public string Vehicule => $"{Depart.Vehicule!.Modele} {Depart.Vehicule.Immatriculation}";
    public string Ligne => Depart.Ligne!.ToString();
    public string Places => $"{Depart.PlacesOccupees}/{Depart.Capacite} places";
    public double Pourcentage => Depart.TauxRemplissage;
    public string Statut =>
        Depart.Statut != StatutDepart.Ouvert ? "CLÔTURÉ"
        : Depart.Complet ? "COMPLET"
        : Depart.AlerteSeuil ? "PRESQUE PLEIN"
        : "EN VENTE";
    /// <summary>Sert aux DataTriggers du XAML pour la couleur : Normal / Alerte / Complet.</summary>
    public string Niveau => Depart.Statut != StatutDepart.Ouvert || Depart.Complet ? "Complet" : Depart.AlerteSeuil ? "Alerte" : "Normal";

    private bool _choisi;
    public bool Choisi { get => _choisi; set => Changer(ref _choisi, value); }
}

/// <summary>Une case du plan du car : un siège (avec son état) ou l'allée.</summary>
public class SiegeItem : ViewModelBase
{
    public int Numero { get; init; }
    public bool EstAllee { get; init; }
    public bool EstSiege => !EstAllee;
    public string Libelle => EstAllee ? "" : Numero.ToString("00");

    private string _etat = "Libre";
    /// <summary>Libre / Verrouille (par un autre guichet) / Vendu / Choisi (par moi) : le XAML colore selon cet état.</summary>
    public string Etat { get => _etat; set { if (Changer(ref _etat, value)) OnPropertyChanged(nameof(Description)); } }
    public string Description => $"Siège {Numero}, {Etat.ToLowerInvariant()}";
}

/// <summary>Le formulaire d'un passager (un par siège choisi : réservation de groupe possible).</summary>
public class PassagerItem : ViewModelBase
{
    private readonly Action _changement;
    public PassagerItem(int siege, Action changement) { Siege = siege; _changement = changement; }

    public int Siege { get; }
    public string Titre => $"SIÈGE {Siege:00}";

    private string _nom = "", _telephone = "", _cni = "", _bagage = "";
    /// <summary>Le nom, le téléphone ou la CNI retrouvent le client : ses points fidélité peuvent changer le prix (recalcul).</summary>
    public string Nom { get => _nom; set { if (Changer(ref _nom, value)) _changement(); } }
    public string Telephone { get => _telephone; set { if (Changer(ref _telephone, value)) _changement(); } }
    public string Cni { get => _cni; set { if (Changer(ref _cni, value)) _changement(); } }
    /// <summary>Poids du bagage en kg (vide = pas de bagage). Recalcule le total à chaque frappe.</summary>
    public string Bagage { get => _bagage; set { if (Changer(ref _bagage, value)) _changement(); } }

    public double? PoidsBagage => double.TryParse(Bagage.Replace(',', '.'), System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture, out var kg) && kg > 0 ? kg : null;
}

/// <summary>
/// L'écran Guichet : choisir un départ, cliquer sur des sièges (verrouillés 15 min), remplir les passagers,
/// choisir le paiement, encaisser → billets PDF.
/// </summary>
public class GuichetViewModel : ViewModelBase
{
    private readonly DispatcherTimer _seconde = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _rafraichir = new() { Interval = TimeSpan.FromSeconds(5) };
    private readonly Parametres _regles = Session.Parametres.Lire();
    private int Moi => Session.Utilisateur!.Id;

    public ObservableCollection<DepartItem> Departs { get; } = new();
    public ObservableCollection<SiegeItem> Sieges { get; } = new();
    public ObservableCollection<PassagerItem> Passagers { get; } = new();

    public ICommand ChoisirDepartCommand { get; }
    public ICommand SiegeCommand { get; }
    public ICommand EncaisserCommand { get; }
    public ICommand ViderCommand { get; }
    public ICommand JourPrecedentCommand { get; }
    public ICommand JourSuivantCommand { get; }
    public ICommand ScanCniCommand { get; }

    public GuichetViewModel()
    {
        // >>> FONCTIONNALITE : SCAN DE LA CNI au guichet (la saisie manuelle reste toujours possible)
        ScanCniCommand = new Commande(p => { if (p is PassagerItem passager) ScannerCni(passager); });
        ChoisirDepartCommand = new Commande(p => { if (p is DepartItem d) ChoisirDepart(d); });
        SiegeCommand = new Commande(p => { if (p is SiegeItem s) CliquerSiege(s); });
        EncaisserCommand = new Commande(Encaisser, () => Passagers.Count > 0 && DepartChoisi != null);
        ViderCommand = new Commande(() => { LibererMesSieges(); Message = ""; });
        JourPrecedentCommand = new Commande(() => ChangerJour(-1), () => _jour > DateTime.Today);
        JourSuivantCommand = new Commande(() => ChangerJour(+1), () => _jour < DateTime.Today.AddDays(30));

        _seconde.Tick += (_, _) => TicTac();
        _rafraichir.Tick += (_, _) => Rafraichir();
        ChargerJour();
        _seconde.Start();
        Session.Surveillance.DonneesModifiees += Rafraichir;   // une vente ailleurs, un voyage ajouté par le chef…
        _rafraichir.Start();
    }

    // ------------------------------------------------------------------
    // Propriétés affichées
    // ------------------------------------------------------------------

    /// <summary>Le jour de voyage affiché (le caissier peut vendre pour aujourd'hui ou les jours suivants).</summary>
    private DateTime _jour = DateTime.Today;
    public string JourTexte =>
        (_jour == DateTime.Today ? "Aujourd'hui" : _jour == DateTime.Today.AddDays(1) ? "Demain" : _jour.ToString("dddd")) +
        " · " + _jour.ToString("dd/MM/yyyy");

    /// <summary>Le client veut un billet Standard ou VIP : on ne montre que les voyages de cette classe.</summary>
    private Classe? _filtre;
    public bool FiltreTous { get => _filtre == null; set { if (value) Filtrer(null); } }
    public bool FiltreStandard { get => _filtre == Classe.Standard; set { if (value) Filtrer(Classe.Standard); } }
    public bool FiltreVip { get => _filtre == Classe.Vip; set { if (value) Filtrer(Classe.Vip); } }
    private void Filtrer(Classe? classe)
    {
        if (_filtre == classe) return;
        _filtre = classe;
        OnPropertyChanged(nameof(FiltreTous)); OnPropertyChanged(nameof(FiltreStandard)); OnPropertyChanged(nameof(FiltreVip));
        LibererMesSieges();
        DepartChoisi = null;
        ChargerJour();
    }

    /// <summary>Aucun voyage à vendre ce jour-là (le chef d'agence n'a rien programmé, ou tout est déjà parti).</summary>
    public bool AucunDepart => Departs.Count == 0;
    public bool PlanVisible => DepartChoisi != null;

    private void ChangerJour(int decalage)
    {
        LibererMesSieges();
        _jour = _jour.AddDays(decalage);
        OnPropertyChanged(nameof(JourTexte));
        DepartChoisi = null;
        ChargerJour();
    }

    /// <summary>Charge les voyages du jour et sélectionne le premier qui est encore en vente.</summary>
    private void ChargerJour()
    {
        ChargerDeparts();
        var premier = Departs.FirstOrDefault(d => d.Depart.Statut == StatutDepart.Ouvert && !d.Depart.Complet) ?? Departs.FirstOrDefault();
        if (premier != null) ChoisirDepart(premier);
        else
        {
            DepartChoisi = null;
            Sieges.Clear();
            OnPropertyChanged(nameof(TitrePlan)); OnPropertyChanged(nameof(LibelleDepart)); OnPropertyChanged(nameof(PlanVisible));
            RecalculerTotal();
        }
    }

    private DepartItem? _departChoisi;
    public DepartItem? DepartChoisi { get => _departChoisi; private set => Changer(ref _departChoisi, value); }

    /// <summary>Nombre de colonnes du plan : 5 pour un car 2+2 (avec l'allée), 4 pour un bus VIP 2+1.</summary>
    private int _colonnes = 5;
    public int Colonnes { get => _colonnes; private set => Changer(ref _colonnes, value); }

    public string TitrePlan => DepartChoisi == null ? "" : $"{DepartChoisi.Vehicule} · {DepartChoisi.Depart.Capacite} places" + (EstVip ? " · sièges larges 2+1" : "");
    public bool EstVip => DepartChoisi?.Depart.Classe == Classe.Vip;
    public string LibelleDepart => DepartChoisi == null ? "" : $"{DepartChoisi.Heure} · {DepartChoisi.Ligne}";

    private string _message = "";
    public string Message { get => _message; set => Changer(ref _message, value); }

    private bool _messageOk;
    public bool MessageOk { get => _messageOk; set => Changer(ref _messageOk, value); }

    private string _compteARebours = "";
    public string CompteARebours { get => _compteARebours; private set => Changer(ref _compteARebours, value); }

    private MoyenPaiement _moyen = MoyenPaiement.Especes;
    public bool Especes { get => _moyen == MoyenPaiement.Especes; set { if (value) ChangerMoyen(MoyenPaiement.Especes); } }
    public bool OrangeMoney { get => _moyen == MoyenPaiement.OrangeMoney; set { if (value) ChangerMoyen(MoyenPaiement.OrangeMoney); } }
    public bool MtnMomo { get => _moyen == MoyenPaiement.MtnMomo; set { if (value) ChangerMoyen(MoyenPaiement.MtnMomo); } }

    private void ChangerMoyen(MoyenPaiement m)
    {
        _moyen = m;
        OnPropertyChanged(nameof(Especes)); OnPropertyChanged(nameof(OrangeMoney)); OnPropertyChanged(nameof(MtnMomo));
    }

    // Le récapitulatif (recalculé à chaque changement)
    /// <summary>Prix d'un billet après la promotion en cours (la fidélité ne s'applique qu'au billet du client, voir plus bas).</summary>
    public int PrixUnitaire
    {
        get
        {
            if (DepartChoisi == null) return 0;
            int prix = Tarifs.PrixBillet(DepartChoisi.Depart.Ligne!, DepartChoisi.Depart.Classe);
            return Tarifs.PrixRemise(prix, _promo?.Pourcent ?? 0);
        }
    }

    /// <summary>
    /// >>> FONCTIONNALITE : PROMOTION AUTOMATIQUE — plus de code promo : la meilleure promotion en cours
    /// pour ce voyage (bonne ligne, bonne classe, bonnes dates) s'applique toute seule.
    /// </summary>
    private Promotion? _promo;
    private string _messagePromo = "";
    public string MessagePromo { get => _messagePromo; private set => Changer(ref _messagePromo, value); }
    private void VerifierPromo()
    {
        _promo = DepartChoisi == null ? null : Session.Communication.PromoAuto(DepartChoisi.Depart, DateTime.Now);
        MessagePromo = _promo == null ? "" : $"Promotion « {_promo.Libelle} » appliquée automatiquement : -{_promo.Pourcent} % sur chaque billet.";
        RecalculerTotal();
    }

    // >>> FONCTIONNALITE : FIDÉLITÉ — la caisse reconnaît le client (téléphone, CNI ou nom du 1er passager) :
    // pas besoin qu'il le signale, sa réduction (-50 % ou voyage gratuit) s'affiche et s'applique toute seule.
    private ClientReconnu? _reconnu;
    private void CalculerFidelite()
    {
        var p = Passagers.FirstOrDefault();
        _reconnu = p == null ? null : Session.Clients.Reconnaitre(p.Telephone, p.Cni, p.Nom);
    }
    public bool EstReconnu => _reconnu != null;
    public string TitreReconnu => _reconnu == null ? "" : $"Client reconnu : {_reconnu.Nom} · {_reconnu.Points} points";
    public string MessageFidelite => _reconnu == null ? ""
        : _reconnu.Remise == 100 ? "Ce voyage est GRATUIT (palier fidélité). À dire au client."
        : _reconnu.Remise > 0 ? $"Ce voyage est à -{_reconnu.Remise} % (palier fidélité). À dire au client."
        : Tarifs.MessageFidelite(_reconnu.Points, _regles);
    /// <summary>La réduction fidélité, sur le billet du client seulement (le 1er passager).</summary>
    public int RemiseFidelite => _reconnu == null || Passagers.Count == 0 ? 0 : PrixUnitaire - Tarifs.PrixRemise(PrixUnitaire, _reconnu.Remise);
    public bool ARemiseFidelite => RemiseFidelite > 0;
    public string LigneFidelite => _reconnu == null ? "" : _reconnu.Remise == 100 ? "Fidélité · voyage gratuit" : $"Fidélité · -{_reconnu.Remise} %";
    public string MontantFidelite => "-" + Tarifs.Fcfa(RemiseFidelite);
    public int TotalBagages => Passagers.Sum(p => p.PoidsBagage is double kg ? Tarifs.FraisBagage(kg, _regles) : 0);
    public int Total => PrixUnitaire * Passagers.Count - RemiseFidelite + TotalBagages;
    public string LigneBillets => $"{Passagers.Count} billet(s) {(EstVip ? "VIP" : "Standard")} × {Tarifs.Fcfa(PrixUnitaire)}";
    public string MontantBillets => Tarifs.Fcfa(PrixUnitaire * Passagers.Count);
    public string LigneBagages => $"Bagages au-delà de {_regles.FranchiseBagageKg} kg";
    public string MontantBagages => Tarifs.Fcfa(TotalBagages);
    public string MontantTotal => Tarifs.Fcfa(Total);
    public bool AucunSiege => Passagers.Count == 0;

    private void RecalculerTotal()
    {
        CalculerFidelite();
        foreach (var n in new[] { nameof(MessageFidelite), nameof(EstReconnu), nameof(TitreReconnu), nameof(RemiseFidelite), nameof(ARemiseFidelite),
                                  nameof(LigneFidelite), nameof(MontantFidelite),
                                  nameof(PrixUnitaire), nameof(TotalBagages), nameof(Total), nameof(LigneBillets), nameof(MontantBillets),
                                  nameof(MontantBagages), nameof(MontantTotal), nameof(AucunSiege), nameof(EstVip) })
            OnPropertyChanged(n);
    }

    // ------------------------------------------------------------------
    // Actions
    // ------------------------------------------------------------------

    private void ChargerDeparts()
    {
        int? choisi = DepartChoisi?.Depart.Id;
        Departs.Clear();
        // Seulement les voyages qui ne sont pas encore partis (on ne vend pas un car déjà sur la route)
        foreach (var d in Session.Departs.DuJour(Session.Utilisateur!.AgenceId, _jour)
                     .Where(d => d.DateHeure > DateTime.Now && (_filtre == null || d.Classe == _filtre)))
        {
            var item = new DepartItem(d) { Choisi = d.Id == choisi };
            Departs.Add(item);
            if (d.Id == choisi) _departChoisi = item;
        }
        OnPropertyChanged(nameof(AucunDepart));
    }

    private void ChoisirDepart(DepartItem d)
    {
        if (DepartChoisi != null && DepartChoisi.Depart.Id != d.Depart.Id) LibererMesSieges();
        foreach (var x in Departs) x.Choisi = x == d;
        DepartChoisi = d;
        Colonnes = PlanDuCar.Colonnes(d.Depart.Vehicule!);
        Sieges.Clear();
        foreach (var c in PlanDuCar.Cases(d.Depart.Vehicule!))
            Sieges.Add(new SiegeItem { Numero = c.Numero, EstAllee = c.EstAllee });
        MettreAJourSieges();
        OnPropertyChanged(nameof(TitrePlan)); OnPropertyChanged(nameof(LibelleDepart)); OnPropertyChanged(nameof(PlanVisible));
        VerifierPromo();
        Message = "";
    }

    /// <summary>Relit l'état des places dans la base (un autre guichet a peut-être vendu entre-temps).</summary>
    private void MettreAJourSieges()
    {
        if (DepartChoisi == null) return;
        var places = Session.Departs.Places(DepartChoisi.Depart.Id).ToDictionary(p => p.Numero);
        var miens = Passagers.Select(p => p.Siege).ToHashSet();
        foreach (var s in Sieges.Where(s => s.EstSiege))
        {
            if (!places.TryGetValue(s.Numero, out var p)) continue;
            s.Etat = p.Statut switch
            {
                StatutPlace.Vendu => "Vendu",
                StatutPlace.Verrouille when p.VerrouilleePar == Moi && miens.Contains(s.Numero) => "Choisi",
                StatutPlace.Verrouille => "Verrouille",
                _ => "Libre"
            };
        }
    }

    private void CliquerSiege(SiegeItem s)
    {
        if (DepartChoisi == null || s.EstAllee) return;
        int departId = DepartChoisi.Depart.Id;
        switch (s.Etat)
        {
            case "Choisi":   // re-clic = je rends le siège
                Session.Vente.Liberer(departId, s.Numero, Moi);
                var p = Passagers.FirstOrDefault(x => x.Siege == s.Numero);
                if (p != null) Passagers.Remove(p);
                s.Etat = "Libre";
                break;
            case "Libre":
                if (Session.Vente.Verrouiller(departId, s.Numero, Moi, DateTime.Now))
                {
                    var nouveau = new PassagerItem(s.Numero, RecalculerTotal);
                    // Réservation de groupe : on recopie le téléphone du premier passager (souvent le même payeur)
                    if (Passagers.Count > 0) nouveau.Telephone = Passagers[0].Telephone;
                    int i = 0;
                    while (i < Passagers.Count && Passagers[i].Siege < s.Numero) i++;
                    Passagers.Insert(i, nouveau);
                    _finVerrou ??= DateTime.Now.AddMinutes(_regles.DureeVerrouMinutes);
                    s.Etat = "Choisi";
                    Message = "";
                }
                else
                {
                    Message = $"Le siège {s.Numero} vient d'être pris par un autre guichet.";
                    MessageOk = false;
                    MettreAJourSieges();
                }
                break;
            case "Verrouille":
                Message = $"Le siège {s.Numero} est en cours de paiement à un autre guichet.";
                MessageOk = false;
                break;
            default:
                Message = $"Le siège {s.Numero} est déjà vendu.";
                MessageOk = false;
                break;
        }
        if (Passagers.Count == 0) _finVerrou = null;
        RecalculerTotal();
    }

    /// <summary>Fin du verrou de 15 min (le premier siège choisi fixe le délai).</summary>
    private DateTime? _finVerrou;

    private void TicTac()
    {
        if (_finVerrou is not DateTime fin) { CompteARebours = ""; return; }
        var reste = fin - DateTime.Now;
        if (reste <= TimeSpan.Zero)
        {
            LibererMesSieges();
            Message = $"Délai de {_regles.DureeVerrouMinutes} minutes dépassé : les sièges ont été libérés.";
            MessageOk = false;
            return;
        }
        CompteARebours = $"{(int)reste.TotalMinutes:00}:{reste.Seconds:00}";
    }

    /// <summary>Toutes les 5 s : le « Système » libère les verrous expirés, et on relit départs + sièges.</summary>
    private void Rafraichir()
    {
        Session.Vente.LibererExpirees(DateTime.Now);
        int? avant = DepartChoisi?.Depart.Id;
        ChargerDeparts();
        // Le voyage choisi a disparu (parti, supprimé par le chef) : on passe au suivant
        if (avant != null && Departs.All(d => d.Depart.Id != avant))
        {
            LibererMesSieges();
            DepartChoisi = null;
            ChargerJour();
            return;
        }
        MettreAJourSieges();
    }

    private void LibererMesSieges()
    {
        if (DepartChoisi != null)
            foreach (var p in Passagers) Session.Vente.Liberer(DepartChoisi.Depart.Id, p.Siege, Moi);
        Passagers.Clear();
        _finVerrou = null;
        CompteARebours = "";
        MettreAJourSieges();
        RecalculerTotal();
    }

    private void Encaisser()
    {
        if (DepartChoisi == null) return;
        var depart = DepartChoisi.Depart;
        // Orange Money / MoMo : le client confirme avec son code secret (comme sur son téléphone)
        if (Passagers.Count > 0 && !Views.CodeSecretWindow.Confirmer(_moyen, Total, Passagers[0].Telephone))
        {
            Message = "Paiement annulé : le client n'a pas confirmé avec son code secret.";
            MessageOk = false;
            return;
        }
        var demande = new VenteDemande(depart.Id, Moi, _moyen, "Guichet",
            Passagers.Select(p => new PassagerDemande(p.Siege, p.Nom, p.Telephone, p.Cni,
                p.PoidsBagage is double kg ? new[] { kg } : Array.Empty<double>())).ToList(), ClientId: _reconnu?.Id);

        var resultat = Session.Vente.Vendre(demande, DateTime.Now);
        if (!resultat.Ok)
        {
            Message = resultat.Erreur;
            MessageOk = false;
            MettreAJourSieges();
            return;
        }

        string? fichier = null;
        try
        {
            fichier = BilletPdf.Generer(depart, resultat.Billets, resultat.Bagages, Session.Utilisateur!.Nom, _moyen);
            BilletPdf.Ouvrir(fichier);
        }
        catch (Exception ex)
        {
            Message = $"Vente enregistrée, mais le PDF n'a pas pu être créé : {ex.Message}";
            MessageOk = false;
        }

        if (fichier != null)
        {
            Message = $"Vente enregistrée · {Tarifs.Fcfa(resultat.Reservation!.Montant)} · code(s) d'embarquement : " +
                      $"{string.Join(", ", resultat.Billets.Select(b => depart.CodeEmbarquement(b.Siege)))}. Billet(s) PDF ouvert(s).";
            MessageOk = true;
        }
        Passagers.Clear();
        _finVerrou = null;
        CompteARebours = "";
        ChargerDeparts();
        MettreAJourSieges();
        RecalculerTotal();
    }

    /// <summary>Quand on quitte le guichet : on rend les sièges verrouillés et on arrête les minuteries.</summary>
    public void Fermer()
    {
        _seconde.Stop();
        _rafraichir.Stop();
        Session.Surveillance.DonneesModifiees -= Rafraichir;
        LibererMesSieges();
    }

    /// <summary>Ouvre la webcam, lit la CNI et remplit le nom et le numéro du passager (le caissier vérifie).</summary>
    private void ScannerCni(PassagerItem passager)
    {
        var fenetre = Views.ScanCniWindow.Creer();
        if (fenetre.ShowDialog() != true) return;
        if (fenetre.NomLu != "") passager.Nom = fenetre.NomLu;
        if (fenetre.CniLue != "") passager.Cni = fenetre.CniLue;
        Message = $"CNI lue pour le siège {passager.Siege:00} : vérifiez le nom et le numéro.";
    }
}
