using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using TransGest.App.Services;
using TransGest.Core.Models;

namespace TransGest.App.Views;

// =============================================================================
// >>> FONCTIONNALITE : ÉCRAN DE GESTION DES DONNÉES (ajouter, modifier, supprimer)
// Utilisé par l'administrateur (postes et lignes, bus et chauffeurs, clients) et par le chef d'agence (sa flotte).
// POLYMORPHISME : chaque section (Postes, Lignes, Cars, Chauffeurs, Clients) HÉRITE de SectionCrud
// et redéfinit ses colonnes, ses champs et ses 4 actions. L'écran, lui, ne connaît que SectionCrud.
// =============================================================================

/// <summary>Un champ du formulaire : un texte libre, ou une liste de choix.</summary>
public record Champ(string Cle, string Libelle, IEnumerable<object>? Choix = null, string Affichage = "", bool Mono = false, bool Scanner = false);

/// <summary>CLASSE ABSTRAITE : une section du CRUD.</summary>
public abstract class SectionCrud
{
    protected static int Admin => Session.Utilisateur!.Id;
    /// <summary>null = toutes les agences (administrateur) ; sinon seulement cette agence (chef d'agence).</summary>
    protected int? AgenceFiltre { get; init; }
    public abstract string Titre { get; }
    public abstract string Aide { get; }
    public virtual bool Recherche => false;
    public abstract (string Entete, string Chemin)[] Colonnes { get; }
    public abstract Champ[] Champs();
    public abstract System.Collections.IEnumerable Lister(string recherche);
    /// <summary>Remplit le formulaire avec la ligne choisie : clé du champ → valeur.</summary>
    public abstract Dictionary<string, object?> Valeurs(object ligne);
    public abstract string? Ajouter(Func<string, string> texte, Func<string, object?> choix);
    public abstract string? Modifier(object ligne, Func<string, string> texte, Func<string, object?> choix);
    public abstract string? Supprimer(object ligne);
    public abstract string Nom(object ligne);

    protected static bool Entier(string s, out int n) => int.TryParse(s.Replace(" ", ""), out n);

    /// <summary>« 31/12/2026 » → date ; vide → null. Renvoie false si le texte n'est pas une date.</summary>
    protected static bool DateOuVide(string s, out DateTime? date)
    {
        date = null;
        if (string.IsNullOrWhiteSpace(s)) return true;
        if (DateTime.TryParseExact(s.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" }, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var d)) { date = d; return true; }
        return false;
    }
    protected List<object> Postes() => Session.Admin.Agences().Where(a => AgenceFiltre == null || a.Id == AgenceFiltre).Cast<object>().ToList();
}

// ---------------------------------------------------------------- Postes
public sealed class SectionPostes : SectionCrud
{
    public override string Titre => "Villes desservies";
    public override string Aide => "L'agence gère une seule entreprise : ici, ce sont seulement les villes (gares) où vont les lignes. Le code de 3 lettres est imprimé sur les billets : il ne se modifie pas.";
    public override (string Entete, string Chemin)[] Colonnes => new[] { ("Code", "Code"), ("Nom", "Nom"), ("Ville", "Ville") };
    public override Champ[] Champs() => new[] { new Champ("nom", "NOM (ex. Kribi — Centre)"), new Champ("ville", "VILLE"), new Champ("code", "CODE (3 LETTRES)", Mono: true) };
    public override System.Collections.IEnumerable Lister(string r) => Session.Admin.Agences();
    public override Dictionary<string, object?> Valeurs(object l) { var a = (Agence)l; return new() { ["nom"] = a.Nom, ["ville"] = a.Ville, ["code"] = a.Code }; }
    public override string? Ajouter(Func<string, string> t, Func<string, object?> c) => Session.Admin.AjouterAgence(t("nom"), t("ville"), t("code"), Admin);
    public override string? Modifier(object l, Func<string, string> t, Func<string, object?> c) => Session.Admin.ModifierAgence(((Agence)l).Id, t("nom"), t("ville"), Admin);
    public override string? Supprimer(object l) => Session.Admin.SupprimerAgence(((Agence)l).Id, Admin);
    public override string Nom(object l) => ((Agence)l).Nom;
}

// ---------------------------------------------------------------- Lignes
public sealed class SectionLignes : SectionCrud
{
    public override string Titre => "Lignes et tarifs";
    public override string Aide => "Un trajet entre deux postes. On peut modifier les prix et la durée ; le départ et l'arrivée ne changent pas (créez une autre ligne).";
    public override (string Entete, string Chemin)[] Colonnes => new[] { ("Ligne", "."), ("Standard (FCFA)", "PrixStandard"), ("VIP (FCFA)", "PrixVip"), ("Durée (min)", "DureeMinutes") };
    public override Champ[] Champs() => new[]
    {
        new Champ("depart", "DÉPART", Postes(), "Ville"), new Champ("arrivee", "ARRIVÉE", Postes(), "Ville"),
        new Champ("std", "PRIX STANDARD (FCFA)", Mono: true), new Champ("vip", "PRIX VIP (FCFA)", Mono: true), new Champ("duree", "DURÉE (MINUTES)", Mono: true)
    };
    public override System.Collections.IEnumerable Lister(string r) => Session.Planning.Lignes();
    public override Dictionary<string, object?> Valeurs(object l)
    {
        var x = (Ligne)l;
        return new() { ["depart"] = x.AgenceDepartId, ["arrivee"] = x.AgenceArriveeId, ["std"] = x.PrixStandard.ToString(), ["vip"] = x.PrixVip.ToString(), ["duree"] = x.DureeMinutes.ToString() };
    }
    private static string? Lire(Func<string, string> t, out int std, out int vip, out int duree)
    {
        vip = duree = 0;
        return !Entier(t("std"), out std) || !Entier(t("vip"), out vip) || !Entier(t("duree"), out duree) ? "Les prix et la durée sont des nombres entiers." : null;
    }
    public override string? Ajouter(Func<string, string> t, Func<string, object?> c)
    {
        if (c("depart") is not Agence d || c("arrivee") is not Agence a) return "Choisissez le poste de départ et le poste d'arrivée.";
        return Lire(t, out int std, out int vip, out int duree) ?? DepotsEquipe.AjouterLigne(d.Id, a.Id, std, vip, duree);
    }
    // Enregistrement par le dépôt des lignes de Tracy (TransGest.Data/Depots/DepotLignes.cs)
    public override string? Modifier(object l, Func<string, string> t, Func<string, object?> c) =>
        Lire(t, out int std, out int vip, out int duree) ?? DepotsEquipe.ModifierLigne(((Ligne)l).Id, std, vip, duree);
    public override string? Supprimer(object l) => DepotsEquipe.SupprimerLigne(((Ligne)l).Id);
    public override string Nom(object l) => l.ToString() ?? "";
}

// ---------------------------------------------------------------- Cars
public sealed class SectionCars : SectionCrud
{
    public SectionCars(int? agence = null) => AgenceFiltre = agence;
    private static readonly object[] Types = { TypeDeCar.Pour(Classe.Standard), TypeDeCar.Pour(Classe.Vip) };
    public override string Titre => "Cars";
    public override string Aide => "Car Standard (2+2) ou Bus VIP (2+1), de 50 à 90 places. Un car qui a déjà roulé garde sa classe et ses places. " +
                                   "Papiers : un car dont la visite technique ou l'assurance est expirée ne peut pas être programmé. Dates au format 31/12/2026.";
    public override bool Recherche => true;
    public override (string Entete, string Chemin)[] Colonnes => new[] { ("Immatriculation", "Immatriculation"), ("Modèle", "Modele"), ("Type", "Type.Nom"), ("Places", "Capacite"),
        ("Visite technique", "FinVisiteTexte"), ("Assurance", "FinAssuranceTexte"), ("Km", "Kilometrage"), ("Papiers", "EtatPapiers") };
    public override Champ[] Champs() => new[]
    {
        new Champ("immat", "IMMATRICULATION", Mono: true), new Champ("modele", "MODÈLE (ex. Coaster)"),
        new Champ("type", "TYPE DE CAR", Types, "Description"), new Champ("places", "NOMBRE DE PLACES", Mono: true),
        new Champ("poste", "GARE DE RATTACHEMENT", Postes(), "Ville"),
        new Champ("visite", "FIN DE LA VISITE TECHNIQUE (jj/mm/aaaa)", Mono: true), new Champ("assurance", "FIN DE L'ASSURANCE (jj/mm/aaaa)", Mono: true),
        new Champ("km", "KILOMÉTRAGE", Mono: true)
    };
    /// <summary>>>> RECHERCHE : immatriculation, modèle ou état des papiers (pratique quand la flotte est grande).</summary>
    public override System.Collections.IEnumerable Lister(string r) => Session.Admin.Agences().Where(a => AgenceFiltre == null || a.Id == AgenceFiltre)
        .SelectMany(a => Session.Suivi.Vehicules(a.Id))
        .Where(v => string.IsNullOrWhiteSpace(r) || $"{v.Immatriculation} {v.Modele} {v.EtatPapiers}".Contains(r.Trim(), StringComparison.OrdinalIgnoreCase))
        .ToList();
    public override Dictionary<string, object?> Valeurs(object l)
    {
        var v = (Vehicule)l;
        return new() { ["immat"] = v.Immatriculation, ["modele"] = v.Modele, ["type"] = v.Type, ["places"] = v.Capacite.ToString(), ["poste"] = v.AgenceId,
                       ["visite"] = v.FinVisite?.ToString("dd/MM/yyyy") ?? "", ["assurance"] = v.FinAssurance?.ToString("dd/MM/yyyy") ?? "", ["km"] = v.Kilometrage.ToString() };
    }
    private static string? Lire(Func<string, string> t, Func<string, object?> c, out Classe classe, out int places, out int poste)
    {
        classe = Classe.Standard; poste = 0;
        if (!Entier(t("places"), out places)) return "Le nombre de places est un nombre entier.";
        if (c("type") is not TypeDeCar type) return "Choisissez le type de car.";
        if (c("poste") is not Agence a) return "Choisissez le poste du car.";
        if (!DateOuVide(t("visite"), out _) || !DateOuVide(t("assurance"), out _)) return "Dates de visite et d'assurance au format 31/12/2026.";
        if (t("km") != "" && !Entier(t("km"), out _)) return "Le kilométrage est un nombre entier.";
        classe = type.Classe; poste = a.Id;
        return null;
    }
    /// <summary>Après l'enregistrement du car (dépôt de l'équipe), ses papiers et son kilométrage.</summary>
    private static string? Papiers(int vehiculeId, Func<string, string> t)
    {
        DateOuVide(t("visite"), out var visite); DateOuVide(t("assurance"), out var assurance);
        Session.Suivi.EnregistrerPapiersCar(vehiculeId, visite, assurance, Entier(t("km"), out int km) ? km : null, Admin);
        return null;
    }
    public override string? Ajouter(Func<string, string> t, Func<string, object?> c)
    {
        string? erreur = Lire(t, c, out var classe, out int places, out int poste) ?? DepotsEquipe.AjouterCar(t("immat"), t("modele"), classe, places, poste);
        if (erreur != null) return erreur;
        var cree = Session.Suivi.Vehicules(poste).FirstOrDefault(v => v.Immatriculation.Equals(t("immat").Trim(), StringComparison.OrdinalIgnoreCase));
        return cree == null ? null : Papiers(cree.Id, t);
    }
    // Enregistrement par le dépôt des cars de Louis (TransGest.Data/Depots/DepotVehicules.cs)
    public override string? Modifier(object l, Func<string, string> t, Func<string, object?> c) =>
        Lire(t, c, out var classe, out int places, out int poste) ?? DepotsEquipe.ModifierCar(((Vehicule)l).Id, t("immat"), t("modele"), classe, places, poste)
        ?? Papiers(((Vehicule)l).Id, t);
    public override string? Supprimer(object l) => DepotsEquipe.SupprimerCar(((Vehicule)l).Id);
    public override string Nom(object l) => ((Vehicule)l).Immatriculation;
}

// ---------------------------------------------------------------- Chauffeurs
public sealed class SectionChauffeurs : SectionCrud
{
    public SectionChauffeurs(int? agence = null) => AgenceFiltre = agence;
    public override string Titre => "Chauffeurs";
    public override string Aide => "Un chauffeur qui a déjà conduit un voyage ne peut plus être supprimé (l'historique des voyages le garde). " +
                                   "Un chauffeur au permis expiré ne peut pas être programmé. Date au format 31/12/2026.";
    public override bool Recherche => true;
    public override (string Entete, string Chemin)[] Colonnes => new[] { ("Nom", "Nom"), ("Téléphone", "Telephone"), ("N° permis", "NumeroPermis"),
        ("Fin du permis", "FinPermisTexte"), ("Permis", "EtatPermis") };
    public override Champ[] Champs() => new[]
    {
        new Champ("nom", "NOM"), new Champ("tel", "TÉLÉPHONE"), new Champ("permis", "N° PERMIS", Mono: true), new Champ("poste", "GARE DE RATTACHEMENT", Postes(), "Ville"),
        new Champ("finpermis", "FIN DU PERMIS (jj/mm/aaaa)", Mono: true)
    };
    /// <summary>>>> RECHERCHE : nom, téléphone ou n° de permis.</summary>
    public override System.Collections.IEnumerable Lister(string r) => Session.Admin.Agences().Where(a => AgenceFiltre == null || a.Id == AgenceFiltre)
        .SelectMany(a => Session.Suivi.Chauffeurs(a.Id))
        .Where(x => string.IsNullOrWhiteSpace(r) || $"{x.Nom} {x.Telephone} {x.NumeroPermis} {x.EtatPermis}".Contains(r.Trim(), StringComparison.OrdinalIgnoreCase))
        .ToList();
    public override Dictionary<string, object?> Valeurs(object l)
    {
        var x = (Chauffeur)l;
        return new() { ["nom"] = x.Nom, ["tel"] = x.Telephone, ["permis"] = x.NumeroPermis, ["poste"] = x.AgenceId, ["finpermis"] = x.FinPermis?.ToString("dd/MM/yyyy") ?? "" };
    }
    private static string? Permis(int chauffeurId, Func<string, string> t)
    {
        if (!DateOuVide(t("finpermis"), out var fin)) return "Date de fin du permis au format 31/12/2026.";
        Session.Suivi.EnregistrerPermis(chauffeurId, fin, Admin);
        return null;
    }
    public override string? Ajouter(Func<string, string> t, Func<string, object?> c)
    {
        if (!DateOuVide(t("finpermis"), out _)) return "Date de fin du permis au format 31/12/2026.";
        if (c("poste") is not Agence a) return "Choisissez le poste du chauffeur.";
        string? erreur = DepotsEquipe.AjouterChauffeur(t("nom"), t("tel"), t("permis"), a.Id);
        if (erreur != null) return erreur;
        var cree = Session.Suivi.Chauffeurs(a.Id).Where(x => x.Nom.Equals(t("nom").Trim(), StringComparison.OrdinalIgnoreCase)).OrderByDescending(x => x.Id).FirstOrDefault();
        return cree == null ? null : Permis(cree.Id, t);
    }
    // Enregistrement par le dépôt des chauffeurs de Louis (TransGest.Data/Depots/DepotChauffeurs.cs)
    public override string? Modifier(object l, Func<string, string> t, Func<string, object?> c) =>
        !DateOuVide(t("finpermis"), out _) ? "Date de fin du permis au format 31/12/2026."
        : c("poste") is Agence a ? DepotsEquipe.ModifierChauffeur(((Chauffeur)l).Id, t("nom"), t("tel"), t("permis"), a.Id) ?? Permis(((Chauffeur)l).Id, t)
        : "Choisissez le poste du chauffeur.";
    public override string? Supprimer(object l) => DepotsEquipe.SupprimerChauffeur(((Chauffeur)l).Id);
    public override string Nom(object l) => ((Chauffeur)l).Nom;
}

// ---------------------------------------------------------------- Clients
public sealed class SectionClients : SectionCrud
{
    public override string Titre => "Clients";
    public override string Aide => "Les voyageurs. Le bouton « Scanner la CNI » remplit le nom et le numéro avec la webcam ; la saisie manuelle reste possible. Mot de passe oublié sans e-mail : vérifiez la CNI, choisissez le client, tapez un nouveau mot de passe et enregistrez.";
    public override bool Recherche => true;
    public override (string Entete, string Chemin)[] Colonnes => new[] { ("Nom", "Nom"), ("Téléphone", "Telephone"), ("N° CNI", "Cni"), ("E-mail", "Email") };
    public override Champ[] Champs() => new[]
    {
        new Champ("nom", "NOM ET PRÉNOMS", Scanner: true), new Champ("tel", "TÉLÉPHONE"), new Champ("cni", "N° CNI", Mono: true), new Champ("email", "E-MAIL (facultatif)"),
        // Secours du mot de passe oublié : l'agent vérifie la CNI du client puis lui donne un nouveau mot de passe pour l'espace voyageur
        new Champ("mdp", "NOUVEAU MOT DE PASSE ESPACE VOYAGEUR (seulement s'il l'a oublié, après vérification de la CNI)", Mono: true)
    };
    public override System.Collections.IEnumerable Lister(string r) => Session.Admin.Clients(r);
    public override Dictionary<string, object?> Valeurs(object l)
    {
        var x = (Client)l;
        return new() { ["nom"] = x.Nom, ["tel"] = x.Telephone, ["cni"] = x.Cni, ["email"] = x.Email, ["mdp"] = "" };
    }
    // Enregistrement par le dépôt des clients de Tracy (TransGest.Data/Depots/DepotClients.cs) ; l'e-mail est ajouté par l'application
    public override string? Ajouter(Func<string, string> t, Func<string, object?> c) => DepotsEquipe.AjouterClient(t("nom"), t("tel"), t("cni"), t("email"));
    public override string? Modifier(object l, Func<string, string> t, Func<string, object?> c)
    {
        int id = ((Client)l).Id;
        string? erreur = DepotsEquipe.ModifierClient(id, t("nom"), t("tel"), t("cni"), t("email"));
        if (erreur == null && t("mdp") != "") erreur = Session.Clients.DefinirMotDePasse(id, t("mdp"));
        return erreur;
    }
    public override string? Supprimer(object l) => DepotsEquipe.SupprimerClient(((Client)l).Id);
    public override string Nom(object l) => ((Client)l).Nom;
}

// =============================================================================
// L'écran
// =============================================================================
public partial class CrudView : UserControl, IFermable
{
    private readonly SectionCrud[] _sections;
    private SectionCrud _section;
    private readonly Dictionary<string, TextBox> _textes = new();
    private readonly Dictionary<string, ComboBox> _listes = new();

    public CrudView() : this(new SectionPostes(), new SectionLignes(), new SectionCars(), new SectionChauffeurs(), new SectionClients()) { }

    /// <summary>Un écran avec seulement les sections voulues (ex. bus + chauffeurs).</summary>
    public CrudView(params SectionCrud[] sections)
    {
        InitializeComponent();
        _sections = sections;
        _section = _sections[0];
        foreach (var s in _sections)
        {
            var bouton = new RadioButton { Content = s.Titre, GroupName = "SectionCrud", Style = (Style)FindResource("Pastille"), IsChecked = s == _section };
            bouton.Checked += (_, _) => Afficher(s);
            Sections.Children.Add(bouton);
        }
        if (_sections.Length == 1) Sections.Visibility = Visibility.Collapsed;   // une seule section : pas besoin de boutons
        Afficher(_section);
        Session.Surveillance.DonneesModifiees += Recharger;   // une modification sur une autre machine apparaît ici aussi
    }

    public void Fermer() => Session.Surveillance.DonneesModifiees -= Recharger;

    private void Afficher(SectionCrud s)
    {
        _section = s;
        TxtTitreListe.Text = s.Titre.ToUpperInvariant();
        TxtTitreFormulaire.Text = s.Titre.ToUpperInvariant();
        TxtAide.Text = s.Aide;
        TxtRecherche.Visibility = s.Recherche ? Visibility.Visible : Visibility.Collapsed;
        TxtRecherche.Text = "";

        Grille.Columns.Clear();
        foreach (var (entete, chemin) in s.Colonnes)
            Grille.Columns.Add(new DataGridTextColumn { Header = entete, Binding = new Binding(chemin), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

        ConstruireFormulaire();
        Message("", true);
        Recharger();
    }

    private void ConstruireFormulaire()
    {
        Formulaire.Children.Clear(); _textes.Clear(); _listes.Clear();
        foreach (var champ in _section.Champs())
        {
            var entete = new DockPanel { Margin = new Thickness(0, 0, 0, 2) };
            if (champ.Scanner)
            {
                var scan = new Button { Content = "Scanner la CNI", Style = (Style)FindResource("BoutonContour"), Height = 28, Padding = new Thickness(10, 0, 10, 0) };
                scan.Click += (_, _) => ScannerCni();
                DockPanel.SetDock(scan, Dock.Right);
                entete.Children.Add(scan);
            }
            entete.Children.Add(new TextBlock { Text = champ.Libelle, Style = (Style)FindResource("Etiquette"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0) });
            Formulaire.Children.Add(entete);

            if (champ.Choix != null)
            {
                var choix = champ.Choix.ToList();
                var liste = new ComboBox { ItemsSource = choix, DisplayMemberPath = champ.Affichage, Height = 38, Margin = new Thickness(0, 4, 0, 12) };
                if (choix.Count == 1) liste.SelectedIndex = 0;   // ex. le chef d'agence : son seul poste est déjà choisi
                _listes[champ.Cle] = liste;
                Formulaire.Children.Add(liste);
            }
            else
            {
                var texte = new TextBox { Margin = new Thickness(0, 4, 0, 12) };
                if (champ.Mono) texte.FontFamily = (System.Windows.Media.FontFamily)FindResource("Mono");
                _textes[champ.Cle] = texte;
                Formulaire.Children.Add(texte);
            }
        }
    }

    private string Texte(string cle) => _textes.TryGetValue(cle, out var t) ? t.Text.Trim() : "";
    private object? Choix(string cle) => _listes.TryGetValue(cle, out var l) ? l.SelectedItem : null;

    private void Recharger()
    {
        object? choisi = Grille.SelectedItem;
        Grille.ItemsSource = _section.Lister(TxtRecherche.Text);
        if (choisi is EntiteBase e)
            Grille.SelectedItem = Grille.Items.OfType<EntiteBase>().FirstOrDefault(x => x.Id == e.Id && x.GetType() == e.GetType());
    }

    private void OnRecherche(object sender, TextChangedEventArgs e) { if (_section.Recherche) Recharger(); }

    // >>> FONCTIONNALITE : LIRE (choisir une ligne remplit le formulaire)
    private void OnSelection(object sender, SelectionChangedEventArgs e)
    {
        if (Grille.SelectedItem == null) return;
        foreach (var (cle, valeur) in _section.Valeurs(Grille.SelectedItem))
        {
            if (_textes.TryGetValue(cle, out var t)) t.Text = valeur?.ToString() ?? "";
            else if (_listes.TryGetValue(cle, out var l))
                l.SelectedItem = valeur is int id ? l.Items.OfType<EntiteBase>().FirstOrDefault(x => x.Id == id) : valeur;
        }
        Message("", true);
    }

    // >>> FONCTIONNALITE : CRÉER
    private void OnAjouter(object sender, RoutedEventArgs e) => Resultat(_section.Ajouter(Texte, Choix), "Ajouté.");

    // >>> FONCTIONNALITE : MODIFIER
    private void OnModifier(object sender, RoutedEventArgs e)
    {
        if (Grille.SelectedItem == null) { Message("Choisissez d'abord une ligne dans la liste.", false); return; }
        Resultat(_section.Modifier(Grille.SelectedItem, Texte, Choix), "Modifié.");
    }

    // >>> FONCTIONNALITE : SUPPRIMER (avec confirmation)
    private void OnSupprimer(object sender, RoutedEventArgs e)
    {
        if (Grille.SelectedItem == null) { Message("Choisissez d'abord une ligne dans la liste.", false); return; }
        if (MessageBox.Show($"Supprimer « {_section.Nom(Grille.SelectedItem)} » ?", "TransGest", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        if (Resultat(_section.Supprimer(Grille.SelectedItem), "Supprimé.")) Vider();
    }

    private void OnVider(object sender, RoutedEventArgs e) { Vider(); Message("", true); }

    private void Vider()
    {
        Grille.SelectedItem = null;
        foreach (var t in _textes.Values) t.Text = "";
        foreach (var l in _listes.Values) l.SelectedIndex = l.Items.Count == 1 ? 0 : -1;
    }

    private bool Resultat(string? erreur, string ok)
    {
        if (erreur != null) { Message(erreur, false); return false; }
        Message(ok, true);
        Recharger();
        return true;
    }

    private void Message(string texte, bool ok)
    {
        TxtMessage.Text = texte;
        TxtMessage.Foreground = (System.Windows.Media.Brush)FindResource(ok ? "Vert" : "Rouge");
        TxtMessage.Visibility = texte == "" ? Visibility.Collapsed : Visibility.Visible;
    }

    // >>> FONCTIONNALITE : SCAN DE LA CNI dans la fiche client
    private void ScannerCni()
    {
        var fenetre = ScanCniWindow.Creer();
        if (fenetre.ShowDialog() != true) return;
        if (fenetre.NomLu != "" && _textes.TryGetValue("nom", out var nom)) nom.Text = fenetre.NomLu;
        if (fenetre.CniLue != "" && _textes.TryGetValue("cni", out var cni)) cni.Text = fenetre.CniLue;
        Message("CNI lue : vérifiez le nom et le numéro, complétez le téléphone, puis Ajouter ou Modifier.", true);
    }
}
