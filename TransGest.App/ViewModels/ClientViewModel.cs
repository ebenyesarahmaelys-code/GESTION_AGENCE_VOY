using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Un voyage proposé au client dans les résultats de recherche.</summary>
public class OffreItem
{
    public Depart Depart { get; }
    public OffreItem(Depart d) => Depart = d;
    public string Heure => Depart.DateHeure.ToString("HH:mm");
    public string Arrivee => Langue.T("arrivée vers ", "arrives around ") + Depart.DateHeure.AddMinutes(Depart.Ligne!.DureeMinutes).ToString("HH:mm");
    public string Classe => Depart.Classe == Core.Models.Classe.Vip ? Langue.T("VIP · sièges larges 2+1", "VIP · wide seats 2+1") : "Standard · 2+2";
    public bool EstVip => Depart.Classe == Core.Models.Classe.Vip;
    /// <summary>La promotion en cours sur ce voyage (déjà déduite du prix affiché).</summary>
    public Promotion? Promo { get; init; }
    public string Prix => Tarifs.Fcfa(Tarifs.PrixRemise(Tarifs.PrixBillet(Depart.Ligne!, Depart.Classe), Promo?.Pourcent ?? 0));
    public string PrixAvant => Tarifs.Fcfa(Tarifs.PrixBillet(Depart.Ligne!, Depart.Classe));
    public bool APromo => Promo != null;
    public string TextePromo => Promo == null ? "" : $"promo -{Promo.Pourcent} % incluse";
    public string Bouton => Complet ? Langue.T("Liste d'attente", "Waiting list") : Langue.T("Choisir mon siège", "Choose my seat");
    public int Restantes => Depart.Capacite - Depart.PlacesOccupees;
    public string Places => Restantes == 0 ? Langue.T("Complet", "Full") : Restantes <= 5
        ? Langue.T($"Plus que {Restantes} place(s)", $"Only {Restantes} seat(s) left") : Langue.T($"{Restantes} places libres", $"{Restantes} free seats");
    public bool Complet => Restantes == 0;
    public string Car => $"{Depart.Vehicule!.Modele} · V{Depart.Vague}";
}

/// <summary>Un jour de la bande des 7 jours (avec le nombre de départs).</summary>
public record JourItem(DateTime Date, int Departs, bool Choisi)
{
    public string Libelle => Date.ToString("ddd d MMM");
    public string Nombre => Departs == 0 ? Langue.T("aucun départ", "no trip") : Langue.T($"{Departs} départ(s)", $"{Departs} trip(s)");
    public bool Aucun => Departs == 0;
}

/// <summary>Une proposition quand il n'y a aucun départ : un autre jour, ou une autre destination le même jour.</summary>
public record PropositionItem(string Titre, string Detail, string Bouton, DateTime Jour, Agence? Arrivee);

/// <summary>Une destination proposée sur l'accueil (une ligne du réseau, avec son prix de départ).</summary>
public record DestinationItem(Ligne Ligne, string Titre, string Prix, string Duree);

/// <summary>Un billet dans « Mes voyages ».</summary>
public class MonVoyageItem
{
    public VoyageClient Voyage { get; }
    public MonVoyageItem(VoyageClient v) => Voyage = v;
    public string Numero => Voyage.Numero;
    public string Trajet => Voyage.Trajet + (Voyage.Classe == Classe.Vip ? " · VIP" : "");
    public string Quand => Voyage.Depart.ToString("dddd dd/MM/yyyy · HH:mm");
    public string Detail => Langue.T($"Siège {Voyage.Siege:00}", $"Seat {Voyage.Siege:00}") + $" · {Voyage.Passager} · {Tarifs.Fcfa(Voyage.Prix)} · " +
        (Voyage.Canal == "EnLigne" ? Langue.T("acheté en ligne", "bought online") : Langue.T("acheté au guichet", "bought at the counter"));
    public string Code => (Voyage.Code == "" ? "" : $"Code de réservation : {Voyage.Code} · ") + $"Code d'embarquement : {Voyage.CodeEmbarquement}";
    /// <summary>Le client peut annuler lui-même un achat en ligne (remboursement sur son mobile money).</summary>
    public bool PeutAnnuler => Voyage.Canal == "EnLigne" && Voyage.Statut == StatutBillet.Valide && AVenir;
    public bool AVenir => Voyage.Depart > DateTime.Now;
    public string Etat => Voyage.Statut switch
    {
        StatutBillet.Utilise => Langue.T("VOYAGE EFFECTUÉ", "TRIP TAKEN"),
        StatutBillet.Annule => Langue.T("ANNULÉ", "CANCELLED"),
        StatutBillet.Reporte => Langue.T("REPORTÉ", "RESCHEDULED"),
        _ => !AVenir ? Langue.T("NON UTILISÉ", "NOT USED") : Voyage.Confirmee ? Langue.T("À VENIR", "UPCOMING") : Langue.T("À CONFIRMER AU GUICHET", "TO CONFIRM AT THE COUNTER")
    };
    public bool PeutTelecharger => Voyage.Statut == StatutBillet.Valide && AVenir;
    // Pour la liste « Mes derniers voyages » de l'accueil
    public string DateCourte => Voyage.Depart.ToString("dd MMM");
    public string ClasseTexte => Voyage.Classe == Classe.Vip ? "VIP" : "Standard";
    public string EtatCourt => Voyage.Statut == StatutBillet.Annule ? Langue.T("Annulé", "Cancelled") : Langue.T("Effectué", "Taken");
}

/// <summary>
/// L'ESPACE CLIENT : se connecter (ou créer son compte), RÉSERVER EN LIGNE (rechercher, choisir ses sièges
/// bloqués 15 min, payer par mobile money, recevoir ses e-billets PDF), retrouver ses voyages, voir ses points fidélité.
/// </summary>
public class ClientViewModel : ViewModelBase
{
    private readonly DispatcherTimer _seconde = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Parametres _regles = Session.Parametres.Lire();

    public ClientViewModel()
    {
        ConnexionCommand = new Commande(Connexion);
        InscriptionCommand = new Commande(Inscription);
        BasculerInscriptionCommand = new Commande(() => { ModeInscription = !ModeInscription; MessageConnexion = ""; });
        DeconnexionCommand = new Commande(Deconnexion);
        RechercherCommand = new Commande(Rechercher);
        JourPrecedentCommand = new Commande(() => ChangerJour(-1), () => _jour > DateTime.Today);
        JourSuivantCommand = new Commande(() => ChangerJour(+1), () => _jour < DateTime.Today.AddDays(60));
        ChoisirOffreCommand = new Commande(p => { if (p is OffreItem o) { if (o.Complet) InscrireAttente(o); else ChoisirOffre(o); } });
        ChoisirJourCommand = new Commande(p => { if (p is JourItem j) { _jour = j.Date; OnPropertyChanged(nameof(JourTexte)); Rechercher(); } });
        PropositionCommand = new Commande(p => { if (p is PropositionItem x) Proposition(x); });
        AvertirCommand = new Commande(Avertir);
        SiegeCommand = new Commande(p => { if (p is SiegeItem s) CliquerSiege(s); });
        RetourRechercheCommand = new Commande(() => { LibererSieges(); Etape = 1; });
        VersPaiementCommand = new Commande(VersPaiement, () => Passagers.Count > 0);
        RetourSiegesCommand = new Commande(() => Etape = 2);
        PayerCommand = new Commande(Payer, () => !_paiementEnCours);
        NouvelleReservationCommand = new Commande(() => { Etape = 1; Rechercher(); });
        TelechargerCommand = new Commande(p => { if (p is MonVoyageItem v) Telecharger(v); });
        AnnulerCommand = new Commande(p => { if (p is MonVoyageItem v) AnnulerVoyage(v); });
        TelechargerAchatCommand = new Commande(TelechargerAchat);
        ChoisirDestinationCommand = new Commande(p => { if (p is DestinationItem d) ChoisirDestination(d); });
        AllerReserverCommand = new Commande(() => DemandeOnglet?.Invoke("Reserver"));
        SuivreCommand = new Commande(() => DemandeOnglet?.Invoke("Carte"));
        BilletProchainCommand = new Commande(() => { if (_prochain != null) Telecharger(_prochain); });
        AnnulerProchainCommand = new Commande(() => { if (_prochain is { PeutAnnuler: true }) AnnulerVoyage(_prochain); });
        VoirDepartsCommand = new Commande(() => { LibererSieges(); Etape = 1; Rechercher(); DemandeOnglet?.Invoke("Reserver"); });
        ReprendreTrajetCommand = new Commande(ReprendreTrajet);
        Destinations = Session.Planning.Lignes()
            .Select(l => new DestinationItem(l, l.ToString(), "dès " + Tarifs.Fcfa(l.PrixStandard), $"{l.DureeMinutes / 60} h {l.DureeMinutes % 60:00}"))
            .ToList();

        Agences = Session.Admin.Agences();
        _depart = Agences.FirstOrDefault();
        _arrivee = Agences.Skip(1).FirstOrDefault();
        _seconde.Tick += (_, _) => TicTac();
        _seconde.Start();
        Session.Surveillance.DonneesModifiees += SurModification;
    }

    /// <summary>
    /// Ce que font les employés apparaît chez le client : nouveau voyage programmé par le chef, places vendues
    /// au guichet, embarquement scanné par le contrôleur, tarif changé par l'admin…
    /// </summary>
    private void SurModification()
    {
        OnPropertyChanged(nameof(Promos)); OnPropertyChanged(nameof(APromos));
        if (Session.Client == null) return;
        if (Etape == 1) Rechercher();
        if (Etape == 2) MettreAJourSieges();
        ChargerMesVoyages();
    }

    // ==================================================================
    // Connexion / inscription
    // ==================================================================

    public ICommand ConnexionCommand { get; }
    public ICommand InscriptionCommand { get; }
    public ICommand BasculerInscriptionCommand { get; }
    public ICommand DeconnexionCommand { get; }

    public bool Connecte => Session.Client != null;
    public bool NonConnecte => Session.Client == null;
    public string NomClient => Session.Client?.Nom ?? "";

    private bool _modeInscription;
    public bool ModeInscription { get => _modeInscription; set { if (Changer(ref _modeInscription, value)) OnPropertyChanged(nameof(ModeConnexion)); } }
    public bool ModeConnexion => !_modeInscription;

    private string _tel = "", _nom = "", _cni = "", _email = "", _messageConnexion = "";
    public string Telephone { get => _tel; set => Changer(ref _tel, value); }
    public string Nom { get => _nom; set => Changer(ref _nom, value); }
    public string Cni { get => _cni; set => Changer(ref _cni, value); }
    public string Email { get => _email; set => Changer(ref _email, value); }
    public string MessageConnexion { get => _messageConnexion; private set => Changer(ref _messageConnexion, value); }

    /// <summary>Le mot de passe vient du PasswordBox (pas de binding possible : la vue le passe en paramètre).</summary>
    private void Connexion(object? p)
    {
        var client = Session.Clients.Connecter(Telephone, p as string ?? "");
        if (client == null) { MessageConnexion = Langue.T("Téléphone ou mot de passe incorrect.", "Wrong phone number or password."); return; }
        Entrer(client);
    }

    private void Inscription(object? p)
    {
        string motDePasse = p as string ?? "";
        string? erreur = Session.Clients.Inscrire(Nom, Telephone, Cni, Email, motDePasse);
        if (erreur != null) { MessageConnexion = erreur; return; }
        Entrer(Session.Clients.Connecter(Telephone, motDePasse)!);
    }

    private void Entrer(Client client)
    {
        Session.Client = client;
        MessageConnexion = "";
        foreach (var n in new[] { nameof(Connecte), nameof(NonConnecte), nameof(NomClient) }) OnPropertyChanged(n);
        Etape = 1;
        Rechercher();
        ChargerMesVoyages();
    }

    private void Deconnexion()
    {
        LibererSieges();
        Session.Client = null;
        Offres.Clear(); MesVoyages.Clear();
        foreach (var n in new[] { nameof(Connecte), nameof(NonConnecte), nameof(NomClient) }) OnPropertyChanged(n);
    }

    private int Verrou => -(Session.Client?.Id ?? 0);   // verrous des clients en négatif

    // ==================================================================
    // Réserver : 1 recherche · 2 sièges · 3 paiement · 4 confirmation
    // ==================================================================

    private int _etape = 1;
    public int Etape
    {
        get => _etape;
        set { if (Changer(ref _etape, value)) foreach (var n in new[] { nameof(Etape1), nameof(Etape2), nameof(Etape3), nameof(Etape4) }) OnPropertyChanged(n); }
    }
    public bool Etape1 => Etape == 1;
    public bool Etape2 => Etape == 2;
    public bool Etape3 => Etape == 3;
    public bool Etape4 => Etape == 4;

    // ---------------- 1. Recherche ----------------
    public ICommand RechercherCommand { get; }
    public ICommand JourPrecedentCommand { get; }
    public ICommand JourSuivantCommand { get; }
    public ICommand ChoisirOffreCommand { get; }

    public List<Agence> Agences { get; }
    private Agence? _depart, _arrivee;
    public Agence? VilleDepart { get => _depart; set { if (Changer(ref _depart, value)) Rechercher(); } }
    public Agence? VilleArrivee { get => _arrivee; set { if (Changer(ref _arrivee, value)) Rechercher(); } }

    private DateTime _jour = DateTime.Today;
    public string JourTexte =>
        (_jour == DateTime.Today ? Langue.T("Aujourd'hui", "Today") : _jour == DateTime.Today.AddDays(1) ? Langue.T("Demain", "Tomorrow") : _jour.ToString("dddd")) + " · " + _jour.ToString("dd/MM/yyyy");
    private void ChangerJour(int d) { _jour = _jour.AddDays(d); OnPropertyChanged(nameof(JourTexte)); Rechercher(); }

    public ObservableCollection<OffreItem> Offres { get; } = new();
    private string _messageRecherche = "";
    public string MessageRecherche { get => _messageRecherche; private set => Changer(ref _messageRecherche, value); }

    // Classe souhaitée : toutes, Standard ou VIP
    private Classe? _classe;
    public bool ToutesClasses { get => _classe == null; set { if (value) ChoisirClasse(null); } }
    public bool SeulementStandard { get => _classe == Classe.Standard; set { if (value) ChoisirClasse(Classe.Standard); } }
    public bool SeulementVip { get => _classe == Classe.Vip; set { if (value) ChoisirClasse(Classe.Vip); } }
    private void ChoisirClasse(Classe? c)
    {
        _classe = c;
        OnPropertyChanged(nameof(ToutesClasses)); OnPropertyChanged(nameof(SeulementStandard)); OnPropertyChanged(nameof(SeulementVip));
        Rechercher();
    }

    private void Rechercher()
    {
        Offres.Clear();
        Propositions.Clear();
        Jours.Clear();
        if (VilleDepart == null || VilleArrivee == null) { MessageRecherche = Langue.T("Choisissez la ville de départ et la ville d'arrivée.", "Choose where you leave from and where you are going."); MajRecherche(); return; }
        if (VilleDepart.Id == VilleArrivee.Id) { MessageRecherche = Langue.T("La ville d'arrivée doit être différente de la ville de départ.", "The destination must be different from the departure city."); MajRecherche(); return; }
        Session.Vente.LibererExpirees(DateTime.Now);
        foreach (var d in Session.Clients.Rechercher(VilleDepart.Id, VilleArrivee.Id, _jour, DateTime.Now).Where(d => _classe == null || d.Classe == _classe))
            Offres.Add(new OffreItem(d) { Promo = Session.Communication.PromoAuto(d, DateTime.Now) });

        // La bande des 7 jours : le nombre de départs sous chaque date
        var debut = _jour.AddDays(-3) < DateTime.Today ? DateTime.Today : _jour.AddDays(-3);
        for (int i = 0; i < 7; i++)
        {
            var j = debut.AddDays(i);
            Jours.Add(new JourItem(j, Session.Clients.CompterDeparts(VilleDepart.Id, VilleArrivee.Id, j, DateTime.Now), j == _jour));
        }

        MessageRecherche = Offres.Count == 0
            ? Langue.T($"Aucun départ {VilleDepart.Ville} → {VilleArrivee.Ville} le {_jour:dddd d MMMM}.", $"No {VilleDepart.Ville} → {VilleArrivee.Ville} trip on {_jour:dddd d MMMM}.")
            : Langue.T($"{Offres.Count} départ(s) {VilleDepart.Ville} → {VilleArrivee.Ville} le {_jour:dddd d MMMM}", $"{Offres.Count} trip(s) {VilleDepart.Ville} → {VilleArrivee.Ville} on {_jour:dddd d MMMM}");
        if (Offres.Count == 0) Proposer();
        MajRecherche();
    }

    /// <summary>Aucun départ : on propose les jours les plus proches qui ont des places, et les autres destinations ce jour-là.</summary>
    private void Proposer()
    {
        if (VilleDepart == null || VilleArrivee == null) return;
        foreach (int sens in new[] { -1, +1 })
            for (int k = 1; k <= 7; k++)
            {
                var j = _jour.AddDays(sens * k);
                if (j < DateTime.Today) break;
                var departs = Session.Clients.Rechercher(VilleDepart.Id, VilleArrivee.Id, j, DateTime.Now).Where(d => !d.Complet).ToList();
                if (departs.Count == 0) continue;
                int prix = departs.Min(d => Tarifs.PrixRemise(Tarifs.PrixBillet(d.Ligne!, d.Classe), Session.Communication.PromoAuto(d, DateTime.Now)?.Pourcent ?? 0));
                Propositions.Add(new PropositionItem($"{j:dddd d MMMM} · {(sens < 0 ? Langue.T("avant", "before") : Langue.T("après", "after"))}",
                    $"{departs.Count} départ(s) · premier à {departs[0].DateHeure:HH:mm} · dès {Tarifs.Fcfa(prix)}", Langue.T("Voir ces départs", "See these trips"), j, null));
                break;
            }
        foreach (var autre in Agences.Where(a => a.Id != VilleDepart.Id && a.Id != VilleArrivee.Id))
        {
            int n = Session.Clients.CompterDeparts(VilleDepart.Id, autre.Id, _jour, DateTime.Now);
            if (n > 0) Propositions.Add(new PropositionItem($"{VilleDepart.Ville} → {autre.Ville} · {Langue.T("ce jour-là", "that day")}",
                $"{n} départ(s)", Langue.T("Voir", "See"), _jour, autre));
        }
    }

    public ObservableCollection<JourItem> Jours { get; } = new();
    public ObservableCollection<PropositionItem> Propositions { get; } = new();
    public bool AucuneOffre => Offres.Count == 0 && VilleDepart != null && VilleArrivee != null && VilleDepart.Id != VilleArrivee.Id;
    public bool AOffres => Offres.Count > 0;
    public ICommand ChoisirJourCommand { get; private set; } = null!;
    public ICommand PropositionCommand { get; private set; } = null!;
    public ICommand AvertirCommand { get; private set; } = null!;
    private string _messageAttente = "";
    public string MessageAttente { get => _messageAttente; private set => Changer(ref _messageAttente, value); }
    private void MajRecherche()
    {
        OnPropertyChanged(nameof(AucuneOffre)); OnPropertyChanged(nameof(AOffres));
        MessageAttente = "";
    }

    private void Proposition(PropositionItem p)
    {
        if (p.Arrivee != null) { _arrivee = Agences.FirstOrDefault(a => a.Id == p.Arrivee.Id); OnPropertyChanged(nameof(VilleArrivee)); }
        _jour = p.Jour.Date;
        OnPropertyChanged(nameof(JourTexte));
        Rechercher();
    }

    private Ligne? LigneRecherchee => VilleDepart == null || VilleArrivee == null ? null
        : Destinations.Select(d => d.Ligne).FirstOrDefault(l => l.AgenceDepartId == VilleDepart.Id && l.AgenceArriveeId == VilleArrivee.Id);

    /// <summary>>>> LISTE D'ATTENTE : prévenu(e) dès qu'un départ est ajouté ce jour-là (aucun départ).</summary>
    private void Avertir()
    {
        if (Session.Client == null || LigneRecherchee is not Ligne ligne) return;
        MessageAttente = Session.Attente.Inscrire(Session.Client.Id, null, ligne.Id, _jour, false, DateTime.Now)
            ?? Langue.T("C'est noté : vous serez prévenu(e) (notification et e-mail) dès qu'un départ est ajouté ce jour-là.", "Done: you will be notified as soon as a trip is added that day.");
    }

    /// <summary>>>> LISTE D'ATTENTE : départ complet. Gratuit ; une place libérée est gardée 15 min pour le premier inscrit.</summary>
    private void InscrireAttente(OffreItem o)
    {
        if (Session.Client == null) return;
        var r1 = System.Windows.MessageBox.Show(
            $"Le départ de {o.Heure} est complet.\n\nVous inscrire en liste d'attente ? C'est gratuit : si une place se libère, elle vous est gardée 15 minutes et vous êtes prévenu(e) par notification et par e-mail.",
            "Liste d'attente", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
        if (r1 != System.Windows.MessageBoxResult.Yes) return;
        var r2 = System.Windows.MessageBox.Show(
            "Si aucune place ne se libère, voulez-vous qu'une place vous soit gardée sur le prochain départ qui a des places ?\n(Vous recevrez seulement la demande de paiement.)",
            "Liste d'attente", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
        MessageAttente = Session.Attente.Inscrire(Session.Client.Id, o.Depart.Id, o.Depart.LigneId, o.Depart.DateHeure, r2 == System.Windows.MessageBoxResult.Yes, DateTime.Now)
            ?? Langue.T($"Vous êtes inscrit(e) en liste d'attente pour le départ de {o.Heure}.", $"You are on the waiting list for the {o.Heure} trip.");
    }

    // ---------------- 2. Sièges + passagers ----------------
    public ICommand SiegeCommand { get; }
    public ICommand RetourRechercheCommand { get; }
    public ICommand VersPaiementCommand { get; }

    private OffreItem? _offre;
    public OffreItem? Offre { get => _offre; private set => Changer(ref _offre, value); }
    public ObservableCollection<SiegeItem> Sieges { get; } = new();
    public ObservableCollection<PassagerItem> Passagers { get; } = new();
    private int _colonnes = 5;
    public int Colonnes { get => _colonnes; private set => Changer(ref _colonnes, value); }
    public string TitreOffre => Offre == null ? "" : $"{Offre.Depart.Ligne} · {Offre.Depart.DateHeure:dddd dd/MM · HH:mm} · {Offre.Classe}";

    private string _messageSieges = "";
    public string MessageSieges { get => _messageSieges; private set => Changer(ref _messageSieges, value); }

    private void ChoisirOffre(OffreItem o)
    {
        LibererSieges();
        Offre = o;
        VerifierPromo();
        Colonnes = PlanDuCar.Colonnes(o.Depart.Vehicule!);
        Sieges.Clear();
        foreach (var c in PlanDuCar.Cases(o.Depart.Vehicule!)) Sieges.Add(new SiegeItem { Numero = c.Numero, EstAllee = c.EstAllee });
        MessageSieges = "";
        // Liste d'attente : une place gardée pour ce client sur ce départ est déjà à lui (il n'a plus qu'à payer)
        foreach (var p in Session.Departs.Places(o.Depart.Id).Where(p => p.Statut == StatutPlace.Verrouille && p.VerrouilleePar == Verrou && p.VerrouilleeJusqua > DateTime.Now))
        {
            var passager = new PassagerItem(p.Numero, RecalculerTotal) { Telephone = Session.Client!.Telephone };
            if (Passagers.Count == 0) { passager.Nom = Session.Client.Nom; passager.Cni = Session.Client.Cni; }
            Passagers.Add(passager);
            _finVerrou = p.VerrouilleeJusqua;
            MessageSieges = Langue.T($"Le siège {p.Numero:00} vous est gardé (liste d'attente) : il ne reste plus qu'à payer.", $"Seat {p.Numero:00} is held for you (waiting list): you just have to pay.");
        }
        MettreAJourSieges();
        OnPropertyChanged(nameof(TitreOffre));
        Etape = 2;
        RecalculerTotal();
    }

    private void MettreAJourSieges()
    {
        if (Offre == null) return;
        var places = Session.Departs.Places(Offre.Depart.Id).ToDictionary(p => p.Numero);
        var miens = Passagers.Select(p => p.Siege).ToHashSet();
        foreach (var s in Sieges.Where(s => s.EstSiege))
            if (places.TryGetValue(s.Numero, out var p))
                s.Etat = p.Statut switch
                {
                    StatutPlace.Vendu => "Vendu",
                    StatutPlace.Verrouille when p.VerrouilleePar == Verrou && miens.Contains(s.Numero) => "Choisi",
                    StatutPlace.Verrouille => "Verrouille",
                    _ => "Libre"
                };
    }

    private void CliquerSiege(SiegeItem s)
    {
        if (Offre == null || s.EstAllee) return;
        if (s.Etat == "Choisi")
        {
            Session.Vente.Liberer(Offre.Depart.Id, s.Numero, Verrou);
            var p = Passagers.FirstOrDefault(x => x.Siege == s.Numero);
            if (p != null) Passagers.Remove(p);
            s.Etat = "Libre";
        }
        else if (s.Etat == "Libre")
        {
            if (Passagers.Count >= 6) { MessageSieges = "6 places au maximum par réservation en ligne."; return; }
            if (!Session.Vente.Verrouiller(Offre.Depart.Id, s.Numero, Verrou, DateTime.Now))
            {
                MessageSieges = $"Le siège {s.Numero} vient d'être pris. Choisissez-en un autre.";
                MettreAJourSieges();
                return;
            }
            var client = Session.Client!;
            var passager = new PassagerItem(s.Numero, RecalculerTotal);
            if (Passagers.Count == 0) { passager.Nom = client.Nom; passager.Cni = client.Cni; }   // le 1er siège = le client lui-même
            passager.Telephone = client.Telephone;
            int i = 0;
            while (i < Passagers.Count && Passagers[i].Siege < s.Numero) i++;
            Passagers.Insert(i, passager);
            _finVerrou ??= DateTime.Now.AddMinutes(_regles.DureeVerrouMinutes);
            s.Etat = "Choisi";
            MessageSieges = "";
        }
        else MessageSieges = s.Etat == "Vendu" ? $"Le siège {s.Numero} est déjà vendu." : $"Le siège {s.Numero} est en cours de réservation.";
        if (Passagers.Count == 0) _finVerrou = null;
        RecalculerTotal();
    }

    private DateTime? _finVerrou;
    private string _compteARebours = "";
    public string CompteARebours { get => _compteARebours; private set => Changer(ref _compteARebours, value); }

    private void TicTac()
    {
        if (_prochain != null && DateTime.Now.Second == 0) { OnPropertyChanged(nameof(ProchainCompteARebours)); OnPropertyChanged(nameof(ProchainJour)); }
        if (_finVerrou is not DateTime fin) { CompteARebours = ""; return; }
        var reste = fin - DateTime.Now;
        if (reste <= TimeSpan.Zero)
        {
            LibererSieges();
            MessageSieges = $"Les {_regles.DureeVerrouMinutes} minutes sont écoulées : vos sièges ont été libérés. Choisissez à nouveau.";
            if (Etape == 3) Etape = 2;
            return;
        }
        CompteARebours = Langue.T("Sièges gardés pour vous encore ", "Seats held for you for ") + $"{(int)reste.TotalMinutes:00}:{reste.Seconds:00}";
        if (Etape == 2 && DateTime.Now.Second % 5 == 0) MettreAJourSieges();
    }

    private void LibererSieges()
    {
        if (Offre != null)
            foreach (var p in Passagers) Session.Vente.Liberer(Offre.Depart.Id, p.Siege, Verrou);
        Passagers.Clear();
        _finVerrou = null;
        CompteARebours = "";
        MettreAJourSieges();
        RecalculerTotal();
    }

    // ---------------- 3. Paiement ----------------
    public ICommand RetourSiegesCommand { get; }
    public ICommand PayerCommand { get; }

    /// <summary>
    /// Le total : chaque billet avec la promotion en cours, puis la fidélité sur le billet du client
    /// (-50 % au palier 1, gratuit au palier 2). Tout est automatique : plus de code promo à saisir.
    /// </summary>
    public int Total => Offre == null || Passagers.Count == 0 ? 0 : PrixApresPromo * Passagers.Count - RemiseFidelite;
    public int PrixNormal => Offre == null ? 0 : Tarifs.PrixBillet(Offre.Depart.Ligne!, Offre.Depart.Classe);
    public int PrixApresPromo => Tarifs.PrixRemise(PrixNormal, _promo?.Pourcent ?? 0);
    private int _remiseFidelitePourcent;
    public int RemiseFidelite => Passagers.Count == 0 ? 0 : PrixApresPromo - Tarifs.PrixRemise(PrixApresPromo, _remiseFidelitePourcent);

    private Promotion? _promo;
    private string _messagePromo = "";
    public string MessagePromo { get => _messagePromo; private set => Changer(ref _messagePromo, value); }
    /// <summary>La meilleure promotion en cours pour ce voyage, et la réduction fidélité du client : appliquées toutes seules.</summary>
    private void VerifierPromo()
    {
        _promo = Offre == null ? null : Session.Communication.PromoAuto(Offre.Depart, DateTime.Now);
        int points = Session.Client == null ? 0 : Session.Clients.Points(Session.Client.Id);
        _remiseFidelitePourcent = Tarifs.RemiseFidelite(points, _regles);
        var morceaux = new List<string>();
        if (_promo != null) morceaux.Add(Langue.T($"Promotion « {_promo.Libelle} » : -{_promo.Pourcent} %", $"Promotion “{_promo.Libelle}”: -{_promo.Pourcent} %"));
        if (_remiseFidelitePourcent == 100) morceaux.Add(Langue.T($"Bonne nouvelle : vous avez {points} points, ce voyage est gratuit.", $"Good news: you have {points} points, this trip is free."));
        else if (_remiseFidelitePourcent > 0) morceaux.Add(Langue.T($"Bonne nouvelle : vous avez {points} points, ce voyage est à -{_remiseFidelitePourcent} %.", $"Good news: you have {points} points, this trip is -{_remiseFidelitePourcent} %."));
        MessagePromo = string.Join("\n", morceaux);
        RecalculerTotal();
    }

    /// <summary>Les promotions en cours, affichées en bandeau à l'accueil.</summary>
    public string Promos => string.Join("   ·   ", Session.Communication.PromotionsEnCours(DateTime.Now).Select(p => $"{p.Libelle} : {p.Resume}"));
    public bool APromos => Promos != "";
    public string TotalTexte => Tarifs.Fcfa(Total);
    public string Recapitulatif => Offre == null ? "" : Langue.T($"{Passagers.Count} billet(s) · sièges ", $"{Passagers.Count} ticket(s) · seats ") + string.Join(", ", Passagers.Select(p => p.Siege.ToString("00")));
    // Le récapitulatif du paiement, ligne par ligne
    public string LigneBillets => $"{Passagers.Count} billet(s) × {Tarifs.Fcfa(PrixNormal)}";
    public string MontantBillets => Tarifs.Fcfa(PrixNormal * Passagers.Count);
    public bool APromo => _promo != null && Passagers.Count > 0;
    public string LignePromo => _promo == null ? "" : $"Promo « {_promo.Libelle} » -{_promo.Pourcent} %";
    public string MontantPromo => "-" + Tarifs.Fcfa((PrixNormal - PrixApresPromo) * Passagers.Count);
    public bool AFidelite => RemiseFidelite > 0;
    public string LigneFidelite => _remiseFidelitePourcent == 100 ? Langue.T("Fidélité · voyage gratuit", "Loyalty · free trip") : Langue.T($"Fidélité -{_remiseFidelitePourcent} %", $"Loyalty -{_remiseFidelitePourcent} %");
    public string MontantFidelite => "-" + Tarifs.Fcfa(RemiseFidelite);
    private void RecalculerTotal()
    {
        foreach (var n in new[] { nameof(Total), nameof(TotalTexte), nameof(Recapitulatif), nameof(PrixNormal), nameof(PrixApresPromo), nameof(RemiseFidelite),
                                  nameof(LigneBillets), nameof(MontantBillets), nameof(APromo), nameof(LignePromo), nameof(MontantPromo),
                                  nameof(AFidelite), nameof(LigneFidelite), nameof(MontantFidelite) })
            OnPropertyChanged(n);
    }

    private MoyenPaiement _moyen = MoyenPaiement.OrangeMoney;
    public bool OrangeMoney { get => _moyen == MoyenPaiement.OrangeMoney; set { if (value) { _moyen = MoyenPaiement.OrangeMoney; OnPropertyChanged(nameof(MtnMomo)); } } }
    public bool MtnMomo { get => _moyen == MoyenPaiement.MtnMomo; set { if (value) { _moyen = MoyenPaiement.MtnMomo; OnPropertyChanged(nameof(OrangeMoney)); } } }
    private string _numeroPaiement = "";
    public string NumeroPaiement { get => _numeroPaiement; set => Changer(ref _numeroPaiement, value); }
    private string _messagePaiement = "";
    public string MessagePaiement { get => _messagePaiement; private set => Changer(ref _messagePaiement, value); }
    private bool _paiementEnCours;
    public bool PaiementEnCours { get => _paiementEnCours; private set => Changer(ref _paiementEnCours, value); }

    private void VersPaiement()
    {
        foreach (var p in Passagers)
            if (string.IsNullOrWhiteSpace(p.Nom)) { MessageSieges = $"Indiquez le nom du passager du siège {p.Siege}."; return; }
        NumeroPaiement = Session.Client!.Telephone;
        MessagePaiement = "";
        Etape = 3;
    }

    /// <summary>
    /// Paiement mobile money SIMULÉ (pas de vraie banque dans le projet) : on attend 2 s comme si le client validait
    /// sur son téléphone, puis la vente est enregistrée exactement comme au guichet (même transaction).
    /// </summary>
    private async void Payer()
    {
        if (Offre == null) return;
        if (!System.Text.RegularExpressions.Regex.IsMatch(DepotClients.Normaliser(NumeroPaiement), @"^6\d{8}$"))
        { MessagePaiement = "Numéro mobile money invalide (9 chiffres commençant par 6)."; return; }

        // Le client confirme le paiement avec son code secret Orange Money / MoMo
        if (!Views.CodeSecretWindow.Confirmer(_moyen, Total, NumeroPaiement))
        { MessagePaiement = Langue.T("Paiement annulé.", "Payment cancelled."); return; }

        PaiementEnCours = true;
        MessagePaiement = Langue.T($"Code accepté. Paiement de {TotalTexte} en cours…", $"Code accepted. Paying {TotalTexte}…");
        await Task.Delay(2000);

        var client = Session.Client!;
        var demande = new VenteDemande(Offre.Depart.Id, null, _moyen, "EnLigne",
            Passagers.Select(p => new PassagerDemande(p.Siege, p.Nom, p.Telephone, p.Cni, Array.Empty<double>())).ToList(),
            ProprietaireVerrou: Verrou, ClientId: client.Id);
        var resultat = Session.Vente.Vendre(demande, DateTime.Now);
        PaiementEnCours = false;
        if (!resultat.Ok) { MessagePaiement = resultat.Erreur; return; }

        _achat = (Offre.Depart, resultat.Billets);
        CodeReservation = resultat.Reservation!.Code;
        Confirmation = Langue.T("Paiement reçu : ", "Payment received: ") + $"{Tarifs.Fcfa(resultat.Reservation.Montant)} · {(_moyen == MoyenPaiement.OrangeMoney ? "Orange Money" : "MTN MoMo")}.";
        BilletsAchetes = string.Join("\n", resultat.Billets.Select(b => $"{b.Numero} · siège {b.Siege:00} · {b.NomPassager}"));
        Passagers.Clear();
        _finVerrou = null;
        CompteARebours = "";
        Etape = 4;
        ChargerMesVoyages();
        TelechargerAchat();
    }

    // ---------------- 4. Confirmation ----------------
    public ICommand NouvelleReservationCommand { get; }
    public ICommand TelechargerAchatCommand { get; }
    private (Depart Depart, List<Billet> Billets)? _achat;
    private string _confirmation = "", _billetsAchetes = "", _code = "";
    /// <summary>Le code à donner au caissier pour confirmer la réservation et retirer le billet.</summary>
    public string CodeReservation { get => _code; private set => Changer(ref _code, value); }
    public string Confirmation { get => _confirmation; private set => Changer(ref _confirmation, value); }
    public string BilletsAchetes { get => _billetsAchetes; private set => Changer(ref _billetsAchetes, value); }

    private void TelechargerAchat()
    {
        if (_achat == null) return;
        var (depart, billets) = _achat.Value;
        try
        {
            BilletPdf.Ouvrir(BilletPdf.Generer(depart, billets, new List<Bagage>(), "Achat en ligne", _moyen, bonReservation: CodeReservation));
        }
        catch (Exception ex) { Confirmation += " (PDF impossible : " + ex.Message + ")"; }
    }

    // ==================================================================
    // Accueil : prochain voyage, destinations, bon à savoir
    // ==================================================================

    /// <summary>La vue change d'onglet quand le VM le demande (« Reserver », « Carte »).</summary>
    public event Action<string>? DemandeOnglet;
    public ICommand ChoisirDestinationCommand { get; }
    public ICommand AllerReserverCommand { get; }
    public ICommand SuivreCommand { get; }
    public ICommand BilletProchainCommand { get; }

    public List<DestinationItem> Destinations { get; }
    /// <summary>Les villes desservies (boutons de la page de connexion).</summary>
    public List<string> VillesDestination => Destinations.Select(d => d.Ligne.Destination).Distinct().OrderBy(v => v).ToList();
    public string Bonjour => Session.Client == null ? "" : Langue.T("Bonjour ", "Hello ") + Session.Client.Nom.Split(' ')[0];

    private MonVoyageItem? _prochain;
    private Depart? _departProchain;
    public bool AProchainVoyage => _prochain != null;
    public bool SansProchainVoyage => _prochain == null;
    public string ProchainTrajet => _prochain?.Trajet ?? "";
    public string ProchainQuand => _prochain?.Quand ?? "";
    // Le prochain voyage présenté comme un billet : heure et gare de départ, heure et gare d'arrivée
    public string ProchainHeureDepart => _prochain?.Voyage.Depart.ToString("HH:mm") ?? "";
    public string ProchainHeureArrivee => _departProchain?.Ligne == null ? "" : _departProchain.DateHeure.AddMinutes(_departProchain.Ligne.DureeMinutes).ToString("HH:mm");
    public string ProchainOrigine => _departProchain?.Ligne?.Origine ?? "";
    public string ProchainDestination => _departProchain?.Ligne?.Destination ?? "";
    public string ProchainDuree => _departProchain?.Ligne == null ? "" : $"{_departProchain.Ligne.DureeMinutes / 60} h {_departProchain.Ligne.DureeMinutes % 60:00}";
    public string ProchainJour => _prochain == null ? "" : _prochain.Voyage.Depart.ToString("dddd d MMMM") + " · " + ProchainCompteARebours;
    public string ProchainSieges => _prochain == null ? "" : string.Join(", ", BilletsProchain.Select(v => v.Voyage.Siege.ToString("00")));
    public string ProchainClasse => _prochain?.Voyage.Classe == Classe.Vip ? "VIP" : "Standard";
    public string ProchainCar => _departProchain?.Vehicule?.Immatriculation ?? "";
    public string ProchainBillet => _prochain?.Voyage.Numero ?? "";
    public string ProchainEtat => _prochain == null ? "" : _prochain.Voyage.Confirmee ? Langue.T("Payé", "Paid") : Langue.T("À confirmer au guichet", "To confirm at the counter");
    public bool ProchainAnnulable => _prochain?.PeutAnnuler == true;
    private IEnumerable<MonVoyageItem> BilletsProchain => _prochain == null ? Enumerable.Empty<MonVoyageItem>()
        : MesVoyages.Where(v => v.Voyage.DepartId == _prochain.Voyage.DepartId && v.Voyage.Statut == StatutBillet.Valide);
    public string ProchainDetail => _prochain == null ? "" :
        $"{BilletsProchain.Count()}" + Langue.T(" billet(s) · code(s) d'embarquement : ", " ticket(s) · boarding code(s): ") + string.Join(", ", BilletsProchain.Select(v => v.Voyage.CodeEmbarquement));
    public string ProchainCompteARebours
    {
        get
        {
            if (_prochain == null) return "";
            var reste = _prochain.Voyage.Depart - DateTime.Now;
            if (reste <= TimeSpan.Zero) return Langue.T("départ en cours", "departing now");
            return reste.TotalDays >= 1 ? Langue.T($"dans {(int)reste.TotalDays} j {reste.Hours} h", $"in {(int)reste.TotalDays} d {reste.Hours} h")
                 : reste.TotalHours >= 1 ? Langue.T($"dans {(int)reste.TotalHours} h {reste.Minutes:00}", $"in {(int)reste.TotalHours} h {reste.Minutes:00}")
                 : Langue.T($"dans {reste.Minutes} min : présentez-vous à l'embarquement", $"in {reste.Minutes} min: please go to boarding");
        }
    }
    public ICommand AnnulerProchainCommand { get; private set; } = null!;
    public ICommand VoirDepartsCommand { get; private set; } = null!;
    public ICommand ReprendreTrajetCommand { get; private set; } = null!;

    /// <summary>Les 3 derniers voyages passés, avec les points gagnés.</summary>
    public List<MonVoyageItem> DerniersVoyages => MesVoyages.Where(v => !v.AVenir).GroupBy(v => v.Voyage.ReservationId).Select(g => g.First())
        .OrderByDescending(v => v.Voyage.Depart).Take(3).ToList();
    public bool ADerniersVoyages => DerniersVoyages.Count > 0;
    public string PointsParVoyage => $"+{_regles.FidelitePointsParVoyage} pts";
    /// <summary>« Votre dernier trajet : Douala → Yaoundé » (pour le reprendre en un clic).</summary>
    public string DernierTrajet => MesVoyages.OrderByDescending(v => v.Voyage.Depart).FirstOrDefault()?.Voyage.Trajet ?? "";
    public bool ADernierTrajet => DernierTrajet != "";
    public string Aujourdhui => DateTime.Today.ToString("dddd d MMMM");
    /// <summary>Les gares de l'agence (vraies données), affichées sur l'accueil.</summary>
    public string Gares => string.Join("\n", Agences.Select(a => $"{a.Nom} · {a.Ville}"));

    private void ReprendreTrajet()
    {
        var dernier = MesVoyages.OrderByDescending(v => v.Voyage.Depart).FirstOrDefault();
        var depart = dernier == null ? null : Session.Departs.ParId(dernier.Voyage.DepartId);
        if (depart == null) return;
        var ligne = Destinations.FirstOrDefault(d => d.Ligne.Id == depart.LigneId);
        if (ligne != null) ChoisirDestination(ligne);
    }

    public int BilletsAVenir => MesVoyages.Count(v => v.PeutTelecharger);

    public List<string> BonASavoir => new()
    {
        Langue.T("Présentez-vous 30 minutes avant le départ, avec votre CNI : le billet est nominatif.",
                 "Arrive 30 minutes before departure with your ID card: tickets are personal."),
        Langue.T($"Bagage en soute gratuit jusqu'à {_regles.FranchiseBagageKg} kg, puis {Tarifs.Fcfa(_regles.FraisBagageExcedent)} par bagage (enregistrement au guichet).",
                 $"Hold luggage free up to {_regles.FranchiseBagageKg} kg, then {Tarifs.Fcfa(_regles.FraisBagageExcedent)} per bag (checked in at the counter)."),
        Langue.T($"Report du voyage : pénalité de {_regles.PenaliteReportPourcent} % du prix du billet.",
                 $"Changing your trip: {_regles.PenaliteReportPourcent} % fee on the ticket price."),
        Langue.T($"Annulation avant le départ : {_regles.RemboursementPourcent} % du prix du billet remboursés.",
                 $"Cancellation before departure: {_regles.RemboursementPourcent} % of the ticket price refunded."),
        Langue.T($"Vos sièges sont gardés {_regles.DureeVerrouMinutes} minutes pendant la réservation en ligne.",
                 $"Your seats are held for {_regles.DureeVerrouMinutes} minutes while you book online.")
    };

    private void ChoisirDestination(DestinationItem d)
    {
        _depart = Agences.FirstOrDefault(a => a.Id == d.Ligne.AgenceDepartId);
        _arrivee = Agences.FirstOrDefault(a => a.Id == d.Ligne.AgenceArriveeId);
        OnPropertyChanged(nameof(VilleDepart)); OnPropertyChanged(nameof(VilleArrivee));
        LibererSieges();
        Etape = 1;
        Rechercher();
        DemandeOnglet?.Invoke("Reserver");
    }

    private void MettreAJourAccueil()
    {
        _prochain = MesVoyages.Where(v => v.PeutTelecharger).OrderBy(v => v.Voyage.Depart).FirstOrDefault();
        _departProchain = _prochain == null ? null : Session.Departs.ParId(_prochain.Voyage.DepartId);
        foreach (var n in new[] { nameof(AProchainVoyage), nameof(SansProchainVoyage), nameof(ProchainTrajet), nameof(ProchainQuand),
                                  nameof(ProchainDetail), nameof(ProchainCompteARebours), nameof(BilletsAVenir), nameof(Bonjour),
                                  nameof(ProchainHeureDepart), nameof(ProchainHeureArrivee), nameof(ProchainOrigine), nameof(ProchainDestination),
                                  nameof(ProchainDuree), nameof(ProchainJour), nameof(ProchainSieges), nameof(ProchainClasse), nameof(ProchainCar),
                                  nameof(ProchainBillet), nameof(ProchainEtat), nameof(ProchainAnnulable),
                                  nameof(DerniersVoyages), nameof(ADerniersVoyages), nameof(DernierTrajet), nameof(ADernierTrajet) })
            OnPropertyChanged(n);
    }

    // ==================================================================
    // Mes voyages + fidélité
    // ==================================================================

    public ObservableCollection<MonVoyageItem> MesVoyages { get; } = new();
    public ICommand TelechargerCommand { get; }
    public bool AucunVoyage => MesVoyages.Count == 0;

    /// <summary>Fidélité : 5 points par voyage payé ; -50 % à 20 points ; voyage gratuit à 40 points, puis retour à 0.</summary>
    private int _points;
    public int Points => _points;
    public string ProchainNiveau => Langue.T(Tarifs.MessageFidelite(Points, _regles), Tarifs.MessageFidelite(Points, _regles));
    public int PalierReduction => _regles.FidelitePalierReduction;
    public int PalierGratuit => _regles.FidelitePalierGratuit;
    public string ReglesFidelite => Langue.T(
        $"{_regles.FidelitePointsParVoyage} points à chaque voyage payé. À {_regles.FidelitePalierReduction} points, votre voyage suivant est à -{_regles.FidelitePourcentReduction} %. À {_regles.FidelitePalierGratuit} points, votre voyage suivant est gratuit, puis le compteur repart à 0. Rien à saisir : la réduction s'applique toute seule, en ligne comme au guichet.",
        $"{_regles.FidelitePointsParVoyage} points for every paid trip. At {_regles.FidelitePalierReduction} points, your next trip is -{_regles.FidelitePourcentReduction} %. At {_regles.FidelitePalierGratuit} points, your next trip is free, then the counter goes back to 0. Nothing to type: the discount applies automatically.");
    /// <summary>La jauge : une case par voyage du cycle (avant le voyage gratuit), remplie ou non.</summary>
    public List<bool> CasesFidelite => Enumerable.Range(1, Math.Max(1, _regles.FidelitePalierGratuit / Math.Max(1, _regles.FidelitePointsParVoyage)))
        .Select(i => i * _regles.FidelitePointsParVoyage <= Points).ToList();
    public int NombreVoyages => MesVoyages.Count(v => v.Voyage.Statut == StatutBillet.Utilise);

    private void ChargerMesVoyages()
    {
        MesVoyages.Clear();
        if (Session.Client == null) { MettreAJourAccueil(); return; }
        foreach (var v in Session.Clients.MesVoyages(Session.Client.Id).OrderByDescending(v => v.Depart > DateTime.Now).ThenBy(v => Math.Abs((v.Depart - DateTime.Now).Ticks)))
            MesVoyages.Add(new MonVoyageItem(v));
        _points = Session.Clients.Points(Session.Client.Id);
        foreach (var n in new[] { nameof(AucunVoyage), nameof(Points), nameof(ProchainNiveau), nameof(CasesFidelite), nameof(NombreVoyages) }) OnPropertyChanged(n);
        MettreAJourAccueil();
    }

    private void Telecharger(MonVoyageItem v)
    {
        var lu = Session.Ventes.Billet(v.Voyage.BilletId);
        var depart = Session.Departs.ParId(v.Voyage.DepartId);
        if (lu == null || depart == null) return;
        BilletPdf.Ouvrir(BilletPdf.Generer(depart, new[] { lu.Value.Billet }, lu.Value.Bagages,
            v.Voyage.Canal == "EnLigne" ? "Achat en ligne" : "Guichet", v.Voyage.Moyen,
            bonReservation: v.Voyage.Confirmee ? null : v.Voyage.Code));
    }

    public ICommand AnnulerCommand { get; private set; } = null!;

    /// <summary>Le client annule un billet acheté en ligne : remboursement sur son mobile money (simulé).</summary>
    private void AnnulerVoyage(MonVoyageItem v)
    {
        int montant = Session.Reservations.MontantRemboursement(v.Voyage.BilletId, DateTime.Now);
        var reponse = System.Windows.MessageBox.Show(
            $"Annuler le billet {v.Numero} ({v.Trajet}, {v.Quand}) ?\n\nVous serez remboursé de {Tarifs.Fcfa(montant)} sur votre compte mobile money.",
            "Annulation", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
        if (reponse != System.Windows.MessageBoxResult.Yes) return;
        var (erreur, rembourse) = Session.Reservations.Annuler(v.Voyage.BilletId, null, v.Voyage.Moyen, DateTime.Now);
        System.Windows.MessageBox.Show(erreur ?? $"Billet annulé. {Tarifs.Fcfa(rembourse)} vont être reversés sur votre mobile money.", "TransGest");
        ChargerMesVoyages();
    }

    public void Rafraichir() => ChargerMesVoyages();

    /// <summary>Le client a changé de langue : on recalcule tous les textes (OnPropertyChanged(null) = toutes les propriétés).</summary>
    public void LangueChangee()
    {
        if (Session.Client != null) { if (Etape == 1) Rechercher(); ChargerMesVoyages(); }
        OnPropertyChanged(null);
    }

    public void Fermer()
    {
        _seconde.Stop();
        Session.Surveillance.DonneesModifiees -= SurModification;
        LibererSieges();
        Session.Client = null;
    }
}
