using System.IO;
using System.Windows;

namespace TransGest.App;

/// <summary>
/// Bascule entre le thème clair (Theme.xaml) et le thème sombre (ThemeSombre.xaml).
/// Le dictionnaire sombre est ajouté après le clair : ses pinceaux de même nom le remplacent.
/// Le choix est mémorisé dans %AppData%\TransGest\theme.txt.
/// </summary>
public static class GestionTheme
{
    private static readonly Uri AdresseSombre = new("pack://application:,,,/Styles/ThemeSombre.xaml", UriKind.Absolute);
    private static readonly string FichierChoix = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "theme.txt");
    private static ResourceDictionary? _sombre;

    /// <summary>Vrai si le thème sombre est actif.</summary>
    public static bool EstSombre => _sombre != null;

    /// <summary>Active le thème sombre (true) ou le thème clair (false), et mémorise le choix.</summary>
    public static void Appliquer(bool sombre, bool memoriser = true)
    {
        var dictionnaires = Application.Current.Resources.MergedDictionaries;
        if (sombre && _sombre == null)
        {
            _sombre = new ResourceDictionary { Source = AdresseSombre };
            dictionnaires.Add(_sombre);
        }
        else if (!sombre && _sombre != null)
        {
            dictionnaires.Remove(_sombre);
            _sombre = null;
        }
        if (memoriser) Memoriser(sombre);
    }

    /// <summary>Passe d'un thème à l'autre.</summary>
    public static void Basculer() => Appliquer(!EstSombre);

    /// <summary>Relit le choix mémorisé et l'applique (à appeler une fois au démarrage).</summary>
    public static void ChargerChoix()
    {
        try
        {
            if (File.Exists(FichierChoix) && File.ReadAllText(FichierChoix).Trim() == "sombre")
                Appliquer(true, memoriser: false);
        }
        catch
        {
            // Fichier illisible : on garde le thème clair.
        }
    }

    // Écrit le choix dans le fichier ; une erreur d'écriture ne doit jamais faire planter l'application.
    private static void Memoriser(bool sombre)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FichierChoix)!);
            File.WriteAllText(FichierChoix, sombre ? "sombre" : "clair");
        }
        catch
        {
            // Dossier inaccessible : le choix ne sera pas mémorisé, sans autre conséquence.
        }
    }
}