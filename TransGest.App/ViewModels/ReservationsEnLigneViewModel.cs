using System.Collections.ObjectModel;
using System.Windows.Input;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Une réservation en ligne dans la liste du caissier.</summary>
public class ResaItem
{
    public ReservationEnLigne Resa { get; }
    public ResaItem(ReservationEnLigne r) => Resa = r;
    public string Code => Resa.Code;
    public string Client => $"{Resa.Client} · {Resa.Telephone}";
    public string Voyage => $"{Resa.Trajet} · {Resa.Depart:dd/MM HH:mm}";
    public string Billets => string.Join("  ·  ", Resa.Billets.Select(b => $"siège {b.Siege:00} {b.NomPassager}" + (b.Statut == StatutBillet.Annule ? " (annulé)" : "")));
    public bool Confirmee => Resa.ConfirmeeLe != null;
    public string Etat => Confirmee ? $"CONFIRMÉE · {Resa.ConfirmeeLe:dd/MM HH:mm}" : "À CONFIRMER";
}

/// <summary>Un passager à vérifier : le caissier compare la CNI et pèse le bagage.</summary>
public class PassagerConfirmation : ViewModelBase
{
    private readonly Action _changement;
    public PassagerConfirmation(Billet b, Action changement) { Billet = b; _cni = b.Cni; _changement = changement; }
    public Billet Billet { get; }
    public string Titre => $"SIÈGE {Billet.Siege:00} · {Billet.NomPassager}";
    private string _cni, _bagage = "";
    public string Cni { get => _cni; set => Changer(ref _cni, value); }
    public string Bagage { get => _bagage; set { if (Changer(ref _bagage, value)) _changement(); } }
    public double? Poids => double.TryParse(Bagage.Replace(',', '.'), System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture, out var kg) && kg > 0 ? kg : null;
}

/// <summary>
/// Onglet « Réservations en ligne » du caissier : le client arrive avec son code (ou donne son nom / téléphone),
/// le caissier retrouve la réservation, vérifie la CNI de chaque passager, pèse les bagages (excédent encaissé),
/// puis CONFIRME : le vrai billet et les étiquettes bagages sont imprimés. Sans cela, l'embarquement est refusé.
/// </summary>
public class ReservationsEnLigneViewModel : ViewModelBase
{
    private readonly Parametres _regles = Session.Parametres.Lire();
    public ObservableCollection<ResaItem> Resultats { get; } = new();
    public ObservableCollection<PassagerConfirmation> Passagers { get; } = new();
    public ICommand ChoisirCommand { get; }
    public ICommand ConfirmerCommand { get; }

    public ReservationsEnLigneViewModel()
    {
        ChoisirCommand = new Commande(p => { if (p is ResaItem r) Choisir(r); });
        ConfirmerCommand = new Commande(Confirmer, () => Choisie != null && !Choisie.Confirmee);
        Rechercher();
        Session.Surveillance.DonneesModifiees += Rechercher;
    }

    private string _recherche = "";
    /// <summary>Code de réservation, nom, téléphone ou n° de billet.</summary>
    public string Recherche { get => _recherche; set { if (Changer(ref _recherche, value)) Rechercher(); } }

    public string TitreListe => Recherche.Trim() == "" ? "RÉSERVATIONS EN LIGNE À CONFIRMER" : "RÉSULTATS";
    public bool Vide => Resultats.Count == 0;

    /// <summary>Le message quand la liste est vide : on explique pourquoi un code n'est pas trouvé ici (autre poste, voyage parti…).</summary>
    public string RaisonVide => Recherche.Trim() == ""
        ? "Aucune réservation en ligne en attente."
        : Session.Reservations.PourquoiIntrouvable(Session.Utilisateur!.AgenceId, Recherche, DateTime.Now)
          ?? "Aucune réservation ne correspond. Vérifiez le code (6 caractères), le nom ou le téléphone.";

    private void Rechercher()
    {
        int? choisie = Choisie?.Resa.Id;
        Resultats.Clear();
        foreach (var r in Session.Reservations.Rechercher(Session.Utilisateur!.AgenceId, Recherche, DateTime.Now)) Resultats.Add(new ResaItem(r));
        OnPropertyChanged(nameof(Vide)); OnPropertyChanged(nameof(TitreListe)); OnPropertyChanged(nameof(RaisonVide));
        // la réservation ouverte reste ouverte (relue : elle a peut-être été confirmée à un autre guichet)
        if (choisie != null)
        {
            var maj = Resultats.FirstOrDefault(r => r.Resa.Id == choisie);
            if (maj != null && maj.Confirmee != Choisie!.Confirmee) Choisir(maj);
        }
    }

    private ResaItem? _choisie;
    public ResaItem? Choisie { get => _choisie; private set { if (Changer(ref _choisie, value)) OnPropertyChanged(nameof(DetailVisible)); } }
    public bool DetailVisible => Choisie != null;

    private void Choisir(ResaItem r)
    {
        Choisie = r;
        Passagers.Clear();
        foreach (var b in r.Resa.Billets.Where(b => b.Statut == StatutBillet.Valide)) Passagers.Add(new PassagerConfirmation(b, Recalculer));
        Message = r.Confirmee ? $"Déjà confirmée le {r.Resa.ConfirmeeLe:dd/MM à HH:mm} par {r.Resa.ConfirmeePar}." : "";
        MessageOk = r.Confirmee;
        Recalculer();
    }

    // L'excédent bagage éventuel
    public int Excedent => Passagers.Sum(p => p.Poids is double kg ? Tarifs.FraisBagage(kg, _regles) : 0);
    public string ExcedentTexte => Excedent == 0 ? "Pas d'excédent bagage à payer" : $"Excédent bagages à encaisser : {Tarifs.Fcfa(Excedent)}";
    private void Recalculer() => OnPropertyChanged(nameof(ExcedentTexte));

    private MoyenPaiement _moyen = MoyenPaiement.Especes;
    public bool Especes { get => _moyen == MoyenPaiement.Especes; set { if (value) ChangerMoyen(MoyenPaiement.Especes); } }
    public bool OrangeMoney { get => _moyen == MoyenPaiement.OrangeMoney; set { if (value) ChangerMoyen(MoyenPaiement.OrangeMoney); } }
    public bool MtnMomo { get => _moyen == MoyenPaiement.MtnMomo; set { if (value) ChangerMoyen(MoyenPaiement.MtnMomo); } }
    private void ChangerMoyen(MoyenPaiement m)
    {
        _moyen = m;
        OnPropertyChanged(nameof(Especes)); OnPropertyChanged(nameof(OrangeMoney)); OnPropertyChanged(nameof(MtnMomo));
    }

    private string _message = "";
    public string Message { get => _message; private set => Changer(ref _message, value); }
    private bool _messageOk;
    public bool MessageOk { get => _messageOk; private set => Changer(ref _messageOk, value); }

    private void Confirmer()
    {
        var resa = Choisie!.Resa;
        if (Passagers.Any(p => string.IsNullOrWhiteSpace(p.Cni)))
        {
            Message = "Notez le n° de CNI de chaque passager (vérifié sur la pièce d'identité).";
            MessageOk = false;
            return;
        }
        var u = Session.Utilisateur!;
        var (erreur, bagages) = Session.Reservations.Confirmer(resa.Id,
            Passagers.ToDictionary(p => p.Billet.Id, p => (p.Cni, p.Poids)), u.Id, _moyen, DateTime.Now);
        if (erreur != null) { Message = erreur; MessageOk = false; return; }

        try
        {
            var depart = Session.Departs.ParId(resa.DepartId)!;
            var billets = Passagers.Select(p => { p.Billet.Cni = p.Cni.Trim(); return p.Billet; }).ToList();
            BilletPdf.Ouvrir(BilletPdf.Generer(depart, billets, bagages, u.Nom, _moyen));
        }
        catch (Exception ex) { Message = "Confirmée, mais le PDF n'a pas pu être créé : " + ex.Message; MessageOk = false; return; }

        Message = $"Réservation {resa.Code} confirmée : billet(s) imprimé(s)." + (bagages.Count > 0 ? $" {bagages.Count} étiquette(s) bagage." : "");
        MessageOk = true;
        Recherche = "";
        Choisie = null;
        Passagers.Clear();
        Rechercher();
    }

    public void Fermer() => Session.Surveillance.DonneesModifiees -= Rechercher;
}
