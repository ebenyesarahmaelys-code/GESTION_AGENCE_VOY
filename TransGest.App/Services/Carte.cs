using System.Globalization;
using System.Text;
using System.Windows;
using TransGest.Core.Models;

namespace TransGest.App.Services;

/// <summary>Où est un car à un instant donné (position SIMULÉE à partir de l'horaire : pas de vrai GPS).</summary>
public record PositionCar(Depart Depart, Point Position, string Etat, double Progression, DateTime Arrivee);

/// <summary>
/// La carte du CAMEROUN : frontières, 10 régions, villes, routes nationales, fleuves, lacs, parcs, relief
/// (coordonnées réelles : latitude / longitude), et la position de chaque car parti.
/// Il n'y a pas de GPS dans les cars : la position est ESTIMÉE à partir de l'heure du GO (départ réel)
/// et de la durée du trajet. Le car reste sur la carte jusqu'à ce que le chef d'agence confirme son arrivée.
/// </summary>
public static class Carte
{
    public const double Largeur = 700, Hauteur = 1004;
    private const double LatMin = 1.2, LatMax = 13.25, LonMin = 8.2, LonMax = 16.6;   // tout le pays (≈ 83 px par degré)

    /// <summary>Villes connues (lat, lon). Une agence d'une autre ville est placée à l'est, sans planter.</summary>
    private static readonly Dictionary<string, (double Lat, double Lon)> Villes = new()
    {
        ["yaounde"] = (3.848, 11.502), ["douala"] = (4.051, 9.768), ["bafoussam"] = (5.478, 10.418),
        ["kribi"] = (2.940, 9.910), ["edea"] = (3.800, 10.130), ["nkongsamba"] = (4.954, 9.940), ["bafia"] = (4.750, 11.230),
        ["dschang"] = (5.444, 10.053), ["bamenda"] = (5.960, 10.146), ["buea"] = (4.155, 9.241), ["limbe"] = (4.022, 9.206),
        ["ebolowa"] = (2.900, 11.150), ["bertoua"] = (4.578, 13.684), ["mbalmayo"] = (3.515, 11.501), ["obala"] = (4.170, 11.533),
        ["foumban"] = (5.727, 10.900), ["bangangte"] = (5.141, 10.524), ["loum"] = (4.718, 9.736),
        ["boumnyebel"] = (3.880, 10.850), ["bafang"] = (5.160, 10.180), ["kumba"] = (4.640, 9.450), ["mamfe"] = (5.760, 9.310),
        ["sangmelima"] = (2.930, 11.980), ["ambam"] = (2.380, 11.280), ["batouri"] = (4.430, 14.360), ["yokadouma"] = (3.520, 15.050),
        ["abong-mbang"] = (3.980, 13.180), ["garoua-boulai"] = (5.890, 14.550), ["meiganga"] = (6.520, 14.300), ["ngaoundere"] = (7.320, 13.580),
        ["tibati"] = (6.470, 12.630), ["banyo"] = (6.750, 11.820), ["garoua"] = (9.300, 13.400), ["guider"] = (9.930, 13.950),
        ["maroua"] = (10.590, 14.320), ["mokolo"] = (10.740, 13.800), ["mora"] = (11.050, 14.140), ["kousseri"] = (12.080, 15.030),
        ["yagoua"] = (10.340, 15.240), ["kaele"] = (10.100, 14.450), ["poli"] = (8.480, 13.250), ["touboro"] = (7.770, 15.360),
        ["kumbo"] = (6.200, 10.680), ["wum"] = (6.380, 10.070), ["mbouda"] = (5.630, 10.250), ["yabassi"] = (4.460, 9.970),
        ["eseka"] = (3.650, 10.770), ["lolodorf"] = (3.230, 10.730), ["nanga-eboko"] = (4.680, 12.370), ["mbandjock"] = (4.450, 11.900)
    };

    /// <summary>Les grandes villes (en gras sur la carte) ; les autres n'apparaissent que quand on zoome.</summary>
    public static readonly HashSet<string> GrandesVilles = new() { "yaounde", "douala", "bafoussam", "garoua", "maroua", "ngaoundere", "bamenda", "bertoua", "ebolowa", "kribi", "edea", "kumba", "buea", "limbe" };

    /// <summary>Toutes les villes connues (clé, point) : pour les dessiner.</summary>
    public static IEnumerable<(string Cle, Point Point)> ToutesLesVilles() => Villes.Select(v => (v.Key, Projeter(v.Value.Lat, v.Value.Lon)));

    private static Point[] Points(params (double Lon, double Lat)[] p) => p.Select(x => Projeter(x.Lat, x.Lon)).ToArray();

    /// <summary>La frontière du Cameroun (simplifiée, longitude / latitude).</summary>
    public static Point[] Frontiere() => Points(
        (14.50, 12.86), (14.89, 12.22), (14.96, 11.56), (14.92, 10.89), (15.47, 9.98), (14.91, 9.99), (14.63, 9.92), (14.17, 10.02), (13.95, 9.55),
        (14.54, 8.97), (14.98, 8.80), (15.12, 8.38), (15.44, 7.69), (15.28, 7.42), (14.78, 6.41), (14.54, 6.23), (14.46, 5.45), (14.56, 5.03),
        (14.48, 4.73), (14.95, 4.21), (15.04, 3.85), (15.41, 3.34), (15.86, 3.01), (15.91, 2.56), (16.01, 2.27), (15.94, 1.73), (15.15, 1.96),
        (14.34, 2.23), (13.08, 2.27), (12.95, 2.32), (12.36, 2.19), (11.75, 2.33), (11.28, 2.26), (9.65, 2.28), (9.80, 3.07), (9.40, 3.73),
        (8.95, 3.90), (8.74, 4.35), (8.49, 4.50), (8.50, 4.77), (8.76, 5.48), (9.23, 6.44), (9.52, 6.45), (10.12, 7.04), (10.50, 7.06),
        (11.06, 6.64), (11.75, 6.98), (11.84, 7.40), (12.06, 7.80), (12.22, 8.31), (12.75, 8.72), (12.96, 9.42), (13.17, 9.64), (13.31, 10.16),
        (13.57, 10.80), (14.42, 11.57), (14.47, 11.90), (14.58, 12.09), (14.18, 12.48), (14.21, 12.80));

    /// <summary>Les limites des régions (tracés simplifiés, en pointillés sur la carte).</summary>
    public static IEnumerable<Point[]> LimitesRegions() => new[]
    {
        Points((13.0, 10.25), (13.6, 10.1), (14.2, 10.0), (15.2, 9.95)),
        Points((11.9, 7.75), (13.0, 7.95), (14.2, 7.6), (15.6, 7.4)),
        Points((10.9, 6.75), (11.3, 6.2), (12.4, 5.9), (13.6, 5.85), (14.8, 6.1)),
        Points((13.0, 5.88), (12.9, 4.8), (13.05, 3.9), (13.4, 3.2), (13.1, 2.0)),
        Points((9.6, 3.15), (10.5, 3.35), (11.5, 3.3), (12.3, 3.1), (13.35, 3.2)),
        Points((10.5, 3.35), (10.65, 3.9), (10.55, 4.5), (10.8, 4.9)),
        Points((10.8, 4.9), (11.2, 5.3), (11.3, 5.9), (11.35, 6.15)),
        Points((9.85, 5.15), (10.4, 5.0), (10.8, 4.9)),
        Points((9.2, 6.25), (9.75, 5.95), (10.2, 5.75), (10.7, 5.85), (11.3, 6.1)),
        Points((9.4, 3.8), (9.6, 4.3), (9.8, 4.75), (9.85, 5.15), (9.75, 5.95)),
    };

    /// <summary>Les 10 régions (nom et position de l'étiquette).</summary>
    public static IEnumerable<(string Nom, Point Point)> Regions() => new[]
    {
        ("EXTRÊME-NORD", Projeter(11.2, 14.4)), ("NORD", Projeter(8.9, 13.9)), ("ADAMAOUA", Projeter(7.0, 13.2)), ("NORD-OUEST", Projeter(6.55, 10.4)),
        ("OUEST", Projeter(5.2, 10.55)), ("SUD-OUEST", Projeter(5.25, 9.25)), ("LITTORAL", Projeter(4.45, 10.05)), ("CENTRE", Projeter(4.6, 12.0)),
        ("EST", Projeter(3.6, 14.4)), ("SUD", Projeter(2.6, 11.5))
    };

    /// <summary>Les pays voisins et la mer.</summary>
    public static IEnumerable<(string Nom, Point Point)> Voisins() => new[]
    {
        ("NIGERIA", Projeter(8.6, 10.6)), ("TCHAD", Projeter(10.5, 16.0)), ("RÉP. CENTRAFRICAINE", Projeter(5.8, 15.9)), ("CONGO", Projeter(1.35, 15.4)),
        ("GABON", Projeter(1.55, 11.9)), ("GUINÉE ÉQ.", Projeter(1.6, 10.2))
    };

    /// <summary>Les fleuves : Sanaga, Nyong, Bénoué, Wouri.</summary>
    public static IEnumerable<(string Nom, Point[] Trace)> Fleuves() => new[]
    {
        ("Sanaga", Points((13.9, 5.6), (13.0, 5.0), (12.2, 4.7), (11.5, 4.6), (11.0, 4.3), (10.5, 3.9), (10.13, 3.80), (9.75, 3.62), (9.6, 3.55))),
        ("Nyong", Points((12.7, 3.8), (12.0, 3.55), (11.3, 3.45), (10.6, 3.4), (10.0, 3.3), (9.9, 3.25))),
        ("Bénoué", Points((15.2, 9.4), (14.4, 9.25), (13.4, 9.3), (12.6, 9.0), (12.2, 8.7))),
        ("Wouri", Points((9.95, 4.6), (9.85, 4.2), (9.70, 4.05)))
    };

    /// <summary>Le lac Tchad et le lac de Mbakaou (centre, rayon en px).</summary>
    public static IEnumerable<(string Nom, Point Centre, double Rx, double Ry)> Lacs() => new[]
    {
        ("Lac Tchad", Projeter(13.05, 14.6), 22.0, 12.0), ("Mbakaou", Projeter(6.3, 12.85), 8.0, 4.0)
    };

    /// <summary>Les parcs nationaux (zones vertes).</summary>
    public static IEnumerable<(string Nom, Point Centre, double Rx, double Ry)> Parcs() => new[]
    {
        ("Parc de Waza", Projeter(11.3, 14.65), 12.0, 9.0), ("Parc de la Bénoué", Projeter(8.3, 13.85), 14.0, 10.0), ("Parc du Faro", Projeter(8.45, 12.85), 12.0, 9.0),
        ("Réserve du Dja", Projeter(3.15, 13.0), 22.0, 12.0), ("Campo-Ma'an", Projeter(2.45, 10.25), 12.0, 8.0), ("Parc de Lobéké", Projeter(2.35, 15.85), 9.0, 8.0),
        ("Parc de Korup", Projeter(5.05, 8.9), 8.0, 6.0)
    };

    /// <summary>Le relief : monts Mandara, plateau de l'Adamaoua, mont Cameroun.</summary>
    public static IEnumerable<(string Nom, Point Point)> Relief() => new[]
    {
        ("Monts Mandara", Projeter(10.95, 13.75)), ("Plateau de l'Adamaoua", Projeter(6.95, 12.9)), ("Mont Cameroun 4 040 m", Projeter(4.32, 9.05))
    };

    /// <summary>Les autres grandes routes du pays (en beige), en plus des lignes TransGest.</summary>
    public static IEnumerable<Point[]> AutresRoutes()
    {
        string[][] routes =
        {
            new[] { "douala", "limbe" }, new[] { "limbe", "buea" }, new[] { "douala", "kumba", "mamfe", "bamenda" }, new[] { "edea", "kribi" },
            new[] { "yaounde", "mbalmayo", "ebolowa", "ambam" }, new[] { "mbalmayo", "sangmelima", "abong-mbang" },
            new[] { "yaounde", "obala", "nanga-eboko", "bertoua", "batouri", "yokadouma" }, new[] { "bafoussam", "mbouda", "bamenda" },
            new[] { "bafoussam", "foumban", "banyo" }, new[] { "bamenda", "wum" }, new[] { "bamenda", "kumbo" }, new[] { "bafoussam", "dschang" },
            new[] { "bertoua", "garoua-boulai", "meiganga", "ngaoundere" }, new[] { "foumban", "tibati", "ngaoundere" },
            new[] { "ngaoundere", "garoua", "maroua", "kousseri" }, new[] { "maroua", "mokolo" }, new[] { "maroua", "mora" },
            new[] { "maroua", "kaele", "yagoua" }, new[] { "garoua", "guider" }, new[] { "ngaoundere", "poli" }, new[] { "ngaoundere", "touboro" },
            new[] { "douala", "yabassi" }, new[] { "edea", "eseka", "yaounde" }, new[] { "lolodorf", "kribi" }, new[] { "obala", "mbandjock" }
        };
        return routes.Select(r => r.Select(PointVille).ToArray());
    }

    /// <summary>Les numéros des routes nationales (petits panneaux rouges).</summary>
    public static IEnumerable<(string Nom, Point Point)> RoutesNationales() => new[]
    {
        ("N3", Projeter(3.95, 10.5)), ("N1", Projeter(8.1, 13.5)), ("N4", Projeter(4.4, 11.0)), ("N5", Projeter(4.9, 9.85)),
        ("N6", Projeter(5.78, 10.3)), ("N10", Projeter(4.3, 12.6)), ("N2", Projeter(3.1, 11.3)), ("N7", Projeter(3.4, 10.0))
    };

    /// <summary>Les villes étapes affichées sur les routes principales (comme sur une vraie carte routière).</summary>
    private static readonly Dictionary<string, string[]> Etapes = new()
    {
        ["douala|yaounde"] = new[] { "edea", "boumnyebel" },
        ["bafoussam|douala"] = new[] { "bafang", "nkongsamba", "loum" },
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
        "edea" => "Édéa", "buea" => "Buéa", "limbe" => "Limbé", "bangangte" => "Bangangté", "yaounde" => "Yaoundé", "ngaoundere" => "Ngaoundéré",
        "sangmelima" => "Sangmélima", "eseka" => "Éséka", "kaele" => "Kaélé", "garoua-boulai" => "Garoua-Boulaï", "abong-mbang" => "Abong-Mbang",
        "nanga-eboko" => "Nanga-Eboko",
        _ => char.ToUpper(cle[0]) + cle[1..]
    };

    public static Point MontCameroun => Projeter(4.20, 9.17);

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
    /// La position d'un car PARTI (le contrôleur a appuyé sur GO) : estimée d'après le temps écoulé depuis le GO
    /// et la durée du trajet. Il reste juste avant l'arrivée tant que le chef n'a pas confirmé (« Arrivé »).
    /// Un car pas encore parti, ou déjà arrivé, n'est pas sur la carte.
    /// </summary>
    public static PositionCar? Positionner(Depart d, DateTime maintenant)
    {
        if (d.Statut != StatutDepart.Parti || d.ParLe is not DateTime parti) return null;
        var ligne = d.Ligne!;
        var trace = Trace(ligne.Origine, ligne.Destination);
        var arrivee = parti.AddMinutes(ligne.DureeMinutes);
        double p = Math.Clamp((maintenant - parti).TotalMinutes / Math.Max(1, ligne.DureeMinutes), 0, 0.98);
        return new PositionCar(d, SurLeTrace(trace, p), maintenant > arrivee ? "En approche" : "En route", p, arrivee);
    }

    /// <summary>Le golfe de Guinée (la mer, à l'ouest du Littoral et du Sud).</summary>
    public static IEnumerable<Point> Ocean() => Points((7.0, 4.6), (8.7, 4.6), (9.6, 2.3), (9.6, -2.0), (7.0, -2.0));
}
