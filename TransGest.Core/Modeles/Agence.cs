namespace TransGest.Core.Modeles;

/// <summary>Une agence (une gare) de la compagnie, ex. Yaoundé Mvan.</summary>
public class Agence : EntiteBase
{
    private string _code = "";

    public string Nom { get; set; } = "";
    public string Ville { get; set; } = "";

    /// <summary>ENCAPSULATION : le code fait toujours 3 lettres majuscules (ex. YDE).</summary>
    public string Code
    {
        get => _code;
        set
        {
            string c = (value ?? "").Trim().ToUpperInvariant();
            if (c.Length != 3 || !c.All(char.IsLetter)) throw new ArgumentException("Le code d'agence fait 3 lettres (ex. YDE).");
            _code = c;
        }
    }

    public override string Libelle => $"{Nom} ({Ville})";
}
