using System.Windows.Threading;

namespace TransGest.App.Services;

/// <summary>
/// Le travail de fond de l'application, toutes les 30 secondes : la liste d'attente (places libérées, cars ajoutés,
/// fermeture 2 h avant le départ). Les messages sont mis dans l'espace des voyageurs et envoyés par e-mail (Gmail).
/// Plusieurs PC peuvent le faire en même temps sans risque : la base n'accepte chaque changement qu'une fois.
/// </summary>
public static class Taches
{
    private static readonly DispatcherTimer Minuterie = new() { Interval = TimeSpan.FromSeconds(30) };
    private static bool _enCours;

    public static void Demarrer()
    {
        Minuterie.Tick += async (_, _) => await Tourner();
        Minuterie.Start();
    }

    private static async Task Tourner()
    {
        if (_enCours) return;
        _enCours = true;
        try
        {
            var emails = await Task.Run(() =>
            {
                Session.Vente.LibererExpirees(DateTime.Now);   // les places gardées 15 min et pas payées redeviennent libres
                return Session.Attente.Traiter(DateTime.Now);
            });
            foreach (var m in emails) await Courriel.EnvoyerAsync(m.Email, m.Sujet, m.Texte);
        }
        catch
        {
            // serveur injoignable un instant : on réessaiera au prochain tour
        }
        finally { _enCours = false; }
    }
}
