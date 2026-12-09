using System.Globalization;
using System.Text;
using System.Windows;
using TransGest.Core.Models;

namespace TransGest.App.Services;

/// <summary>Où est un car à un instant donné (position SIMULÉE à partir de l'horaire : pas de vrai GPS).</summary>
public record PositionCar(Depart Depart, Point Position, string Etat, double Progression, DateTime Arrivee);

/// <summary>
/// La carte schématique du réseau : coordonnées des villes (latitude / longitude réelles), routes avec leurs villes
/// étapes, et calcul de la position de chaque car selon l'heure : à quai avant le départ, sur la route pendant le
/// trajet (proportionnel au temps écoulé), arrivé ensuite.
/// </summary>
public static class Carte
{
    public const double Largeur = 1000, Hauteur = 786;
    private const double LatMin = 3.12, LatMax = 5.95, LonMin = 8.7, LonMax = 12.3;   // cadré sur le réseau (≈ 278 px par degré)

    /// <summary>Villes connues (lat, lon). Une agence d'une autre ville est placée à l'est, sans planter.</summary>
    private static readonly Dictionary<string, (double Lat, double Lon)> Villes = new()
    {
        ["yaounde"] = (3.848, 11.502), ["douala"] = (4.051, 9.768), ["bafoussam"] = (5.478, 10.418),
        ["kribi"] = (2.940, 9.910), ["edea"] = (3.800, 10.130), ["nkongsamba"] = (4.954, 9.940), ["bafia"] = (4.750, 11.230),
        ["dschang"] = (5.444, 10.053), ["bamenda"] = (5.960, 10.146), ["buea"] = (4.155, 9.241), ["limbe"] = (4.022, 9.206),
        ["ebolowa"] = (2.900, 11.150), ["bertoua"] = (4.578, 13.684), ["mbalmayo"] = (3.515, 11.501), ["obala"] = (4.170, 11.533),
        ["foumban"] = (5.727, 10.900), ["bangangte"] = (5.141, 10.524), ["loum"] = (4.718, 9.736)
    };

    /// <summary>Les villes étapes affichées sur les routes principales (comme sur une vraie carte routière).</summary>
    private static readonly Dictionary<string, string[]> Etapes = new()
    {
        ["douala|yaounde"] = new[] { "edea" },
        ["bafoussam|douala"] = new[] { "nkongsamba", "loum" },
        ["bafoussam|yaounde"] = new[] { "bafia", "obala" },
        ["douala|kribi"] = new[] { "edea" },
    };

    public static IEnumerable<string> VillesEtapes => Etapes.Values.SelectMany(v => v).Distinct();

    public static string Cle(string ville)
    {
        var sb = new StringBuilder();
        foreach (char ch in ville.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(ch));
        return sb.ToString().Trim();
    }

    public static Point Projeter(double lat, double lon) =>
        new((lon - LonMin) / (LonMax - LonMin) * Largeur, (LatMax - lat) / (LatMax - LatMin) * Hauteur);

    public static Point PointVille(string ville)
    {
        if (Villes.TryGetValue(Cle(ville), out var c)) return Projeter(c.Lat, c.Lon);
        int h = Math.Abs(Cle(ville).GetHashCode());
        return Projeter(3.4 + h % 22 / 10.0, 11.9 + h / 22 % 4 / 10.0);   // ville inconnue : quelque part à l'est
    }

    public static Point PointEtape(string ville) => PointVille(ville);

    /// <summary>Le tracé d'une route : départ → étapes → arrivée.</summary>
    public static List<Point> Trace(string origine, string destination)
    {
        string a = Cle(origine), b = Cle(destination);
        string cle = string.CompareOrdinal(a, b) < 0 ? $"{a}|{b}" : $"{b}|{a}";
        var etapes = Etapes.TryGetValue(cle, out var e) ? e.ToList() : new List<string>();
        // Les étapes sont rangées dans le sens « ordre alphabétique » : on les retourne si on roule dans l'autre sens
        if (string.CompareOrdinal(a, b) > 0) etapes.Reverse();
        var points = new List<Point> { PointVille(origine) };
        points.AddRange(etapes.Select(PointVille));
        points.Add(PointVille(destination));
        return points;
    }

    /// <summary>Les noms des villes du trajet, dans l'ordre (départ, étapes, arrivée).</summary>
    public static List<string> NomsDuTrace(string origine, string destination)
    {
        string a = Cle(origine), b = Cle(destination);
        string cle = string.CompareOrdinal(a, b) < 0 ? $"{a}|{b}" : $"{b}|{a}";
        var etapes = Etapes.TryGetValue(cle, out var e) ? e.ToList() : new List<string>();
        if (string.CompareOrdinal(a, b) > 0) etapes.Reverse();
        var noms = new List<string> { origine };
        noms.AddRange(etapes.Select(Joli));
        noms.Add(destination);
        return noms;
    }

    /// <summary>La prochaine ville du trajet pour un car qui en est à « progression » (0 à 1).</summary>
    public static string ProchaineEtape(string origine, string destination, double progression)
    {
        var trace = Trace(origine, destination);
        var noms = NomsDuTrace(origine, destination);
        double total = 0;
        var cumul = new List<double> { 0 };
        for (int i = 1; i < trace.Count; i++) { total += (trace[i] - trace[i - 1]).Length; cumul.Add(total); }
        for (int i = 1; i < trace.Count; i++)
            if (total > 0 && cumul[i] / total > progression) return noms[i];
        return destination;
    }

    public static string Joli(string cle) => cle switch
    {
        "edea" => "Édéa", "buea" => "Buéa", "limbe" => "Limbé", "bangangte" => "Bangangté", "yaounde" => "Yaoundé",
        _ => char.ToUpper(cle[0]) + cle[1..]
    };

    /// <summary>Les autres villes (sans agence) affichées pour situer la carte.</summary>
    public static IEnumerable<(string Nom, Point Point)> AutresVilles() =>
        new[] { "mbalmayo", "limbe", "buea", "dschang", "foumban", "bangangte" }.Select(v => (Joli(v), PointVille(v)));

    /// <summary>Le fleuve Sanaga (tracé simplifié).</summary>
    public static IEnumerable<Point> Sanaga()
    {
        (double, double)[] p = { (4.55, 12.35), (4.40, 11.95), (4.33, 11.62), (4.20, 11.30), (4.05, 10.95), (3.92, 10.55), (3.80, 10.13), (3.68, 9.90), (3.55, 9.70) };
        return p.Select(x => Projeter(x.Item1, x.Item2));
    }

    public static Point MontCameroun => Projeter(4.20, 9.17);

    /// <summary>Les régions (étiquettes discrètes).</summary>
    public static IEnumerable<(string Nom, Point Point)> Regions() => new[]
    {
        ("CENTRE", Projeter(4.55, 11.85)), ("LITTORAL", Projeter(3.55, 10.35)), ("OUEST", Projeter(5.62, 10.95)),
        ("SUD-OUEST", Projeter(5.0, 9.05)), ("NORD-OUEST", Projeter(5.88, 9.75)), ("SUD", Projeter(3.25, 11.75))
    };

    /// <summary>Le point situé à « progression » (0 à 1) du chemin, en suivant les segments.</summary>
    public static Point SurLeTrace(List<Point> trace, double progression)
    {
        double total = 0;
        for (int i = 1; i < trace.Count; i++) total += (trace[i] - trace[i - 1]).Length;
        double cible = Math.Clamp(progression, 0, 1) * total;
        for (int i = 1; i < trace.Count; i++)
        {
            double segment = (trace[i] - trace[i - 1]).Length;
            if (cible <= segment) return trace[i - 1] + (trace[i] - trace[i - 1]) * (segment == 0 ? 0 : cible / segment);
            cible -= segment;
        }
        return trace[^1];
    }

    /// <summary>
    /// La position d'un car. En mode « démonstration », les voyages du jour roulent en boucle (90 s par trajet)
    /// pour voir les cars bouger pendant une présentation.
    /// </summary>
    public static PositionCar? Positionner(Depart d, DateTime maintenant, bool demonstration)
    {
        var ligne = d.Ligne!;
        var trace = Trace(ligne.Origine, ligne.Destination);
        var arrivee = d.DateHeure.AddMinutes(ligne.DureeMinutes);

        if (demonstration)
        {
            double p = (maintenant.TimeOfDay.TotalSeconds + d.Id * 37) % 90 / 90;
            return new PositionCar(d, SurLeTrace(trace, p), "En route (démo)", p, arrivee);
        }
        if (maintenant < d.DateHeure)
            return d.DateHeure - maintenant <= TimeSpan.FromHours(3) ? new PositionCar(d, trace[0], "À quai", 0, arrivee) : null;
        if (maintenant < arrivee)
        {
            double p = (maintenant - d.DateHeure).TotalMinutes / ligne.DureeMinutes;
            return new PositionCar(d, SurLeTrace(trace, p), "En route", p, arrivee);
        }
        return maintenant - arrivee <= TimeSpan.FromHours(1) ? new PositionCar(d, trace[^1], "Arrivé", 1, arrivee) : null;
    }

    /// <summary>La côte atlantique (approximative) : de quoi reconnaître le Littoral.</summary>
    public static IEnumerable<Point> Ocean()
    {
        (double, double)[] cote =
        {
            (6.6, 8.6), (4.65, 8.6), (4.65, 8.85), (4.25, 9.0), (4.0, 9.2), (3.95, 9.45), (3.75, 9.68),
            (3.35, 9.78), (2.95, 9.88), (2.4, 9.82), (2.2, 9.8), (2.2, 8.6)
        };
        return cote.Select(c => Projeter(c.Item1, c.Item2));
    }
}
