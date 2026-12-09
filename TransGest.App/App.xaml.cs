using System.Windows;
using TransGest.App.Services;
using TransGest.App.Views;
using TransGest.Data;

namespace TransGest.App;

/// <summary>
/// Démarrage : 1) se connecter à la base MySQL du serveur WAMP (cette machine ou une autre du réseau),
/// 2) mettre les données de départ,
/// 3) afficher la fenêtre de connexion (ou directement un espace, en mode présentation).
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community; // licence gratuite (projet étudiant)

        DispatcherUnhandledException += (_, ex) =>
        {
            MessageBox.Show("Erreur inattendue : " + ex.Exception.Message, "TransGest", MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };

        // >>> FONCTIONNALITE : CHOIX DU SERVEUR
        // On essaie le dernier serveur utilisé (ou « TransGest.exe --serveur 192.168.1.20 »).
        // S'il ne répond pas, une petite fenêtre demande l'adresse IP de la machine qui a WAMP.
        string serveur = Configuration.ServeurDemande(e.Args) ?? Configuration.DernierServeur();
        BaseDeDonnees? db = null;
        while (db == null)
        {
            try
            {
                db = new BaseDeDonnees(serveur);
                DonneesDeDepart.Preparer(db, DateTime.Now);
                Session.Initialiser(db);
                Configuration.RetenirServeur(serveur);
            }
            catch (Exception ex)
            {
                db = null;
                var choix = new ServeurWindow(serveur, ex.Message);
                if (choix.ShowDialog() != true) { Shutdown(); return; }
                serveur = choix.Serveur;
            }
        }

        // TransGest.exe --voyageur → ouvre directement l'espace voyageur (avec sa propre connexion)
        if (e.Args.Contains("--voyageur"))
        {
            var espace = new ClientWindow();
            espace.Closed += (_, _) => Shutdown();
            espace.Show();
            return;
        }

        new LoginWindow().Show();
    }
}
