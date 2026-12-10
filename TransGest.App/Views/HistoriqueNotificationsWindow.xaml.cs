using System.Windows;
using System.Windows.Controls;
using TransGest.Data;

namespace TransGest.App.Views;

/// <summary>Une ligne de l'historique.</summary>
public record LigneHistorique(string Quand, string Titre, string Message, string Type);

/// <summary>
/// >>> FONCTIONNALITE : HISTORIQUE DES NOTIFICATIONS
/// Toutes les notifications reçues par l'employé ou le voyageur (pas seulement les 50 dernières de la cloche),
/// de la plus récente à la plus ancienne, avec une recherche et un filtre par type.
/// </summary>
public partial class HistoriqueNotificationsWindow : Window
{
    private readonly List<Notification> _toutes;
    private string? _type;

    public HistoriqueNotificationsWindow(List<Notification> toutes)
    {
        InitializeComponent();
        _toutes = toutes;
        Resume.Text = $"{toutes.Count} notification(s) · {toutes.Count(n => !n.Lue)} non lue(s)";
        // un bouton par type présent (Tout, promo, voyage, colis, attente, rapport…)
        foreach (var type in new string?[] { null }.Concat(toutes.Select(n => n.Type).Distinct().OrderBy(t => t).Cast<string?>()))
        {
            var bouton = new RadioButton { Content = type == null ? "Tout" : Libelle(type), GroupName = "TypeNotif", IsChecked = type == null, Tag = type,
                                           Style = (Style)FindResource("Pastille") };
            bouton.Checked += (_, _) => { _type = bouton.Tag as string; Filtrer(); };
            Types.Children.Add(bouton);
        }
        Filtrer();
    }

    private static string Libelle(string type) => type switch
    {
        "promo" => "Promotions", "voyage" => "Voyages", "attente" => "Liste d'attente", "rapport" => "Rapports", "colis" => "Colis", "e-mail" => "E-mails non envoyés",
        _ => char.ToUpper(type[0]) + type[1..]
    };

    private void OnFiltre(object sender, TextChangedEventArgs e) => Filtrer();

    private void Filtrer()
    {
        if (Liste == null) return;
        string r = Recherche?.Text.Trim() ?? "";
        Liste.ItemsSource = _toutes
            .Where(n => _type == null || n.Type == _type)
            .Where(n => r == "" || (n.Titre + " " + n.Message).Contains(r, StringComparison.OrdinalIgnoreCase))
            .Select(n => new LigneHistorique(n.Date.ToString("dd/MM/yyyy HH:mm"), n.Titre, n.Message, Libelle(n.Type)))
            .ToList();
    }
}
