using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TransGest.Core.Services;

/// <summary>Ce qu'on a pu lire sur la carte (vide si rien trouvé). Le caissier vérifie toujours avant de valider.</summary>
public record InfosCni(string Nom, string Numero, bool DepuisZoneMachine)
{
    public bool Rien => Nom == "" && Numero == "";
}

/// <summary>
/// >>> FONCTIONNALITE : SCAN DE LA CNI (analyse du texte lu par l'OCR de Windows)
/// 1) Zone lisible par machine (lignes avec des « &lt;&lt;&lt; » au dos des cartes biométriques) : la plus fiable.
/// 2) Sinon, les rubriques imprimées : NOM / SURNAME, PRÉNOMS / GIVEN NAMES, N°.
/// </summary>
public static class LecteurCni
{
    public static InfosCni Analyser(IEnumerable<string> lignesLues)
    {
        var lignes = lignesLues.Select(l => (l ?? "").Trim()).Where(l => l != "").ToList();
        var mrz = DepuisZoneMachine(lignes);
        var recto = DepuisRubriques(lignes);
        if (mrz == null) return recto;
        // on complète ce que la zone machine n'a pas donné avec le recto
        return new InfosCni(mrz.Nom != "" ? mrz.Nom : recto.Nom, mrz.Numero != "" ? mrz.Numero : recto.Numero, true);
    }

    // ------------------------------------------------------------------
    // 1) Zone lisible par machine (format carte d'identité : 3 lignes de 30 caractères)
    // ------------------------------------------------------------------
    private static InfosCni? DepuisZoneMachine(List<string> lignes)
    {
        var mrz = lignes
            .Select(l => l.ToUpperInvariant().Replace(" ", "").Replace("«", "<").Replace("‹", "<").Replace("(", "<").Replace("{", "<").Replace("[", "<"))
            .Where(l => l.Count(ch => ch == '<') >= 2 && l.Length >= 15)
            .ToList();
        if (mrz.Count == 0) return null;

        string numero = "", nom = "";
        foreach (var l in mrz)
        {
            // Ligne 1 : I + type + pays (3) + numéro du document (9)   ex. IDCMR123456789<<<<<<<<<<<<<<<
            var m1 = Regex.Match(l, @"^[I1][A-Z<][A-Z<]{3}([A-Z0-9<]{9})");
            if (numero == "" && m1.Success)
            {
                numero = m1.Groups[1].Value.Trim('<');
                continue;
            }
            // Ligne 3 : NOM<<PRENOM<AUTRE<<<   (les chiffres lus par erreur sont corrigés : 0→O, 1→I, 5→S…)
            string lettres = CorrigerLettres(l);
            var m3 = Regex.Match(lettres, @"^([A-Z]+(?:<[A-Z]+)*)<<([A-Z]+(?:<[A-Z]+)*)");
            if (nom == "" && m3.Success && Regex.Matches(l, @"\d").Count <= 3)
                nom = (m3.Groups[1].Value.Replace('<', ' ') + " " + m3.Groups[2].Value.Replace('<', ' ')).Trim();
        }
        if (nom == "" && numero == "") return null;
        return new InfosCni(Joli(nom), numero, true);
    }

    private static string CorrigerLettres(string l) =>
        l.Replace('0', 'O').Replace('1', 'I').Replace('5', 'S').Replace('8', 'B').Replace('2', 'Z');

    // ------------------------------------------------------------------
    // 2) Rubriques imprimées sur la carte
    // ------------------------------------------------------------------
    private static InfosCni DepuisRubriques(List<string> lignes)
    {
        string nom = Valeur(lignes, @"^(NOM|SURNAME)\b", @"PRENOM");
        string prenoms = Valeur(lignes, @"^(PRENOMS?|GIVEN\s*NAMES?)\b", null);

        string numero = "";
        foreach (var l in lignes)
        {
            var m = Regex.Match(SansAccents(l).ToUpperInvariant(), @"(?:N\s*[°ºO0]|NUMERO|NUMBER|NO\.)\s*[:.\-]?\s*([A-Z0-9]{6,20})");
            if (m.Success && m.Groups[1].Value.Count(char.IsDigit) >= 5) { numero = m.Groups[1].Value; break; }
        }
        if (numero == "")
            foreach (var l in lignes)
            {
                var m = Regex.Match(l.Replace(" ", ""), @"(?<!\d)\d{9,17}(?!\d)");
                if (m.Success) { numero = m.Value; break; }
            }

        return new InfosCni(Joli($"{nom} {prenoms}".Trim()), numero, false);
    }

    /// <summary>La valeur d'une rubrique : sur la même ligne après « : », sinon la ligne suivante.</summary>
    private static string Valeur(List<string> lignes, string rubrique, string? exclure)
    {
        for (int i = 0; i < lignes.Count; i++)
        {
            string l = SansAccents(lignes[i]).ToUpperInvariant();
            if (!Regex.IsMatch(l, rubrique)) continue;
            if (exclure != null && Regex.IsMatch(l, exclure)) continue;
            // « NOM / SURNAME : ATANGANA » → ATANGANA
            string reste = Regex.Replace(SansAccents(lignes[i]),
                @"^\s*(NOM|SURNAME|PRENOMS?|GIVEN\s*NAMES?)\s*(/\s*(SURNAME|GIVEN\s*NAMES?))?\s*[:.]?\s*", "", RegexOptions.IgnoreCase).Trim();
            if (EstUnNom(reste)) return lignes[i].Substring(lignes[i].Length - reste.Length).Trim();
            for (int j = i + 1; j < Math.Min(i + 3, lignes.Count); j++)
                if (EstUnNom(lignes[j]) && !Regex.IsMatch(SansAccents(lignes[j]).ToUpperInvariant(), @"PRENOM|GIVEN|NAISSANCE|BIRTH|SEXE|\bSEX\b|DATE|LIEU"))
                    return lignes[j].Trim();
        }
        return "";
    }

    private static bool EstUnNom(string s) =>
        s.Length >= 2 && s.Count(char.IsLetter) >= 2 && !s.Any(char.IsDigit);

    private static string SansAccents(string s)
    {
        var sb = new StringBuilder();
        foreach (char ch in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>« EBENYE SARAH MAELYS » → « EBENYE Sarah Maelys » (nom en majuscules, prénoms en minuscules).</summary>
    private static string Joli(string s)
    {
        var mots = Regex.Split(s.Trim(), @"\s+").Where(m => m != "").ToList();
        if (mots.Count == 0) return "";
        var ti = CultureInfo.GetCultureInfo("fr-FR").TextInfo;
        return string.Join(" ", mots.Select((m, i) => i == 0 ? m.ToUpperInvariant() : ti.ToTitleCase(m.ToLowerInvariant())));
    }
}
