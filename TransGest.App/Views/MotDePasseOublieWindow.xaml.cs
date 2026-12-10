using System.Windows;
using System.Windows.Input;
using TransGest.App.Services;

namespace TransGest.App.Views;

/// <summary>
/// Mot de passe oublié du voyageur :
/// 1. il tape son téléphone → on retrouve son compte et on envoie un code à 6 chiffres à son e-mail (Gmail de l'agence) ;
/// 2. il tape le code (valable 15 minutes, 5 essais) et son nouveau mot de passe.
/// Sans e-mail ou sans internet : solution de secours au guichet (l'agent vérifie la CNI et donne un nouveau mot de passe).
/// </summary>
public partial class MotDePasseOublieWindow : Window
{
    /// <summary>Le téléphone qui a reçu le code : on peut le reprendre dans l'écran de connexion.</summary>
    public string TelephoneChange { get; private set; } = "";

    public MotDePasseOublieWindow(string telephone)
    {
        InitializeComponent();
        Telephone.Text = telephone;
        Loaded += (_, _) => Telephone.Focus();
    }

    private void Afficher(string texte, bool ok)
    {
        TxtMessage.Text = texte;
        TxtMessage.Foreground = (System.Windows.Media.Brush)FindResource(ok ? "Vert" : "Rouge");
        TxtMessage.Visibility = Visibility.Visible;
    }

    private void OnTelephoneKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OnEnvoyer(sender, e);
    }

    private async void OnEnvoyer(object sender, RoutedEventArgs e)
    {
        var compte = Session.Clients.CompteParTelephone(Telephone.Text);
        if (compte == null) { Afficher("Aucun compte voyageur avec ce numéro. Vérifiez le numéro ou créez un compte.", false); return; }
        if (compte.Value.Email == "") { Afficher("Aucune adresse e-mail n'est enregistrée pour ce compte : présentez-vous au guichet avec votre CNI.", false); return; }
        if (!Courriel.EstConfigure) { Afficher("L'envoi d'e-mails n'est pas réglé sur ce poste : présentez-vous au guichet avec votre CNI.", false); return; }

        BoutonEnvoyer.IsEnabled = false;
        Afficher("Envoi du code…", true);
        string code = Session.Clients.CreerCode(compte.Value.Id, DateTime.Now);
        string? erreur = await Courriel.EnvoyerAsync(compte.Value.Email, "TransGest : votre code de réinitialisation",
            $"Bonjour {compte.Value.Nom},\n\n" +
            $"Votre code pour changer le mot de passe de votre compte TransGest est : {code}\n\n" +
            $"Il est valable {TransGest.Data.DepotClients.MinutesCode} minutes. Si vous n'avez rien demandé, ignorez ce message : votre mot de passe ne change pas.\n\n" +
            "TransGest", signaler: false);
        BoutonEnvoyer.IsEnabled = true;
        if (erreur != null) { Afficher(erreur + " Vous pouvez aussi vous présenter au guichet avec votre CNI.", false); return; }

        TxtEnvoye.Text = $"Code envoyé à {Courriel.Masquer(compte.Value.Email)}. Regardez aussi dans les courriers indésirables (spam).";
        Etape1.Visibility = Visibility.Collapsed;
        Etape2.Visibility = Visibility.Visible;
        TxtMessage.Visibility = Visibility.Collapsed;
        Code.Focus();
    }

    /// <summary>Le code n'accepte que des chiffres.</summary>
    private void OnChiffre(object sender, TextCompositionEventArgs e) => e.Handled = !e.Text.All(char.IsDigit);

    private void OnChanger(object sender, RoutedEventArgs e)
    {
        if (Nouveau.Password != Confirmation.Password) { Afficher("Les deux mots de passe ne sont pas identiques.", false); return; }
        string? erreur = Session.Clients.ChangerAvecCode(Telephone.Text, Code.Text, Nouveau.Password, DateTime.Now);
        if (erreur != null) { Afficher(erreur, false); return; }
        TelephoneChange = Telephone.Text.Trim();
        MessageBox.Show(this, "Votre mot de passe a été changé. Vous pouvez vous connecter.", "Mot de passe changé",
            MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
    }

    private void OnFermer(object sender, RoutedEventArgs e) => DialogResult = false;
}
