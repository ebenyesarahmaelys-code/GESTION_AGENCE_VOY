namespace TransGest.App.Services;

/// <summary>
/// Lecture à voix haute avec la voix de Windows (SAPI), sans Internet et sans paquet à télécharger.
/// On prend une voix française si Windows en a une. Si la synthèse vocale n'est pas disponible, on ne plante pas.
/// </summary>
public static class Voix
{
    private static dynamic? _voix;

    public static bool Disponible => Obtenir() != null;

    private static dynamic? Obtenir()
    {
        if (_voix != null) return _voix;
        try
        {
            var type = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (type == null) return null;
            _voix = Activator.CreateInstance(type);
            dynamic voixFr = _voix!.GetVoices("Language=40C");   // 40C = français
            if (voixFr.Count > 0) _voix.Voice = voixFr.Item(0);
            return _voix;
        }
        catch { return null; }
    }

    /// <summary>Lit le texte sans bloquer l'écran (1 = asynchrone ; 2 = coupe la lecture en cours).</summary>
    public static void Lire(string texte)
    {
        try { Obtenir()?.Speak(texte, 1 | 2); } catch { }
    }

    public static void Arreter()
    {
        try { Obtenir()?.Speak("", 1 | 2); } catch { }
    }
}
