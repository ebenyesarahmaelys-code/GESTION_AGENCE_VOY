using System.Windows.Threading;
using TransGest.Data;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : MACHINES INTERCONNECTÉES
/// Toutes les machines (guichet, pilotage, embarquement, admin, client) partagent LA MÊME base MySQL sur le serveur WAMP.
/// À chaque écriture, la base augmente un numéro de version (table VersionDonnees, voir BaseDeDonnees.Executer).
/// Ce surveillant relit ce numéro chaque seconde : s'il a changé (vente sur un autre PC, voyage ajouté par le chef…),
/// il prévient tous les écrans abonnés, qui se rechargent. Une vente au guichet apparaît aussitôt chez l'admin.
/// </summary>
public sealed class Surveillance
{
    private readonly BaseDeDonnees _db;
    private readonly DispatcherTimer _minuterie = new() { Interval = TimeSpan.FromSeconds(1) };
    private long _version = -1;
    private bool _enCours;
    private bool _relancer;   // une 2e actualisation 1 s plus tard (le temps que la vente soit enregistrée)

    /// <summary>Déclenché (sur le fil de l'interface) quand les données ont changé.</summary>
    public event Action? DonneesModifiees;

    public Surveillance(BaseDeDonnees db)
    {
        _db = db;
        _minuterie.Tick += async (_, _) => await Verifier();
        _minuterie.Start();
    }

    private async Task Verifier()
    {
        if (_enCours) return;
        _enCours = true;
        try
        {
            // lecture en arrière-plan : l'écran ne fige pas si le réseau est lent
            long version = await Task.Run(() => _db.Version());
            if (_version != -1 && version != _version) { DonneesModifiees?.Invoke(); _relancer = true; }
            else if (_relancer) { DonneesModifiees?.Invoke(); _relancer = false; }
            _version = version;
        }
        catch
        {
            // serveur injoignable une seconde (Wi-Fi) : on réessaiera au prochain tour
        }
        finally { _enCours = false; }
    }
}
