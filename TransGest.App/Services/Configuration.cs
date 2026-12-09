using System.IO;

namespace TransGest.App.Services;

/// <summary>Retient l'adresse du serveur MySQL (WAMP) choisie sur cette machine.</summary>
public static class Configuration
{
    private static readonly string Fichier =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "serveur.txt");

    /// <summary>Le serveur demandé en ligne de commande : TransGest.exe --serveur 192.168.1.20</summary>
    public static string? ServeurDemande(string[] args)
    {
        int i = Array.IndexOf(args, "--serveur");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    public static string DernierServeur()
    {
        try { return File.Exists(Fichier) ? File.ReadAllText(Fichier).Trim() : "localhost"; }
        catch { return "localhost"; }
    }

    public static void RetenirServeur(string serveur)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);
            File.WriteAllText(Fichier, serveur.Trim());
        }
        catch { /* pas grave : on redemandera */ }
    }
}
