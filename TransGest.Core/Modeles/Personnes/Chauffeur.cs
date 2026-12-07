namespace TransGest.Core.Modeles.Personnes;

/// <summary>Un chauffeur. HÉRITE de Personne (il n'a pas de compte pour se connecter).</summary>
public class Chauffeur : Personne
{
    public string NumeroPermis { get; set; } = "";
    public int AgenceId { get; set; }
}
