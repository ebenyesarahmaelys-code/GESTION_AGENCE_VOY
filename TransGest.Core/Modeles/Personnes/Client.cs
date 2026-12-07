namespace TransGest.Core.Modeles.Personnes;

/// <summary>Un voyageur. HÉRITE de Personne et ajoute le numéro de CNI.</summary>
public class Client : Personne
{
    public string NumeroCni { get; set; } = "";

    public override string Libelle => NumeroCni == "" ? Nom : $"{Nom} (CNI {NumeroCni})";
}
