using System.Windows;
using System.Windows.Controls;

namespace TransGest.App.Views;

/// <summary>EXEMPLE COMPLET d'écran CRUD, branché sur DepotAgences. À copier pour les autres écrans.</summary>
public partial class AgencesView : UserControl
{
    public AgencesView()
    {
        InitializeComponent();
        Recharger();
    }

    private Agence? Selection => Grille.SelectedItem as Agence;

    private void Recharger() => Grille.ItemsSource = Session.Agences.Lister();

    private void OnSelection(object sender, SelectionChangedEventArgs e)
    {
        if (Selection == null) return;
        TxtNom.Text = Selection.Nom;
        TxtVille.Text = Selection.Ville;
        TxtCode.Text = Selection.Code;
        TxtMessage.Text = "";
    }

    /// <summary>Construit une Agence à partir du formulaire. Les propriétés vérifient les valeurs (encapsulation).</summary>
    private Agence? LireFormulaire(int id)
    {
        try
        {
            return new Agence { Id = id, Nom = TxtNom.Text, Ville = TxtVille.Text, Code = TxtCode.Text };
        }
        catch (ArgumentException ex)
        {
            TxtMessage.Text = ex.Message;
            return null;
        }
    }

    // >>> FONCTIONNALITE : AJOUTER UNE AGENCE
    private void OnAjouter(object sender, RoutedEventArgs e)
    {
        var a = LireFormulaire(0);
        if (a != null) Afficher(Session.Agences.Ajouter(a));
    }

    // >>> FONCTIONNALITE : MODIFIER UNE AGENCE
    private void OnModifier(object sender, RoutedEventArgs e)
    {
        if (Selection == null) { TxtMessage.Text = "Choisissez une agence dans la liste."; return; }
        var a = LireFormulaire(Selection.Id);
        if (a != null) Afficher(Session.Agences.Modifier(a));
    }

    // >>> FONCTIONNALITE : SUPPRIMER UNE AGENCE
    private void OnSupprimer(object sender, RoutedEventArgs e)
    {
        if (Selection == null) { TxtMessage.Text = "Choisissez une agence dans la liste."; return; }
        if (MessageBox.Show($"Supprimer l'agence {Selection.Nom} ?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        Afficher(Session.Agences.Supprimer(Selection.Id));
    }

    private void OnVider(object sender, RoutedEventArgs e)
    {
        Grille.SelectedItem = null;
        TxtNom.Text = TxtVille.Text = TxtCode.Text = TxtMessage.Text = "";
    }

    /// <summary>null = succès : on recharge la liste. Sinon on affiche l'erreur.</summary>
    private void Afficher(string? erreur)
    {
        if (erreur != null) { TxtMessage.Text = erreur; return; }
        OnVider(this, new RoutedEventArgs());
        Recharger();
    }
}
