using System.Windows;
using TransGest.App.Views;
using TransGest.Data;

namespace TransGest.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // >>> FONCTIONNALITE : DÉMARRAGE (création de la base puis écran de connexion)
        Session.Initialiser(new BaseDeDonnees(BaseDeDonnees.CheminParDefaut()));
        new LoginWindow().Show();
    }
}
