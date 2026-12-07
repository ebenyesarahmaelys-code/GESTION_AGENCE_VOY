namespace TransGest.Core.Modeles.Personnes;

/// <summary>
/// HÉRITAGE : classe mère abstraite de Client et Employe.
/// ENCAPSULATION : le nom et le téléphone sont vérifiés dans les propriétés.
/// </summary>
public abstract class Personne : EntiteBase
{
    private string _nom = "";
    private string _telephone = "";

    public string Nom
    {
        get => _nom;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Le nom est obligatoire.");
            _nom = value.Trim();
        }
    }

    public string Telephone
    {
        get => _telephone;
        set
        {
            string t = (value ?? "").Replace(" ", "");
            if (t != "" && (t.Length < 9 || !t.All(char.IsDigit))) throw new ArgumentException("Le téléphone doit contenir au moins 9 chiffres.");
            _telephone = t;
        }
    }

    public override string Libelle => Nom;
}
