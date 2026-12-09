using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Threading;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Une ligne du tableau des prévisions.</summary>
public record PrevisionItem(Prevision P)
{
    public string Jour => P.Jour.ToString("ddd dd/MM");
    public string Ligne => P.Ligne;
    public string Prevus => P.Prevus == 0 ? "-" : $"≈ {P.Prevus}";
    public string Bus => P.BusConseilles == 0 ? "-" : P.BusConseilles.ToString();
    public string Programme => $"{P.VoyagesProgrammes} voyage(s) · {P.PlacesProgrammees} places";
    /// <summary>Conseil : manque-t-il des bus par rapport aux passagers attendus ?</summary>
    public string Conseil => P.Prevus == 0 ? P.Methode
        : P.PlacesProgrammees >= P.Prevus ? "OK : assez de places programmées"
        : $"Programmer encore ≈ {Math.Max(1, P.BusConseilles - P.VoyagesProgrammes)} bus ({P.Prevus - P.PlacesProgrammees} places manquent)";
    public bool Manque => P.Prevus > 0 && P.PlacesProgrammees < P.Prevus;
}

/// <summary>Un voyage dans le tableau du chef d'agence.</summary>
public class VoyageItem
{
    public Depart Depart { get; }
    public VoyageItem(Depart d) => Depart = d;

    public string Heure => Depart.DateHeure.ToString("HH:mm");
    public string Ligne => Depart.Ligne!.ToString() + (Depart.Classe == Classe.Vip ? " · VIP" : "");
    public string Vague => "Voyage " + Depart.Lettre;
    /// <summary>L'embarquement suivi en direct par le chef : passagers montés / billets vendus.</summary>
    public string ABord => $"À bord : {Depart.Embarques} / {Depart.PlacesOccupees}";
    public bool EmbarquementCommence => Depart.Embarques > 0;
    public string Vehicule => $"{Depart.Vehicule!.Modele} {Depart.Vehicule.Immatriculation}";
    public string Chauffeur => Depart.NomChauffeur;
    public string Places => $"{Depart.PlacesOccupees}/{Depart.Capacite}";
    public double Pourcentage => Depart.TauxRemplissage;

    /// <summary>Parti = le contrôleur a appuyé sur GO (ou l'heure est passée pour un ancien voyage).</summary>
    public bool EstParti => Depart.Statut >= StatutDepart.Parti || Depart.DateHeure <= DateTime.Now;
    public string Statut =>
        Depart.Statut == StatutDepart.Arrive ? "ARRIVÉ"
        : Depart.Statut == StatutDepart.Parti ? "EN ROUTE"
        : EstParti ? "PARTI"
        : Depart.Statut == StatutDepart.Cloture ? "VENTE FERMÉE"
        : Depart.Complet ? "COMPLET"
        : Depart.AlerteSeuil ? $"ALERTE {Depart.SeuilAlerte} %"
        : "EN VENTE";
    /// <summary>Pour les couleurs du XAML : Normal / Alerte / Complet / Ferme.</summary>
    public string Niveau =>
        EstParti || Depart.Statut != StatutDepart.Ouvert ? "Ferme"
        : Depart.Complet ? "Complet"
        : Depart.AlerteSeuil ? "Alerte" : "Normal";

    // Quels boutons montrer
    public bool PeutCloturer => !EstParti && Depart.Statut == StatutDepart.Ouvert;
    public bool PeutRouvrir => !EstParti && Depart.Statut == StatutDepart.Cloture;
    public bool PeutSupprimer => !EstParti && Depart.PlacesOccupees == 0;
}

/// <summary>
/// L'espace du CHEF D'AGENCE : programmer les voyages (ligne, heure, car, chauffeur), suivre le remplissage,
/// l'alerte à 90 % (pour ouvrir une vague de plus), fermer la vente avant le départ, supprimer un voyage vide.
/// </summary>
public class PilotageViewModel : ViewModelBase
{
    private readonly DispatcherTimer _rafraichir = new() { Interval = TimeSpan.FromSeconds(10) };
    private int Agence => Session.Utilisateur!.AgenceId;
    private int Moi => Session.Utilisateur!.Id;

    public ObservableCollection<VoyageItem> Voyages { get; } = new();
    public List<Ligne> Lignes { get; }
    /// <summary>Les bus de l'agence de la classe choisie (Standard ou VIP), relus quand l'admin en ajoute.</summary>
    public ObservableCollection<Vehicule> Vehicules { get; } = new();
    public ObservableCollection<Chauffeur> Chauffeurs { get; } = new();

    public ICommand ProgrammerCommand { get; }
    public ICommand CloturerCommand { get; }
    public ICommand RouvrirCommand { get; }
    public ICommand SupprimerCommand { get; }
    public ICommand DoublerCommand { get; }
    public ICommand ManifesteCommand { get; }
    public ICommand FicheRouteCommand { get; }
    public ICommand RapportCommand { get; }
    public ICommand EnvoyerRapportCommand { get; }
    public ICommand JourPrecedentCommand { get; }
    public ICommand JourSuivantCommand { get; }

    public PilotageViewModel()
    {
        Lignes = Session.Planning.Lignes(Agence);
        _ligne = Lignes.FirstOrDefault();
        CommandesFlotte();
        ChargerFlotte();

        ProgrammerCommand = new Commande(Programmer);
        CloturerCommand = new Commande(p => { if (p is VoyageItem v) Statut(v, StatutDepart.Cloture, "Vente fermée"); });
        RouvrirCommand = new Commande(p => { if (p is VoyageItem v) Statut(v, StatutDepart.Ouvert, "Vente rouverte"); });
        SupprimerCommand = new Commande(p => { if (p is VoyageItem v) Supprimer(v); });
        DoublerCommand = new Commande(p => { if (p is VoyageItem v) Doubler(v); });
        ManifesteCommand = new Commande(p => { if (p is VoyageItem v) Document(v, manifeste: true); });
        FicheRouteCommand = new Commande(p => { if (p is VoyageItem v) Document(v, manifeste: false); });
        RapportCommand = new Commande(Rapport);
        EnvoyerRapportCommand = new Commande(EnvoyerRapport);
        JourPrecedentCommand = new Commande(() => ChangerJour(-1), () => _jour > DateTime.Today.AddDays(-7));
        JourSuivantCommand = new Commande(() => ChangerJour(+1), () => _jour < DateTime.Today.AddDays(60));

        Actualiser();
        _rafraichir.Tick += (_, _) => Actualiser();
        _rafraichir.Start();
        Session.Surveillance.DonneesModifiees += Actualiser;
    }

    // ---------------- Le jour affiché ----------------
    private DateTime _jour = DateTime.Today;
    public string JourTexte =>
        (_jour == DateTime.Today ? "Aujourd'hui" : _jour == DateTime.Today.AddDays(1) ? "Demain" : _jour.ToString("dddd")) +
        " · " + _jour.ToString("dd/MM/yyyy");

    private void ChangerJour(int decalage)
    {
        _jour = _jour.AddDays(decalage);
        OnPropertyChanged(nameof(JourTexte));
        Message = "";
        Actualiser();
    }

    // ---------------- Le formulaire « Programmer un voyage » ----------------
    private Ligne? _ligne;
    public Ligne? LigneChoisie { get => _ligne; set => Changer(ref _ligne, value); }
    private Vehicule? _vehicule;
    public Vehicule? VehiculeChoisi { get => _vehicule; set => Changer(ref _vehicule, value); }
    private Chauffeur? _chauffeur;
    public Chauffeur? ChauffeurChoisi { get => _chauffeur; set => Changer(ref _chauffeur, value); }
    private string _heure = "";
    /// <summary>Heure de départ, ex. « 08:00 » ou « 8h30 ».</summary>
    public string Heure { get => _heure; set => Changer(ref _heure, value); }

    private string _message = "";
    public string Message { get => _message; private set => Changer(ref _message, value); }
    private bool _messageOk;
    public bool MessageOk { get => _messageOk; private set => Changer(ref _messageOk, value); }

    // ---------------- Les chiffres du jour ----------------
    public bool AucunVoyage => Voyages.Count == 0;
    public int NombreVoyages => Voyages.Count;
    public string PlacesVendues => $"{Voyages.Sum(v => v.Depart.PlacesOccupees)} / {Voyages.Sum(v => v.Depart.Capacite)}";
    public string RemplissageMoyen => Voyages.Count == 0 ? "-" : $"{(int)Voyages.Average(v => v.Pourcentage)} %";
    public int NombreAlertes => Voyages.Count(v => v.Niveau is "Alerte" or "Complet");

    // ---------------- La classe du voyage ----------------
    private bool _vip;
    public bool ClasseStandard { get => !_vip; set { if (value && _vip) { _vip = false; ClasseChangee(); } } }
    public bool ClasseVip { get => _vip; set { if (value && !_vip) { _vip = true; ClasseChangee(); } } }
    public string TexteFlotte => Vehicules.Count == 0
        ? $"Aucun bus {(_vip ? "VIP" : "Standard")} dans l'agence : l'administrateur doit en ajouter (Administration › Cars et chauffeurs)."
        : "";
    private void ClasseChangee()
    {
        OnPropertyChanged(nameof(ClasseStandard)); OnPropertyChanged(nameof(ClasseVip));
        VehiculeChoisi = null;
        ChargerFlotte();
    }

    /// <summary>Les bus (de la classe choisie) et les chauffeurs de l'agence ; on garde ce qui était sélectionné.</summary>
    private void ChargerFlotte()
    {
        int? vehicule = VehiculeChoisi?.Id, chauffeur = ChauffeurChoisi?.Id;
        Vehicules.Clear();
        foreach (var v in Session.Planning.Vehicules(Agence).Where(v => (v.Classe == Classe.Vip) == _vip)) Vehicules.Add(v);
        Chauffeurs.Clear();
        foreach (var c in Session.Planning.Chauffeurs(Agence)) Chauffeurs.Add(c);
        VehiculeChoisi = Vehicules.FirstOrDefault(v => v.Id == vehicule);
        ChauffeurChoisi = Chauffeurs.FirstOrDefault(c => c.Id == chauffeur);
        OnPropertyChanged(nameof(TexteFlotte));
    }

    // ---------------- Flotte de l'agence (le chef ajoute ses bus et ses chauffeurs) ----------------
    public ObservableCollection<Vehicule> TousLesBus { get; } = new();
    public ICommand AjouterBusCommand { get; private set; } = null!;
    public ICommand AjouterChauffeurCommand { get; private set; } = null!;

    private string _immat = "", _modele = "", _places = "", _chNom = "", _chTel = "", _chPermis = "";
    public string BusImmatriculation { get => _immat; set => Changer(ref _immat, value); }
    public string BusModele { get => _modele; set => Changer(ref _modele, value); }
    public string BusPlaces { get => _places; set => Changer(ref _places, value); }
    private bool _busVip;
    public bool BusStandard { get => !_busVip; set { if (value) { _busVip = false; OnPropertyChanged(); OnPropertyChanged(nameof(BusVip)); } } }
    public bool BusVip { get => _busVip; set { if (value) { _busVip = true; OnPropertyChanged(); OnPropertyChanged(nameof(BusStandard)); } } }
    public string ChauffeurNom { get => _chNom; set => Changer(ref _chNom, value); }
    public string ChauffeurTelephone { get => _chTel; set => Changer(ref _chTel, value); }
    public string ChauffeurPermis { get => _chPermis; set => Changer(ref _chPermis, value); }

    private void CommandesFlotte()
    {
        AjouterBusCommand = new Commande(() =>
        {
            if (!int.TryParse(BusPlaces.Trim(), out int places)) { Erreur("Nombre de places : un nombre entre 50 et 90."); return; }
            string? erreur = Session.Admin.AjouterVehicule(BusImmatriculation, BusModele, _busVip ? Classe.Vip : Classe.Standard, places, Agence, Moi);
            if (erreur != null) { Erreur(erreur); return; }
            Message = $"Bus {BusImmatriculation.Trim().ToUpperInvariant()} ajouté à la flotte ({places} places, {(_busVip ? "VIP" : "Standard")}).";
            MessageOk = true;
            BusImmatriculation = ""; BusModele = ""; BusPlaces = "";
            Actualiser();
        });
        AjouterChauffeurCommand = new Commande(() =>
        {
            string? erreur = Session.Admin.AjouterChauffeur(ChauffeurNom, ChauffeurTelephone, ChauffeurPermis, Agence, Moi);
            if (erreur != null) { Erreur(erreur); return; }
            Message = $"Chauffeur {ChauffeurNom.Trim()} ajouté.";
            MessageOk = true;
            ChauffeurNom = ""; ChauffeurTelephone = ""; ChauffeurPermis = "";
            Actualiser();
        });
    }

    public void Actualiser()
    {
        ChargerFlotte();
        TousLesBus.Clear();
        foreach (var v in Session.Planning.Vehicules(Agence)) TousLesBus.Add(v);
        Voyages.Clear();
        foreach (var d in Session.Departs.DuJour(Agence, _jour)) Voyages.Add(new VoyageItem(d));
        foreach (var n in new[] { nameof(AucunVoyage), nameof(NombreVoyages), nameof(PlacesVendues), nameof(RemplissageMoyen), nameof(NombreAlertes) })
            OnPropertyChanged(n);
    }

    private void Programmer()
    {
        if (LigneChoisie == null || VehiculeChoisi == null || ChauffeurChoisi == null)
        {
            Erreur("Choisissez la ligne, le car et le chauffeur.");
            return;
        }
        if (!LireHeure(Heure, out var heure))
        {
            Erreur("Heure invalide. Écrivez par exemple 08:00 ou 14h30.");
            return;
        }
        var date = _jour.Date + heure;
        string? erreur = Session.Planning.Programmer(Agence, LigneChoisie.Id, VehiculeChoisi.Id, ChauffeurChoisi.Id, date, Moi, DateTime.Now);
        if (erreur != null) { Erreur(erreur); return; }

        Message = $"Voyage programmé : {LigneChoisie} le {date:dd/MM} à {date:HH:mm} ({VehiculeChoisi.Immatriculation}, {ChauffeurChoisi.Nom}). Il est en vente au guichet.";
        MessageOk = true;
        Heure = "";
        Actualiser();
    }

    /// <summary>Alerte 90 % : on prépare le formulaire pour ajouter une vague de plus sur la même ligne, 30 min après.</summary>
    private void Doubler(VoyageItem v)
    {
        LigneChoisie = Lignes.FirstOrDefault(l => l.Id == v.Depart.LigneId);
        if ((v.Depart.Classe == Classe.Vip) != _vip) { _vip = v.Depart.Classe == Classe.Vip; ClasseChangee(); }
        VehiculeChoisi = null;
        ChauffeurChoisi = null;
        Heure = v.Depart.DateHeure.AddMinutes(30).ToString("HH:mm");
        Message = $"Nouvelle vague {LigneChoisie} à {Heure} : choisissez un car libre et un chauffeur, puis « Programmer ».";
        MessageOk = true;
    }

    private void Statut(VoyageItem v, StatutDepart statut, string texte)
    {
        Session.Planning.ChangerStatut(v.Depart.Id, statut, Moi);
        Message = $"{texte} : {v.Ligne} de {v.Heure}.";
        MessageOk = true;
        Actualiser();
    }

    private void Supprimer(VoyageItem v)
    {
        string? erreur = Session.Planning.Supprimer(v.Depart.Id, Moi);
        if (erreur != null) { Erreur(erreur); return; }
        Message = $"Voyage supprimé : {v.Ligne} de {v.Heure}.";
        MessageOk = true;
        Actualiser();
    }

    /// <summary>Manifeste (liste des passagers) ou fiche de route d'un voyage, en PDF.</summary>
    private void Document(VoyageItem v, bool manifeste)
    {
        try
        {
            var u = Session.Utilisateur!;
            var passagers = Session.Rapports.Manifeste(v.Depart.Id);
            string agence = u.Agence?.Nom ?? "";
            string fichier = manifeste
                ? DocumentsPdf.Manifeste(v.Depart, passagers, agence, u.Nom)
                : DocumentsPdf.FicheDeRoute(v.Depart, Chauffeurs.FirstOrDefault(c => c.Id == v.Depart.ChauffeurId), passagers, agence, u.Nom);
            Session.Audit.Ajouter(u.Id, manifeste ? $"Manifeste édité #{v.Depart.Id}" : $"Fiche de route éditée #{v.Depart.Id}", $"{v.Ligne} {v.Heure}");
            BilletPdf.Ouvrir(fichier);
            Message = $"{(manifeste ? "Manifeste" : "Fiche de route")} ouvert : {v.Ligne} de {v.Heure}.";
            MessageOk = true;
        }
        catch (Exception ex) { Erreur("Impossible de créer le PDF : " + ex.Message); }
    }

    /// <summary>Le rapport du jour affiché (caisse par caissier et par moyen, voyages, remplissage).</summary>
    private void Rapport()
    {
        try
        {
            var u = Session.Utilisateur!;
            var rapport = Session.Rapports.Jour(Agence, _jour);
            string fichier = DocumentsPdf.RapportDuJour(rapport, u.Nom);
            Session.Audit.Ajouter(u.Id, "Rapport du jour édité", _jour.ToString("dd/MM/yyyy"));
            BilletPdf.Ouvrir(fichier);
            Message = $"Rapport du {_jour:dd/MM} ouvert : {rapport.TotalBillets} billet(s), {Tarifs.Fcfa(rapport.TotalMontant)}.";
            MessageOk = true;
        }
        catch (Exception ex) { Erreur("Impossible de créer le rapport : " + ex.Message); }
    }

    // ---------------- Rapport envoyé à l'administration ----------------
    private string _commentaire = "";
    /// <summary>Un mot pour l'administration (panne, affluence, incident…), facultatif.</summary>
    public string CommentaireRapport { get => _commentaire; set => Changer(ref _commentaire, value); }

    private void EnvoyerRapport()
    {
        var u = Session.Utilisateur!;
        var rapport = Session.Rapports.Jour(Agence, _jour);
        try { Session.Communication.EnvoyerRapport(rapport, Agence, CommentaireRapport, u.Id, u.Nom); }
        catch (Exception ex) { Message = "Le rapport n'est pas parti : " + ex.Message; MessageOk = false; return; }
        Message = $"Rapport du {_jour:dd/MM} envoyé à l'administration ({rapport.TotalBillets} billet(s), {Tarifs.Fcfa(rapport.TotalMontant)}).";
        MessageOk = true;
        CommentaireRapport = "";
    }

    // ---------------- Prévisions des 7 prochains jours ----------------
    public ObservableCollection<PrevisionItem> Previsions { get; } = new();
    public string MethodePrevision => "Passagers attendus = moyenne des 4 mêmes jours de la semaine précédents (sinon des 14 derniers jours). " +
                                      $"Bus conseillés = passagers ÷ capacité moyenne de vos bus ({Session.Statistiques.CapaciteMoyenne(Agence)} places).";

    public void ChargerPrevisions()
    {
        Previsions.Clear();
        foreach (var p in Session.Statistiques.Previsions(Agence, 7, DateTime.Today)) Previsions.Add(new PrevisionItem(p));
        OnPropertyChanged(nameof(MethodePrevision));
    }

    private void Erreur(string texte) { Message = texte; MessageOk = false; }

    /// <summary>Accepte « 8:00 », « 08:00 », « 8h00 », « 8h ».</summary>
    private static bool LireHeure(string texte, out TimeSpan heure)
    {
        heure = default;
        var m = Regex.Match(texte.Trim(), @"^(\d{1,2})\s*[:hH]\s*(\d{2})?$");
        if (!m.Success) return false;
        int h = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        int min = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 0;
        if (h > 23 || min > 59) return false;
        heure = new TimeSpan(h, min, 0);
        return true;
    }

    public void Fermer()
    {
        _rafraichir.Stop();
        Session.Surveillance.DonneesModifiees -= Actualiser;
    }
}
