using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using TransGest.Core.Models;
using TransGest.Core.Services;

namespace TransGest.App.Views;

/// <summary>
/// Paiement Orange Money / MTN MoMo SIMULÉ (pas de vraie banque dans le projet) :
/// comme sur le téléphone, le client confirme le montant avec son code secret.
/// Orange Money : 4 chiffres. MTN MoMo : 5 chiffres. Trois essais au maximum.
/// Le code n'est jamais affiché ni enregistré dans la base.
/// </summary>
public partial class CodeSecretWindow : Window
{
    private readonly int _longueur;
    private int _essais;

    private CodeSecretWindow(MoyenPaiement moyen, int montant, string numero)
    {
        InitializeComponent();
        bool orange = moyen == MoyenPaiement.OrangeMoney;
        _longueur = orange ? 4 : 5;
        TxtOperateur.Text = orange ? "Orange Money" : "MTN Mobile Money";
        Bandeau.Background = new SolidColorBrush(orange ? Color.FromRgb(0xFF, 0x79, 0x00) : Color.FromRgb(0xFF, 0xCB, 0x05));
        TxtOperateur.Foreground = orange ? Brushes.White : Brushes.Black;
        TxtDemande.Text = $"Paiement de {Tarifs.Fcfa(montant)} à TransGest.";
        TxtNumero.Text = string.IsNullOrWhiteSpace(numero) ? "" : $"Compte : {numero}";
        TxtConsigne.Text = $"ENTREZ VOTRE CODE SECRET ({_longueur} CHIFFRES)";
        Code.MaxLength = _longueur;
        Loaded += (_, _) => Code.Focus();
    }

    /// <summary>
    /// Demande le code secret. Renvoie true si le client l'a confirmé, false s'il annule.
    /// Pour un paiement en espèces, ne demande rien et renvoie true.
    /// </summary>
    public static bool Confirmer(MoyenPaiement moyen, int montant, string numero = "")
    {
        if (moyen == MoyenPaiement.Especes) return true;
        var fenetre = new CodeSecretWindow(moyen, montant, numero);
        var proprietaire = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current.MainWindow;
        if (proprietaire != null && proprietaire != fenetre) fenetre.Owner = proprietaire;
        else fenetre.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        return fenetre.ShowDialog() == true;
    }

    /// <summary>On n'accepte que des chiffres.</summary>
    private void OnChiffre(object sender, TextCompositionEventArgs e) => e.Handled = !e.Text.All(char.IsDigit);

    private void OnTouche(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OnValider(sender, e);
    }

    private void OnValider(object sender, RoutedEventArgs e)
    {
        string code = Code.Password;
        if (code.Length != _longueur || !code.All(char.IsDigit))
        {
            _essais++;
            Code.Clear();
            if (_essais >= 3)
            {
                MessageBox.Show(this, "Trop d'essais : le paiement est annulé.", "Paiement refusé", MessageBoxButton.OK, MessageBoxImage.Warning);
                DialogResult = false;
                return;
            }
            TxtErreur.Text = $"Code incorrect : il faut {_longueur} chiffres. Il reste {3 - _essais} essai(s).";
            TxtErreur.Visibility = Visibility.Visible;
            Code.Focus();
            return;
        }
        DialogResult = true;
    }

    private void OnAnnuler(object sender, RoutedEventArgs e) => DialogResult = false;
}
