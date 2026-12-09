using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Windows.Input;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Un rôle tel qu'on l'affiche dans les puces (« Chef d'agence »…).</summary>
public record RoleChoix(Role Role, string Nom)
{
    public override string ToString() => Nom;
}

/// <summary>Un compte employé dans la liste de l'administrateur. Changer la puce de rôle change le rôle en base.</summary>
public class CompteItem : ViewModelBase
{
    private readonly Action<CompteItem, RoleChoix> _changerRole;
    public Utilisateur Utilisateur { get; }
    public List<RoleChoix> Roles { get; }

    public CompteItem(Utilisateur u, string agence, List<RoleChoix> roles, Action<CompteItem, RoleChoix> changerRole)
    {
        Utilisateur = u; Agence = agence; Roles = roles; _changerRole = changerRole;
        _role = roles.FirstOrDefault(r => u.Roles.Count > 0 && r.Role == u.Roles[0]);
    }

    public string Nom => Utilisateur.Nom;
    public string Login => Utilisateur.Login;
    public string Agence { get; }
    public bool Actif => Utilisateur.Actif;
    public string Etat => Actif ? "ACTIF" : "DÉSACTIVÉ";
    public string BoutonActif => Actif ? "Désactiver" : "Réactiver";

    private RoleChoix? _role;
    public RoleChoix? Role
    {
        get => _role;
        set { if (value != null && value != _role) { _role = value; OnPropertyChanged(); _changerRole(this, value); } }
    }
}

/// <summary>Une ligne dont l'administrateur modifie le tarif directement dans la liste.</summary>
public class LigneItem : ViewModelBase
{
    public Ligne Ligne { get; }
    public LigneItem(Ligne l)
    {
        Ligne = l;
        _standard = l.PrixStandard.ToString(); _vip = l.PrixVip.ToString(); _duree = l.DureeMinutes.ToString();
    }
    public string Trajet => Ligne.ToString();
    private string _standard, _vip, _duree;
    public string PrixStandard { get => _standard; set => Changer(ref _standard, value); }
    public string PrixVip { get => _vip; set => Changer(ref _vip, value); }
    public string Duree { get => _duree; set => Changer(ref _duree, value); }
}

/// <summary>Un car ou un chauffeur affiché (avec le nom de son agence).</summary>
public record VehiculeItem(string Immatriculation, string Description, string Agence);
public record ChauffeurItem(string Nom, string Contact, string Agence);
public record AuditItem(string Date, string Qui, string Action, string Motif);

/// <summary>Une ligne proposée pour une promo (Id null = toutes les lignes).</summary>
public record LigneChoix(int? Id, string Nom) { public override string ToString() => Nom; }

/// <summary>Une promotion dans la liste de l'admin.</summary>
public record PromoItem(Promotion Promo, string Etat, bool PeutArreter)
{
    public string Titre => Promo.Libelle;
    public string Detail => Promo.Resume + $" · du {Promo.Debut:dd/MM}";
}

/// <summary>Un rapport d'agence reçu.</summary>
public record RapportItem(RapportEnvoye Rapport)
{
    public string Titre => $"{Rapport.Agence} · journée du {Rapport.Jour:dddd dd/MM}";
    public string Chiffres => $"{Rapport.Billets} billet(s) · {Tarifs.Fcfa(Rapport.Montant)} · {Rapport.Voyages} voyage(s) · remplissage {Rapport.Remplissage} %";
    public string Envoi => $"Envoyé par {Rapport.EnvoyePar} le {Rapport.EnvoyeLe:dd/MM à HH:mm}";
    public string Commentaire => Rapport.Commentaire == "" ? "" : $"« {Rapport.Commentaire} »";
    public bool NonLu => !Rapport.Lu;
}

/// <summary>Une bulle de la conversation avec l'assistant.</summary>
public record MessageAssistant(bool DeMoi, string Texte, string Heure)
{
    public bool DeLAssistant => !DeMoi;
}

/// <summary>
/// L'espace de l'ADMINISTRATEUR : comptes et rôles, agences et lignes (tarifs), cars et chauffeurs,
/// règles de vente, journal d'audit.
/// </summary>
public class GestionViewModel : ViewModelBase
{
    private int Moi => Session.Utilisateur!.Id;

    public List<RoleChoix> RolesPossibles { get; } = new()
    {
        new(Role.Caissier, "Caissier"), new(Role.ChefAgence, "Chef d'agence"),
        new(Role.Controleur, "Contrôleur"), new(Role.Administrateur, "Administrateur")
    };

    public ObservableCollection<Agence> Agences { get; } = new();
    public ObservableCollection<CompteItem> Comptes { get; } = new();
    public ObservableCollection<LigneItem> Lignes { get; } = new();
    public ObservableCollection<VehiculeItem> Vehicules { get; } = new();
    public ObservableCollection<ChauffeurItem> Chauffeurs { get; } = new();
    public ObservableCollection<AuditItem> Journal { get; } = new();

    public ICommand CreerCompteCommand { get; }
    public ICommand ActifCommand { get; }
    public ICommand ReinitialiserCommand { get; }
    public ICommand ModifierCompteCommand { get; }
    public ICommand SupprimerCompteCommand { get; }
    public ICommand AnnulerModificationCommand { get; }
    public ICommand AjouterAgenceCommand { get; }
    public ICommand AjouterLigneCommand { get; }
    public ICommand EnregistrerLigneCommand { get; }
    public ICommand AjouterVehiculeCommand { get; }
    public ICommand AjouterChauffeurCommand { get; }
    public ICommand EnregistrerReglesCommand { get; }
    public ICommand ActualiserJournalCommand { get; }
    public ICommand CreerPromoCommand { get; }
    public ICommand ArreterPromoCommand { get; }
    public ICommand OuvrirRapportCommand { get; }
    public ICommand EnvoyerQuestionCommand { get; }
    public ICommand SuggestionCommand { get; }
    public ICommand LireCommand { get; }
    public ICommand ArreterLectureCommand { get; }

    public GestionViewModel()
    {
        CreerCompteCommand = new Commande(CreerCompte);
        ActifCommand = new Commande(p => { if (p is CompteItem c) Resultat(Session.Admin.ChangerActif(c.Utilisateur.Id, !c.Actif, Moi), $"Compte {c.Login} {(c.Actif ? "désactivé" : "réactivé")}."); });
        ReinitialiserCommand = new Commande(p => { if (p is CompteItem c) Reinitialiser(c); });
        ModifierCompteCommand = new Commande(p => { if (p is CompteItem c) EditerCompte(c); });
        SupprimerCompteCommand = new Commande(p => { if (p is CompteItem c) SupprimerCompte(c); });
        AnnulerModificationCommand = new Commande(() => { CompteEdite = null; NouveauNom = ""; NouveauLogin = ""; NouveauMotDePasse = ""; });
        AjouterAgenceCommand = new Commande(AjouterAgence);
        AjouterLigneCommand = new Commande(AjouterLigne);
        EnregistrerLigneCommand = new Commande(p => { if (p is LigneItem l) EnregistrerLigne(l); });
        AjouterVehiculeCommand = new Commande(AjouterVehicule);
        AjouterChauffeurCommand = new Commande(AjouterChauffeur);
        EnregistrerReglesCommand = new Commande(EnregistrerRegles);
        EnregistrerFideliteCommand = new Commande(EnregistrerFidelite);
        ActualiserJournalCommand = new Commande(ChargerJournal);
        CreerPromoCommand = new Commande(CreerPromo);
        ArreterPromoCommand = new Commande(p => { if (p is PromoItem i) { Session.Communication.DesactiverPromotion(i.Promo.Id, Moi); Resultat(null, $"Promotion « {i.Promo.Libelle} » arrêtée."); } });
        OuvrirRapportCommand = new Commande(p => { if (p is RapportItem r) OuvrirRapport(r); });
        EnvoyerQuestionCommand = new Commande(() => Demander(Question));
        SuggestionCommand = new Commande(p => { if (p is string q) Demander(q); });
        LireCommand = new Commande(p => { if (p is MessageAssistant m) Voix.Lire(m.Texte); });
        ArreterLectureCommand = new Commande(Voix.Arreter);
        Conversation.Add(new MessageAssistant(false,
            $"Bonjour {Session.Utilisateur!.Nom.Split(' ')[0]}. Posez-moi une question sur l'activité (ventes, lignes, agences, voyages presque pleins, prévisions, annulations, promos, rapports) ou cliquez sur une suggestion.",
            DateTime.Now.ToString("HH:mm")));

        _role = RolesPossibles[0];
        _classeVip = false;
        ChargerRegles();
        Actualiser();
        Session.Surveillance.DonneesModifiees += SurModification;
    }

    /// <summary>
    /// Modification faite ailleurs (un employé se connecte, une vente, un voyage…) : on relit les comptes,
    /// les cars, les chauffeurs et le journal. Les tarifs ne sont relus que si rien n'est en cours de saisie.
    /// </summary>
    private void SurModification()
    {
        bool saisieEnCours = Lignes.Any(l => l.PrixStandard != l.Ligne.PrixStandard.ToString()
                                            || l.PrixVip != l.Ligne.PrixVip.ToString() || l.Duree != l.Ligne.DureeMinutes.ToString());
        if (!saisieEnCours) Actualiser();
        else ChargerJournal();
    }

    public void Fermer() => Session.Surveillance.DonneesModifiees -= SurModification;

    // ------------------------------------------------------------------
    // Messages
    // ------------------------------------------------------------------

    private string _message = "";
    public string Message { get => _message; private set => Changer(ref _message, value); }
    private bool _messageOk;
    public bool MessageOk { get => _messageOk; private set => Changer(ref _messageOk, value); }

    /// <summary>erreur == null → succès : on affiche le message vert et on relit tout.</summary>
    private bool Resultat(string? erreur, string succes)
    {
        if (erreur != null) { Message = erreur; MessageOk = false; return false; }
        Message = succes; MessageOk = true;
        Actualiser();
        return true;
    }

    private void Actualiser()
    {
        var agences = Session.Admin.Agences();
        var noms = agences.ToDictionary(a => a.Id, a => a.Ville);
        int? agenceCompte = AgenceCompte?.Id, agenceCar = AgenceVehicule?.Id, agenceChauffeur = AgenceChauffeur?.Id,
             depart = AgenceDepart?.Id, arrivee = AgenceArrivee?.Id;

        Agences.Clear();
        foreach (var a in agences) Agences.Add(a);
        // on garde les choix faits dans les formulaires (les objets ont été rechargés)
        AgenceCompte = Agences.FirstOrDefault(a => a.Id == agenceCompte);
        AgenceVehicule = Agences.FirstOrDefault(a => a.Id == agenceCar);
        AgenceChauffeur = Agences.FirstOrDefault(a => a.Id == agenceChauffeur);
        AgenceDepart = Agences.FirstOrDefault(a => a.Id == depart);
        AgenceArrivee = Agences.FirstOrDefault(a => a.Id == arrivee);

        Comptes.Clear();
        foreach (var u in Session.Admin.Utilisateurs())
            Comptes.Add(new CompteItem(u, noms.GetValueOrDefault(u.AgenceId, ""), RolesPossibles, ChangerRole));

        Lignes.Clear();
        foreach (var l in Session.Planning.Lignes()) Lignes.Add(new LigneItem(l));

        Vehicules.Clear();
        foreach (var v in Session.Admin.Vehicules())
            Vehicules.Add(new VehiculeItem(v.Immatriculation, $"{v.Modele} · {(v.Classe == Classe.Vip ? "VIP" : "Standard")} · {v.Capacite} places", noms.GetValueOrDefault(v.AgenceId, "")));

        Chauffeurs.Clear();
        foreach (var c in Session.Admin.Chauffeurs())
            Chauffeurs.Add(new ChauffeurItem(c.Nom, $"{c.Telephone} · permis {c.NumeroPermis}", noms.GetValueOrDefault(c.AgenceId, "")));

        ChargerJournal();
        ChargerPromos();
        ChargerRapports();
        OnPropertyChanged(nameof(NombreComptes));
    }

    // ------------------------------------------------------------------
    // Promotions (codes promo) : créées ici, annoncées aux clients, à la caisse et aux chefs
    // ------------------------------------------------------------------

    public ObservableCollection<PromoItem> Promos { get; } = new();
    public List<LigneChoix> LignesPromo => new List<LigneChoix> { new(null, "Toutes les lignes") }
        .Concat(Session.Planning.Lignes().Select(l => new LigneChoix(l.Id, l.ToString()))).ToList();
    private LigneChoix? _lignePromo;
    public LigneChoix? LignePromo { get => _lignePromo; set => Changer(ref _lignePromo, value); }
    private string _promoCode = "", _promoLibelle = "", _promoPourcent = "10", _promoJours = "7";
    public string PromoCode { get => _promoCode; set => Changer(ref _promoCode, value); }   // plus affiché : la référence est créée toute seule
    public string PromoLibelle { get => _promoLibelle; set => Changer(ref _promoLibelle, value); }
    public string PromoPourcent { get => _promoPourcent; set => Changer(ref _promoPourcent, value); }
    public string PromoJours { get => _promoJours; set => Changer(ref _promoJours, value); }
    private Classe? _promoClasse;
    public bool PromoToutes { get => _promoClasse == null; set { if (value) ClassePromo(null); } }
    public bool PromoStandard { get => _promoClasse == Classe.Standard; set { if (value) ClassePromo(Classe.Standard); } }
    public bool PromoVip { get => _promoClasse == Classe.Vip; set { if (value) ClassePromo(Classe.Vip); } }
    private void ClassePromo(Classe? c)
    {
        _promoClasse = c;
        OnPropertyChanged(nameof(PromoToutes)); OnPropertyChanged(nameof(PromoStandard)); OnPropertyChanged(nameof(PromoVip));
    }

    private void ChargerPromos()
    {
        Promos.Clear();
        var maintenant = DateTime.Now;
        foreach (var p in Session.Communication.Promotions())
            Promos.Add(new PromoItem(p, !p.Active ? "ARRÊTÉE" : p.EnCours(maintenant) ? "EN COURS" : maintenant < p.Debut ? "À VENIR" : "TERMINÉE",
                p.Active && maintenant < p.Fin));
    }

    private void CreerPromo()
    {
        if (!Entier(PromoPourcent, out int pourcent) || !Entier(PromoJours, out int jours) || jours < 1)
        { Resultat("Réduction et durée : des nombres entiers (ex. 15 % pendant 7 jours).", ""); return; }
        var debut = DateTime.Today;
        if (Resultat(Session.Communication.CreerPromotion(PromoLibelle, pourcent, LignePromo?.Id, _promoClasse, debut, debut.AddDays(jours), Moi),
                $"Promotion « {PromoLibelle.Trim()} » créée : elle s'applique toute seule au paiement. Les clients, les caissiers et les chefs d'agence sont prévenus."))
        {
            PromoCode = ""; PromoLibelle = "";
        }
    }

    // ------------------------------------------------------------------
    // Rapports envoyés par les chefs d'agence
    // ------------------------------------------------------------------

    public ObservableCollection<RapportItem> Rapports { get; } = new();
    public string ResumeRapports => Rapports.Count == 0 ? "Aucun rapport reçu pour l'instant." : $"{Rapports.Count(r => r.NonLu)} non lu(s) sur {Rapports.Count}";

    private void ChargerRapports()
    {
        Rapports.Clear();
        foreach (var r in Session.Communication.RapportsRecus()) Rapports.Add(new RapportItem(r));
        OnPropertyChanged(nameof(ResumeRapports));
    }

    /// <summary>Le PDF détaillé est recalculé à partir des données de la journée, puis le rapport est marqué comme lu.</summary>
    private void OuvrirRapport(RapportItem r)
    {
        try
        {
            var detail = Session.Rapports.Jour(r.Rapport.AgenceId, r.Rapport.Jour);
            BilletPdf.Ouvrir(DocumentsPdf.RapportDuJour(detail, $"{r.Rapport.EnvoyePar} (envoyé à l'administration)"));
            Session.Communication.MarquerRapportLu(r.Rapport.Id);
            ChargerRapports();
        }
        catch (Exception ex) { Resultat("Impossible d'ouvrir le rapport : " + ex.Message, ""); }
    }

    // ------------------------------------------------------------------
    // L'assistant
    // ------------------------------------------------------------------

    public ObservableCollection<MessageAssistant> Conversation { get; } = new();
    public string[] Suggestions => Assistant.Suggestions;
    private string _question = "";
    public string Question { get => _question; set => Changer(ref _question, value); }
    private bool _lireReponses;
    /// <summary>Si coché, chaque réponse est lue à voix haute (pour l'admin qui préfère écouter).</summary>
    public bool LireReponses { get => _lireReponses; set => Changer(ref _lireReponses, value); }
    public bool VoixDisponible => Voix.Disponible;

    private void Demander(string question)
    {
        if (string.IsNullOrWhiteSpace(question)) return;
        Conversation.Add(new MessageAssistant(true, question.Trim(), DateTime.Now.ToString("HH:mm")));
        string reponse;
        try { reponse = Assistant.Repondre(question); }
        catch (Exception ex) { reponse = "Je n'ai pas pu calculer la réponse : " + ex.Message; }
        Conversation.Add(new MessageAssistant(false, reponse, DateTime.Now.ToString("HH:mm")));
        Question = "";
        if (LireReponses) Voix.Lire(reponse);
        ConversationAjoutee?.Invoke();
    }

    /// <summary>La vue fait défiler la conversation jusqu'en bas.</summary>
    public event Action? ConversationAjoutee;

    public string NombreComptes => $"{Comptes.Count(c => c.Actif)} compte(s) actif(s) sur {Comptes.Count}";

    // ------------------------------------------------------------------
    // Comptes
    // ------------------------------------------------------------------

    private string _nom = "", _login = "", _motDePasse = "";
    public string NouveauNom { get => _nom; set => Changer(ref _nom, value); }
    public string NouveauLogin { get => _login; set => Changer(ref _login, value); }
    /// <summary>Mot de passe de départ, que l'administrateur communique à l'employé.</summary>
    public string NouveauMotDePasse { get => _motDePasse; set => Changer(ref _motDePasse, value); }
    /// <summary>L'application gère UNE agence : les comptes employés y sont tous rattachés (celle de l'administrateur).</summary>
    private Agence? AgenceUnique => Agences.FirstOrDefault(a => a.Id == Session.Utilisateur!.AgenceId) ?? Agences.FirstOrDefault();
    private Agence? _agenceCompte;
    public Agence? AgenceCompte { get => _agenceCompte; set => Changer(ref _agenceCompte, value); }
    private RoleChoix? _role;
    public RoleChoix? RoleChoisi { get => _role; set => Changer(ref _role, value); }

    // Modification d'un compte : le même formulaire, pré-rempli
    private CompteItem? _compteEdite;
    public CompteItem? CompteEdite
    {
        get => _compteEdite;
        private set
        {
            if (Changer(ref _compteEdite, value))
                foreach (var n in new[] { nameof(ModeCreation), nameof(ModeModification), nameof(TitreFormulaire), nameof(LibelleMotDePasse) }) OnPropertyChanged(n);
        }
    }
    public bool ModeCreation => CompteEdite == null;
    public bool ModeModification => CompteEdite != null;
    public string LibelleMotDePasse => CompteEdite == null ? "MOT DE PASSE DE DÉPART (6 caractères min.)" : "NOUVEAU MOT DE PASSE (laisser vide pour garder l'ancien)";
    public string TitreFormulaire => CompteEdite == null ? "CRÉER UN COMPTE" : $"MODIFIER LE COMPTE DE {CompteEdite.Nom.ToUpperInvariant()}";

    private void EditerCompte(CompteItem c)
    {
        CompteEdite = c;
        NouveauNom = c.Nom;
        NouveauLogin = c.Login;
        NouveauMotDePasse = "";
        AgenceCompte = Agences.FirstOrDefault(a => a.Id == c.Utilisateur.AgenceId);
        RoleChoisi = c.Role;
        Message = $"Modifiez les champs à droite puis « Enregistrer les modifications ». Pour changer son mot de passe, tapez-le dans « Nouveau mot de passe » (sinon laissez vide).";
        MessageOk = true;
    }

    private void EnregistrerModification()
    {
        var c = CompteEdite!;
        if (RoleChoisi == null) { Resultat("Choisissez le rôle.", ""); return; }
        int agenceId = AgenceCompte?.Id ?? AgenceUnique?.Id ?? c.Utilisateur.AgenceId;
        string? erreur = Session.Admin.ModifierUtilisateur(c.Utilisateur.Id, NouveauNom, NouveauLogin, agenceId, Moi);
        if (erreur == null && c.Role?.Role != RoleChoisi.Role) erreur = Session.Admin.ChangerRole(c.Utilisateur.Id, RoleChoisi.Role, Moi);
        // Nouveau mot de passe choisi par l'administrateur (vide = on garde l'ancien)
        bool nouveauMdp = erreur == null && NouveauMotDePasse != "";
        if (nouveauMdp) erreur = Session.Admin.ReinitialiserMotDePasse(c.Utilisateur.Id, NouveauMotDePasse, Moi);
        string login = NouveauLogin.Trim().ToLowerInvariant();
        if (Resultat(erreur, nouveauMdp ? $"Compte {login} modifié. Nouveau mot de passe : {NouveauMotDePasse}" : $"Compte {login} modifié."))
        {
            CompteEdite = null;
            NouveauNom = ""; NouveauLogin = ""; NouveauMotDePasse = "";
        }
    }

    private void SupprimerCompte(CompteItem c)
    {
        var reponse = System.Windows.MessageBox.Show($"Supprimer définitivement le compte « {c.Login} » ({c.Nom}) ?", "TransGest",
            System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
        if (reponse != System.Windows.MessageBoxResult.Yes) return;
        if (CompteEdite == c) CompteEdite = null;
        Resultat(Session.Admin.SupprimerUtilisateur(c.Utilisateur.Id, Moi), $"Compte {c.Login} supprimé.");
    }

    private void CreerCompte()
    {
        if (CompteEdite != null) { EnregistrerModification(); return; }
        // Une seule agence : le compte est rattaché à l'agence de l'administrateur (plus de choix de poste)
        var agence = AgenceUnique;
        if (agence == null || RoleChoisi == null) { Resultat("Choisissez le rôle de l'employé.", ""); return; }
        string login = NouveauLogin.Trim().ToLowerInvariant();
        if (Resultat(Session.Admin.CreerUtilisateur(NouveauNom, login, NouveauMotDePasse, agence.Id, RoleChoisi.Role, Moi),
                $"Compte créé : {login} ({RoleChoisi.Nom}). Donnez-lui son identifiant et son mot de passe."))
        {
            NouveauNom = ""; NouveauLogin = ""; NouveauMotDePasse = "";
        }
    }

    /// <summary>
    /// Appelé quand on clique une autre puce de rôle sur un compte. On attend la fin du clic (BeginInvoke)
    /// avant de recharger la liste, et on la recharge même en cas d'erreur pour réafficher le vrai rôle.
    /// </summary>
    private void ChangerRole(CompteItem c, RoleChoix role) =>
        System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            if (!Resultat(Session.Admin.ChangerRole(c.Utilisateur.Id, role.Role, Moi), $"{c.Nom} est maintenant {role.Nom}. Le changement compte à sa prochaine connexion."))
                Actualiser();
        });

    /// <summary>Génère un mot de passe provisoire (8 caractères sans lettres ambiguës) et l'affiche à l'administrateur.</summary>
    private void Reinitialiser(CompteItem c)
    {
        const string alphabet = "abcdefghjkmnpqrstuvwxyz23456789";
        string provisoire = new(Enumerable.Range(0, 8).Select(_ => alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)]).ToArray());
        if (!Resultat(Session.Admin.ReinitialiserMotDePasse(c.Utilisateur.Id, provisoire, Moi),
            $"Nouveau mot de passe de {c.Login} : {provisoire} (à lui transmettre).")) return;
        // Le mot de passe s'affiche dans une fenêtre (on ne peut pas le rater) et il est copié : sinon l'employé ne peut plus se connecter.
        try { System.Windows.Clipboard.SetText(provisoire); } catch { /* presse-papiers occupé : pas grave */ }
        System.Windows.MessageBox.Show(
            $"Nouveau mot de passe de {c.Nom} ({c.Login}) :\n\n{provisoire}\n\nIl est copié dans le presse-papiers. Transmettez-le à l'employé : l'ancien ne marche plus.",
            "Mot de passe réinitialisé", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
    }

    // ------------------------------------------------------------------
    // Agences et lignes
    // ------------------------------------------------------------------

    private string _agenceNom = "", _agenceVille = "", _agenceCode = "";
    public string AgenceNom { get => _agenceNom; set => Changer(ref _agenceNom, value); }
    public string AgenceVille { get => _agenceVille; set => Changer(ref _agenceVille, value); }
    public string AgenceCode { get => _agenceCode; set => Changer(ref _agenceCode, value); }

    private void AjouterAgence()
    {
        if (Resultat(Session.Admin.AjouterAgence(AgenceNom, AgenceVille, AgenceCode, Moi), $"Agence {AgenceNom} créée."))
        {
            AgenceNom = ""; AgenceVille = ""; AgenceCode = "";
        }
    }

    private Agence? _depart, _arrivee;
    public Agence? AgenceDepart { get => _depart; set => Changer(ref _depart, value); }
    public Agence? AgenceArrivee { get => _arrivee; set => Changer(ref _arrivee, value); }
    private string _prixStandard = "", _prixVip = "", _duree = "";
    public string NouveauPrixStandard { get => _prixStandard; set => Changer(ref _prixStandard, value); }
    public string NouveauPrixVip { get => _prixVip; set => Changer(ref _prixVip, value); }
    public string NouvelleDuree { get => _duree; set => Changer(ref _duree, value); }

    private void AjouterLigne()
    {
        if (AgenceDepart == null || AgenceArrivee == null) { Resultat("Choisissez la ville de départ et la ville d'arrivée.", ""); return; }
        if (!Entier(NouveauPrixStandard, out int std) || !Entier(NouveauPrixVip, out int vip) || !Entier(NouvelleDuree, out int duree))
        { Resultat("Prix et durée : des nombres entiers (ex. 6000, 9000, 240).", ""); return; }
        if (Resultat(Session.Admin.AjouterLigne(AgenceDepart.Id, AgenceArrivee.Id, std, vip, duree, Moi), $"Ligne {AgenceDepart.Ville} → {AgenceArrivee.Ville} créée."))
        {
            NouveauPrixStandard = ""; NouveauPrixVip = ""; NouvelleDuree = "";
        }
    }

    private void EnregistrerLigne(LigneItem l)
    {
        if (!Entier(l.PrixStandard, out int std) || !Entier(l.PrixVip, out int vip) || !Entier(l.Duree, out int duree))
        { Resultat("Prix et durée : des nombres entiers.", ""); return; }
        Resultat(Session.Admin.ModifierLigne(l.Ligne.Id, std, vip, duree, Moi),
            $"Tarif {l.Trajet} : {Tarifs.Fcfa(std)} / VIP {Tarifs.Fcfa(vip)}. Il s'applique aux prochaines ventes.");
    }

    // ------------------------------------------------------------------
    // Cars et chauffeurs
    // ------------------------------------------------------------------

    private string _immat = "", _modele = "", _capacite = "";
    public string NouvelleImmatriculation { get => _immat; set => Changer(ref _immat, value); }
    public string NouveauModele { get => _modele; set => Changer(ref _modele, value); }
    public string NouvelleCapacite { get => _capacite; set => Changer(ref _capacite, value); }
    private bool _classeVip;
    public bool ClasseStandard { get => !_classeVip; set { if (value) { _classeVip = false; OnPropertyChanged(); OnPropertyChanged(nameof(ClasseVip)); } } }
    public bool ClasseVip { get => _classeVip; set { if (value) { _classeVip = true; OnPropertyChanged(); OnPropertyChanged(nameof(ClasseStandard)); } } }
    private Agence? _agenceVehicule;
    public Agence? AgenceVehicule { get => _agenceVehicule; set => Changer(ref _agenceVehicule, value); }

    private void AjouterVehicule()
    {
        if (AgenceVehicule == null) { Resultat("Choisissez l'agence du car.", ""); return; }
        if (!Entier(NouvelleCapacite, out int capacite)) { Resultat("Capacité : un nombre de places (ex. 30).", ""); return; }
        if (Resultat(Session.Admin.AjouterVehicule(NouvelleImmatriculation, NouveauModele, _classeVip ? Classe.Vip : Classe.Standard, capacite, AgenceVehicule.Id, Moi),
                $"Car {NouvelleImmatriculation.Trim().ToUpperInvariant()} ajouté à {AgenceVehicule.Ville}."))
        {
            NouvelleImmatriculation = ""; NouveauModele = ""; NouvelleCapacite = "";
        }
    }

    private string _chauffeurNom = "", _chauffeurTel = "", _permis = "";
    public string ChauffeurNom { get => _chauffeurNom; set => Changer(ref _chauffeurNom, value); }
    public string ChauffeurTelephone { get => _chauffeurTel; set => Changer(ref _chauffeurTel, value); }
    public string ChauffeurPermis { get => _permis; set => Changer(ref _permis, value); }
    private Agence? _agenceChauffeur;
    public Agence? AgenceChauffeur { get => _agenceChauffeur; set => Changer(ref _agenceChauffeur, value); }

    private void AjouterChauffeur()
    {
        if (AgenceChauffeur == null) { Resultat("Choisissez l'agence du chauffeur.", ""); return; }
        if (Resultat(Session.Admin.AjouterChauffeur(ChauffeurNom, ChauffeurTelephone, ChauffeurPermis, AgenceChauffeur.Id, Moi),
                $"Chauffeur {ChauffeurNom} ajouté à {AgenceChauffeur.Ville}."))
        {
            ChauffeurNom = ""; ChauffeurTelephone = ""; ChauffeurPermis = "";
        }
    }

    // ------------------------------------------------------------------
    // Règles de vente
    // ------------------------------------------------------------------

    private string _verrou = "", _franchise = "", _excedent = "", _penalite = "", _remboursement = "";
    public string DureeVerrou { get => _verrou; set => Changer(ref _verrou, value); }
    public string Franchise { get => _franchise; set => Changer(ref _franchise, value); }
    public string Excedent { get => _excedent; set => Changer(ref _excedent, value); }
    public string Penalite { get => _penalite; set => Changer(ref _penalite, value); }
    public string Remboursement { get => _remboursement; set => Changer(ref _remboursement, value); }

    private void ChargerRegles()
    {
        var p = Session.Parametres.Lire();
        DureeVerrou = p.DureeVerrouMinutes.ToString(); Franchise = p.FranchiseBagageKg.ToString();
        Excedent = p.FraisBagageExcedent.ToString(); Penalite = p.PenaliteReportPourcent.ToString();
        Remboursement = p.RemboursementPourcent.ToString();
        ColisForfait = p.ColisForfait.ToString(); ColisPrixKg = p.ColisPrixKg.ToString();
        FidPoints = p.FidelitePointsParVoyage.ToString(); FidPalier = p.FidelitePalierReduction.ToString();
        FidPourcent = p.FidelitePourcentReduction.ToString(); FidGratuit = p.FidelitePalierGratuit.ToString();
    }

    // >>> Tarif des colis (dans les règles de vente) et programme fidélité (avec les promotions)
    private string _colisForfait = "", _colisKg = "", _fidPoints = "", _fidPalier = "", _fidPourcent = "", _fidGratuit = "";
    public string ColisForfait { get => _colisForfait; set => Changer(ref _colisForfait, value); }
    public string ColisPrixKg { get => _colisKg; set => Changer(ref _colisKg, value); }
    public string FidPoints { get => _fidPoints; set { if (Changer(ref _fidPoints, value)) OnPropertyChanged(nameof(ExempleFidelite)); } }
    public string FidPalier { get => _fidPalier; set { if (Changer(ref _fidPalier, value)) OnPropertyChanged(nameof(ExempleFidelite)); } }
    public string FidPourcent { get => _fidPourcent; set { if (Changer(ref _fidPourcent, value)) OnPropertyChanged(nameof(ExempleFidelite)); } }
    public string FidGratuit { get => _fidGratuit; set { if (Changer(ref _fidGratuit, value)) OnPropertyChanged(nameof(ExempleFidelite)); } }
    public ICommand EnregistrerFideliteCommand { get; private set; } = null!;
    /// <summary>« 1 voyage = 5 pts → 4e voyage : 20 pts → 5e voyage à -50 % → 8e voyage : 40 pts → 9e voyage gratuit ».</summary>
    public string ExempleFidelite
    {
        get
        {
            if (!Entier(FidPoints, out int pts) || !Entier(FidPalier, out int palier) || !Entier(FidGratuit, out int gratuit) || pts < 1) return "";
            int v1 = (int)Math.Ceiling(palier / (double)pts), v2 = (int)Math.Ceiling(gratuit / (double)pts);
            return $"1 voyage = {pts} pts  →  {v1}e voyage : {v1 * pts} pts  →  {v1 + 1}e voyage à -{FidPourcent} %  →  {v2}e voyage : {v2 * pts} pts  →  {v2 + 1}e voyage gratuit, puis on repart à 0";
        }
    }

    private void EnregistrerFidelite()
    {
        if (!Entier(FidPoints, out int pts) || !Entier(FidPalier, out int palier) || !Entier(FidPourcent, out int pourcent) || !Entier(FidGratuit, out int gratuit))
        { Resultat("Le programme fidélité ne contient que des nombres entiers.", ""); return; }
        if (pts < 1 || palier < pts || gratuit <= palier || pourcent < 1 || pourcent > 100)
        { Resultat("Il faut : au moins 1 point par voyage, un palier de réduction plus petit que celui du voyage gratuit, et une réduction entre 1 et 100 %.", ""); return; }
        var p = Session.Parametres.Lire();
        p.FidelitePointsParVoyage = pts; p.FidelitePalierReduction = palier; p.FidelitePourcentReduction = pourcent; p.FidelitePalierGratuit = gratuit;
        Session.Parametres.Enregistrer(p);
        Session.Audit.Ajouter(Moi, "Programme fidélité modifié", $"{pts} pts/voyage · -{pourcent} % à {palier} pts · gratuit à {gratuit} pts");
        Resultat(null, "Programme fidélité enregistré. Il s'applique tout seul, en ligne et au guichet.");
    }

    private void EnregistrerRegles()
    {
        if (!Entier(DureeVerrou, out int verrou) || !Entier(Franchise, out int franchise) || !Entier(Excedent, out int excedent)
            || !Entier(Penalite, out int penalite) || !Entier(Remboursement, out int remboursement))
        { Resultat("Toutes les règles sont des nombres entiers.", ""); return; }
        if (verrou < 1 || verrou > 60) { Resultat("Blocage d'un siège : entre 1 et 60 minutes.", ""); return; }
        if (penalite > 100 || remboursement > 100) { Resultat("Les pourcentages ne dépassent pas 100.", ""); return; }

        if (!Entier(ColisForfait, out int colisForfait) || !Entier(ColisPrixKg, out int colisKg)) { Resultat("Le tarif des colis : des nombres entiers (FCFA).", ""); return; }
        // On part des règles actuelles pour ne pas effacer le programme fidélité
        var regles = Session.Parametres.Lire();
        regles.DureeVerrouMinutes = verrou; regles.FranchiseBagageKg = franchise; regles.FraisBagageExcedent = excedent;
        regles.PenaliteReportPourcent = penalite; regles.RemboursementPourcent = remboursement;
        regles.ColisForfait = colisForfait; regles.ColisPrixKg = colisKg;
        Session.Parametres.Enregistrer(regles);
        Session.Audit.Ajouter(Moi, "Règles de vente modifiées", $"verrou {verrou} min · franchise {franchise} kg · excédent {excedent} · report {penalite} %");
        Resultat(null, "Règles enregistrées. Elles s'appliquent aux prochaines ventes.");
    }

    // ------------------------------------------------------------------
    // Journal
    // ------------------------------------------------------------------

    private void ChargerJournal()
    {
        Journal.Clear();
        foreach (var e in Session.Audit.Dernieres(300))
            Journal.Add(new AuditItem(e.Date.ToString("dd/MM HH:mm:ss"), e.NomUtilisateur, e.Action, e.Motif));
    }

    private static bool Entier(string texte, out int valeur) =>
        int.TryParse(texte.Replace(" ", "").Trim(), out valeur) && valeur >= 0;
}
