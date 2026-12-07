using System.Windows;
using TransGest.App.Views;

namespace TransGest.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // >>> FONCTIONNALITE : DÉMARRAGE
        // La connexion à la base MySQL se fait sur l'écran de connexion (on y choisit le serveur).
        new LoginWindow().Show();
    }
}
