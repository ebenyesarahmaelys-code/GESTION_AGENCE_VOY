using System.Windows;

namespace TransGest.App;

/// <summary>
/// Bascule entre le thème clair (Theme.xaml) et le thème sombre (ThemeSombre.xaml).
/// Le dictionnaire sombre est ajouté après le clair : ses pinceaux de même nom le remplacent.
/// </summary>
public static class GestionTheme
{
    private static readonly Uri AdresseSombre = new("Styles/ThemeSombre.xaml", UriKind.Relative);
    private static ResourceDictionary? _sombre;

    /// <summary>Vrai si le thème sombre est actif.</summary>
    public static bool EstSombre => _sombre != null;

    /// <summary>Active le thème sombre (true) ou le thème clair (false).</summary>
    public static void Appliquer(bool sombre)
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
    }

    /// <summary>Passe d'un thème à l'autre.</summary>
    public static void Basculer() => Appliquer(!EstSombre);
}