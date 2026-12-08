using System.Windows;
using System.Windows.Controls;
using TransGest.Core.Modeles.Personnes;

namespace TransGest.App.Views;

/// <summary>
/// L'écran d'accueil après la connexion. POLYMORPHISME : on demande à l'employé ce qu'il PEUT FAIRE
/// (Employe.PeutFaire est redéfini par Caissier, ChefAgence, Controleur, Administrateur).
/// </summary>
public partial class AccueilView : UserControl
{
    public AccueilView(Employe e)
    {
        InitializeComponent();
        int heure = DateTime.Now.Hour;
        TxtBonjour.Text = $"{(heure < 18 ? "Bonjour" : "Bonsoir")} {e.Nom}";
        TxtSousTitre.Text = $"Vous êtes connecté(e) en tant que {e.Role}. Votre espace : {e.EcranAccueil}.";

        Carte("Votre rôle", e.Role.ToString(), "Défini par l'administrateur.");
        if (e.PeutFaire("vendre")) Carte("Guichet", "Vendre un billet", "Choisir un départ, cliquer un siège, encaisser.");
        if (e.PeutFaire("planifier")) Carte("Départs", "Programmer", "Ligne, date, car et chauffeur.");
        if (e.PeutFaire("embarquer")) Carte("Embarquement", "Contrôler", "Vérifier les billets des passagers.");
        if (e.PeutFaire("administrer")) Carte("Administration", "Gérer", "Agences, lignes, cars, chauffeurs, comptes.");
        Carte("Réseau", Session.Db.Serveur, "Toutes les machines partagent cette base.");
    }

    private void Carte(string etiquette, string valeur, string detail)
    {
        var bloc = new StackPanel();
        bloc.Children.Add(new TextBlock { Text = etiquette.ToUpperInvariant(), Style = (Style)FindResource("Etiquette") });
        bloc.Children.Add(new TextBlock { Text = valeur, FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = (System.Windows.Media.Brush)FindResource("Texte") });
        bloc.Children.Add(new TextBlock { Text = detail, TextWrapping = TextWrapping.Wrap, Foreground = (System.Windows.Media.Brush)FindResource("Discret"), Margin = new Thickness(0, 6, 0, 0) });
        Cartes.Children.Add(new Border { Style = (Style)FindResource("Carte"), Margin = new Thickness(0, 0, 16, 16), Child = bloc, MinHeight = 130 });
    }
}
