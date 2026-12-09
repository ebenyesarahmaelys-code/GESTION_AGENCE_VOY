using System.Windows;
using System.Windows.Controls;
using TransGest.App.Services;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.Views;

/// <summary>
/// Fenêtre de report d'un billet : choisir un autre voyage de la même ligne et de la même classe, puis un siège libre.
/// La pénalité (10 % par défaut, réglée par l'admin) est encaissée et le nouveau billet est imprimé.
/// </summary>
public partial class ReportWindow : Window
{
    private readonly LigneVente _vente;
    private readonly List<Depart> _voyages;

    /// <summary>Le message à afficher dans l'historique après un report réussi.</summary>
    public string Resultat { get; private set; } = "";

    /// <summary>Un voyage proposé (affiché dans les puces).</summary>
    private record Choix(Depart Depart)
    {
        public override string ToString() =>
            $"{Depart.DateHeure:ddd dd/MM · HH:mm} · {Depart.Capacite - Depart.PlacesOccupees} places";
    }

    public ReportWindow(LigneVente vente)
    {
        InitializeComponent();
        _vente = vente;
        Titre.Text = $"{vente.Numero} · {vente.Passager}";
        SousTitre.Text = $"{vente.Trajet} · {vente.DateDepart:dd/MM HH:mm} · siège {vente.Siege:00} · {(vente.Classe == Classe.Vip ? "VIP" : "Standard")}";
        var regles = Session.Parametres.Lire();
        Penalite.Text = $"Pénalité de report : {Tarifs.Fcfa(Tarifs.PenaliteReport(vente.Prix, regles))} ({regles.PenaliteReportPourcent} % du prix du billet)";

        _voyages = Session.Reservations.VoyagesPourReport(vente.BilletId, DateTime.Now);
        Voyages.ItemsSource = _voyages.Select(d => new Choix(d)).ToList();
        AucunVoyage.Visibility = _voyages.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnVoyageChoisi(object sender, SelectionChangedEventArgs e)
    {
        if (Voyages.SelectedItem is not Choix c) return;
        Sieges.ItemsSource = Session.Departs.Places(c.Depart.Id).Where(p => p.Statut == StatutPlace.Libre).Select(p => p.Numero).ToList();
        Sieges.SelectedIndex = 0;
    }

    private void OnReporter(object sender, RoutedEventArgs e)
    {
        if (Voyages.SelectedItem is not Choix c) { Erreur.Text = "Choisissez le nouveau voyage."; return; }
        if (Sieges.SelectedItem is not int siege) { Erreur.Text = "Choisissez un siège libre."; return; }
        var moyen = OrangeMoney.IsChecked == true ? MoyenPaiement.OrangeMoney : MtnMomo.IsChecked == true ? MoyenPaiement.MtnMomo : MoyenPaiement.Especes;
        var u = Session.Utilisateur!;

        var (erreur, nouveau, bagages, penalite) = Session.Reservations.Reporter(_vente.BilletId, c.Depart.Id, siege, u.Id, moyen, DateTime.Now);
        if (erreur != null) { Erreur.Text = erreur; OnVoyageChoisi(this, null!); return; }

        try { BilletPdf.Ouvrir(BilletPdf.Generer(Session.Departs.ParId(c.Depart.Id)!, new[] { nouveau! }, bagages, u.Nom, moyen)); }
        catch (Exception ex) { MessageBox.Show("Report enregistré, mais le PDF n'a pas pu être créé : " + ex.Message); }

        Resultat = $"Billet reporté : nouveau billet {nouveau!.Numero}, {c.Depart.DateHeure:dd/MM HH:mm}, siège {siege:00}. Pénalité encaissée : {Tarifs.Fcfa(penalite)}.";
        DialogResult = true;
    }

    private void OnFermer(object sender, RoutedEventArgs e) => DialogResult = false;
}
