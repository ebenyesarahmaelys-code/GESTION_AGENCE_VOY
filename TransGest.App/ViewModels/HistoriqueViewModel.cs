using System.Collections.ObjectModel;
using System.Windows.Input;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.ViewModels;

/// <summary>Une vente affichée dans l'historique.</summary>
public class VenteItem
{
    public LigneVente Vente { get; }
    public VenteItem(LigneVente v) => Vente = v;

    public string Numero => Vente.Numero;
    public string DateVente => Vente.DateVente.ToString("dd/MM HH:mm");
    public string Voyage => $"{Vente.Trajet} · {Vente.DateDepart:dd/MM HH:mm} · V{Vente.Vague}";
    /// <summary>Le code d'embarquement (lettre du voyage + siège), ex. A33.</summary>
    public string Siege => $"{Vente.Lettre}{Vente.Siege:00}" + (Vente.Classe == Classe.Vip ? " VIP" : "");
    public string Passager => Vente.Passager;
    public string Contact => $"{Vente.Telephone}" + (string.IsNullOrWhiteSpace(Vente.Cni) ? "" : $" · CNI {Vente.Cni}");
    public int Montant => Vente.Prix + Vente.FraisBagages;
    public string MontantTexte => Tarifs.Fcfa(Montant);
    public string Paiement => $"{Moyen(Vente.Moyen)} · {Vente.Vendeur}";
    /// <summary>Annuler ou reporter : seulement un billet valide dont le car n'est pas encore parti.</summary>
    public bool PeutModifier => Vente.Statut == StatutBillet.Valide && Vente.DateDepart > DateTime.Now;
    public string Statut => Vente.Statut switch
    {
        StatutBillet.Utilise => "EMBARQUÉ",
        StatutBillet.Annule => "ANNULÉ",
        StatutBillet.Reporte => "REPORTÉ",
        _ => "VALIDE"
    };

    private static string Moyen(MoyenPaiement m) => m switch
    {
        MoyenPaiement.OrangeMoney => "Orange Money",
        MoyenPaiement.MtnMomo => "MTN MoMo",
        _ => "Espèces"
    };
}

/// <summary>
/// Historique des ventes du caissier : retrouver quelqu'un par nom, téléphone, CNI ou numéro de billet,
/// voir le total encaissé sur la période, et réimprimer un billet (duplicata).
/// </summary>
public class HistoriqueViewModel : ViewModelBase
{
    public ObservableCollection<VenteItem> Ventes { get; } = new();
    public ICommand ReimprimerCommand { get; }
    public ICommand ActualiserCommand { get; }
    public ICommand AnnulerCommand { get; }

    public HistoriqueViewModel()
    {
        ReimprimerCommand = new Commande(p => { if (p is VenteItem v) Reimprimer(v); });
        ActualiserCommand = new Commande(Actualiser);
        AnnulerCommand = new Commande(p => { if (p is VenteItem v) Annuler(v); });
        Actualiser();
        Session.Surveillance.DonneesModifiees += Actualiser;
    }

    public void Fermer() => Session.Surveillance.DonneesModifiees -= Actualiser;

    private string _recherche = "";
    /// <summary>Nom, téléphone, CNI ou numéro de billet. La liste se met à jour à chaque frappe.</summary>
    public string Recherche { get => _recherche; set { if (Changer(ref _recherche, value)) Actualiser(); } }

    // Période : aujourd'hui / 7 jours / 30 jours
    private int _jours = 1;
    public bool Aujourdhui { get => _jours == 1; set { if (value) ChangerPeriode(1); } }
    public bool SeptJours { get => _jours == 7; set { if (value) ChangerPeriode(7); } }
    public bool TrenteJours { get => _jours == 30; set { if (value) ChangerPeriode(30); } }
    private void ChangerPeriode(int jours)
    {
        _jours = jours;
        OnPropertyChanged(nameof(Aujourdhui)); OnPropertyChanged(nameof(SeptJours)); OnPropertyChanged(nameof(TrenteJours));
        Actualiser();
    }

    // Mes ventes seulement, ou toute l'agence
    private bool _mesVentes = true;
    public bool MesVentes { get => _mesVentes; set { if (value && !_mesVentes) { _mesVentes = true; Bascule(); } } }
    public bool ToutesLesVentes { get => !_mesVentes; set { if (value && _mesVentes) { _mesVentes = false; Bascule(); } } }
    private void Bascule()
    {
        OnPropertyChanged(nameof(MesVentes)); OnPropertyChanged(nameof(ToutesLesVentes));
        Actualiser();
    }

    private string _resume = "";
    public string Resume { get => _resume; private set => Changer(ref _resume, value); }

    private string _message = "";
    public string Message { get => _message; private set => Changer(ref _message, value); }

    public bool Vide => Ventes.Count == 0;

    public void Actualiser()
    {
        var u = Session.Utilisateur!;
        var resultats = Session.Ventes.Rechercher(u.AgenceId, Recherche, DateTime.Today.AddDays(1 - _jours), DateTime.Today,
            _mesVentes ? u.Id : null);
        Ventes.Clear();
        foreach (var v in resultats) Ventes.Add(new VenteItem(v));

        var valides = Ventes.Where(v => v.Vente.Statut != StatutBillet.Annule).ToList();
        Resume = $"{valides.Count} billet(s) · {Tarifs.Fcfa(valides.Sum(v => v.Montant))} encaissés" +
                 $" · Espèces {Tarifs.Fcfa(Somme(valides, MoyenPaiement.Especes))}" +
                 $" · Orange Money {Tarifs.Fcfa(Somme(valides, MoyenPaiement.OrangeMoney))}" +
                 $" · MTN MoMo {Tarifs.Fcfa(Somme(valides, MoyenPaiement.MtnMomo))}";
        OnPropertyChanged(nameof(Vide));
    }

    private static int Somme(IEnumerable<VenteItem> v, MoyenPaiement m) => v.Where(x => x.Vente.Moyen == m).Sum(x => x.Montant);

    /// <summary>Annulation au guichet : on affiche le montant remboursé AVANT de confirmer.</summary>
    private void Annuler(VenteItem v)
    {
        int montant = Session.Reservations.MontantRemboursement(v.Vente.BilletId, DateTime.Now);
        var reponse = System.Windows.MessageBox.Show(
            $"Annuler le billet {v.Numero} de {v.Passager} ?\n\nÀ rembourser au client : {Tarifs.Fcfa(montant)} ({Session.Parametres.Lire().RemboursementPourcent} % du prix).\nLa place {v.Vente.Siege:00} redevient libre.",
            "Annulation", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
        if (reponse != System.Windows.MessageBoxResult.Yes) return;
        var (erreur, rembourse) = Session.Reservations.Annuler(v.Vente.BilletId, Session.Utilisateur!.Id, v.Vente.Moyen, DateTime.Now);
        Message = erreur ?? $"Billet {v.Numero} annulé : rendre {Tarifs.Fcfa(rembourse)} au client.";
        Actualiser();
    }

    /// <summary>Après un report (fenêtre de report) : on affiche le résultat et on relit la liste.</summary>
    public void ApresReport(string message) { Message = message; Actualiser(); }

    /// <summary>Réimprime le billet (et ses étiquettes bagages) avec la mention DUPLICATA.</summary>
    private void Reimprimer(VenteItem v)
    {
        try
        {
            var lu = Session.Ventes.Billet(v.Vente.BilletId);
            var depart = Session.Departs.ParId(v.Vente.DepartId);
            if (lu == null || depart == null) { Message = "Billet introuvable."; return; }
            var (billet, bagages) = lu.Value;
            string fichier = BilletPdf.Generer(depart, new[] { billet }, bagages, v.Vente.Vendeur, v.Vente.Moyen, duplicata: true);
            Session.Audit.Ajouter(Session.Utilisateur!.Id, $"Duplicata {billet.Numero}", billet.NomPassager);
            BilletPdf.Ouvrir(fichier);
            Message = $"Duplicata de {billet.Numero} ouvert.";
        }
        catch (Exception ex)
        {
            Message = "Impossible de réimprimer : " + ex.Message;
        }
    }
}
