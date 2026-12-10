using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;

namespace TransGest.App.ViewModels;

/// <summary>Un départ proposé pour le colis (aujourd'hui et les 2 jours suivants, pas encore parti).</summary>
public record DepartColisItem(Depart Depart)
{
    public string Libelle => $"Car {Depart.Vehicule?.Immatriculation} · {Depart.Ligne} · départ {Depart.DateHeure:ddd dd/MM à HH:mm}";
}

/// <summary>Un colis dans la liste « Colis récents » du caissier.</summary>
public record ColisItem(Colis Colis)
{
    public string Code => Colis.Code;
    public string Qui => $"{Colis.ExpediteurNom} → {Colis.DestinataireNom}";
    public string Detail => $"{Colis.Trajet} · {Colis.DateDepart:dd/MM HH:mm} · {Colis.Poids:0.#} kg";
    public string Etat => Colis.Statut switch
    {
        StatutColis.EnRoute => "En route",
        StatutColis.Arrive => "Arrivé",
        StatutColis.Retire => "Retiré",
        _ => Colis.Charge ? "Chargé" : "Enregistré"
    };
}

/// <summary>
/// >>> FONCTIONNALITE : ENVOI DE COLIS — l'onglet « Colis » du caissier : enregistrer un colis (prix selon le poids,
/// étiquette PDF), le remettre au destinataire (code + CNI), et suivre les colis récents.
/// </summary>
public class ColisViewModel : ViewModelBase
{
    private readonly Parametres _regles = Session.Parametres.Lire();
    private int Moi => Session.Utilisateur!.Id;

    public ColisViewModel()
    {
        EnregistrerCommand = new Commande(Enregistrer);
        RetirerCommand = new Commande(Retirer);
        ImprimerCommand = new Commande(p => { if (p is ColisItem c) Imprimer(c.Colis); });
        Charger();
        Session.Surveillance.DonneesModifiees += Charger;
    }

    // ---------------- Enregistrer ----------------
    private string _expNom = "", _expTel = "", _expEmail = "", _expCni = "", _destNom = "", _destTel = "", _destEmail = "",
                   _contenu = "", _poids = "", _valeur = "", _message = "";
    public string ExpNom { get => _expNom; set => Changer(ref _expNom, value); }
    public string ExpTel { get => _expTel; set => Changer(ref _expTel, value); }
    public string ExpEmail { get => _expEmail; set => Changer(ref _expEmail, value); }
    public string ExpCni { get => _expCni; set => Changer(ref _expCni, value); }
    public string DestNom { get => _destNom; set => Changer(ref _destNom, value); }
    public string DestTel { get => _destTel; set => Changer(ref _destTel, value); }
    public string DestEmail { get => _destEmail; set => Changer(ref _destEmail, value); }
    public string Contenu { get => _contenu; set => Changer(ref _contenu, value); }
    public string Poids { get => _poids; set { if (Changer(ref _poids, value)) foreach (var n in new[] { nameof(PrixTexte), nameof(DetailPrix) }) OnPropertyChanged(n); } }
    public string Valeur { get => _valeur; set => Changer(ref _valeur, value); }
    private bool _fragile;
    public bool Fragile { get => _fragile; set => Changer(ref _fragile, value); }
    public string Message { get => _message; private set => Changer(ref _message, value); }
    private bool _messageOk;
    public bool MessageOk { get => _messageOk; private set => Changer(ref _messageOk, value); }

    public ObservableCollection<DepartColisItem> Departs { get; } = new();
    private DepartColisItem? _depart;
    public DepartColisItem? Depart { get => _depart; set => Changer(ref _depart, value); }

    private double? Kg => double.TryParse(Poids.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var kg) && kg > 0 ? kg : null;
    public string PrixTexte => Kg is double kg ? Tarifs.Fcfa(Tarifs.PrixColis(kg, _regles)) : "—";
    public string DetailPrix => Kg is double kg && kg > Tarifs.ColisPoidsForfait
        ? $"Forfait {Tarifs.Fcfa(_regles.ColisForfait)} jusqu'à {Tarifs.ColisPoidsForfait:0} kg + {Math.Ceiling(kg - Tarifs.ColisPoidsForfait):0} kg × {Tarifs.Fcfa(_regles.ColisPrixKg)}"
        : $"Forfait {Tarifs.Fcfa(_regles.ColisForfait)} jusqu'à {Tarifs.ColisPoidsForfait:0} kg, puis {Tarifs.Fcfa(_regles.ColisPrixKg)} par kg en plus";

    private MoyenPaiement _moyen = MoyenPaiement.Especes;
    public bool Especes { get => _moyen == MoyenPaiement.Especes; set { if (value) ChangerMoyen(MoyenPaiement.Especes); } }
    public bool OrangeMoney { get => _moyen == MoyenPaiement.OrangeMoney; set { if (value) ChangerMoyen(MoyenPaiement.OrangeMoney); } }
    public bool MtnMomo { get => _moyen == MoyenPaiement.MtnMomo; set { if (value) ChangerMoyen(MoyenPaiement.MtnMomo); } }
    private void ChangerMoyen(MoyenPaiement m)
    {
        _moyen = m;
        OnPropertyChanged(nameof(Especes)); OnPropertyChanged(nameof(OrangeMoney)); OnPropertyChanged(nameof(MtnMomo));
    }

    public ICommand EnregistrerCommand { get; }
    private void Enregistrer()
    {
        if (Depart == null) { Afficher("Choisissez le départ avec lequel le colis part.", false); return; }
        if (Kg is not double kg) { Afficher("Indiquez le poids du colis (en kg).", false); return; }
        var colis = new Colis
        {
            DepartId = Depart.Depart.Id, ExpediteurNom = ExpNom, ExpediteurTelephone = ExpTel, ExpediteurEmail = ExpEmail, ExpediteurCni = ExpCni,
            DestinataireNom = DestNom, DestinataireTelephone = DestTel, DestinataireEmail = DestEmail, Contenu = Contenu, Poids = kg,
            Valeur = int.TryParse(Valeur.Replace(" ", ""), out int v) ? v : 0, Fragile = Fragile, Moyen = _moyen
        };
        var (cree, erreur) = Session.Colis.Enregistrer(colis, Moi, DateTime.Now);
        if (cree == null) { Afficher(erreur ?? "Erreur.", false); return; }
        MailsColis.Enregistre(cree);
        Imprimer(cree);
        Afficher($"Colis {cree.Code} enregistré · {Tarifs.Fcfa(cree.Prix)}. Étiquette ouverte ; un e-mail est parti à l'expéditeur et au destinataire.", true);
        ExpNom = ExpTel = ExpEmail = ExpCni = DestNom = DestTel = DestEmail = Contenu = Poids = Valeur = "";
        Fragile = false;
        Charger();
    }

    private static void Imprimer(Colis k)
    {
        try { BilletPdf.Ouvrir(BilletPdf.EtiquetteColis(k)); }
        catch { /* pas de lecteur PDF : le colis est quand même enregistré */ }
    }

    // ---------------- Retrait ----------------
    private string _codeRetrait = "", _cniRetrait = "", _messageRetrait = "";
    public string CodeRetrait { get => _codeRetrait; set => Changer(ref _codeRetrait, value); }
    public string CniRetrait { get => _cniRetrait; set => Changer(ref _cniRetrait, value); }
    public string MessageRetrait { get => _messageRetrait; private set => Changer(ref _messageRetrait, value); }
    public ICommand RetirerCommand { get; }
    public ICommand ImprimerCommand { get; }
    private void Retirer()
    {
        string code = CodeRetrait.Trim().ToUpperInvariant();
        if (code != "" && !code.StartsWith("COL-")) code = "COL-" + code;
        var (k, erreur) = Session.Colis.Retirer(code, CniRetrait, Moi, DateTime.Now);
        if (k == null) { MessageRetrait = erreur ?? ""; return; }
        MailsColis.Retire(k);
        MessageRetrait = $"Colis {k.Code} remis à {k.DestinataireNom}. L'expéditeur est prévenu par e-mail.";
        CodeRetrait = CniRetrait = "";
        Charger();
    }

    // ---------------- Liste ----------------
    public ObservableCollection<ColisItem> Recents { get; } = new();

    private void Charger()
    {
        int agence = Session.Utilisateur!.AgenceId;
        int? choisi = Depart?.Depart.Id;
        Departs.Clear();
        for (int j = 0; j <= 2; j++)
            foreach (var d in Session.Departs.DuJour(agence, DateTime.Today.AddDays(j)).Where(d => d.Statut < StatutDepart.Parti && d.DateHeure > DateTime.Now))
                Departs.Add(new DepartColisItem(d));
        Depart = Departs.FirstOrDefault(d => d.Depart.Id == choisi) ?? Departs.FirstOrDefault();
        Recents.Clear();
        foreach (var k in Session.Colis.Recents(agence)) Recents.Add(new ColisItem(k));
    }

    private void Afficher(string texte, bool ok) { Message = texte; MessageOk = ok; }

    public void Fermer() => Session.Surveillance.DonneesModifiees -= Charger;
}
