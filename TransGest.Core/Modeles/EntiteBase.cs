namespace TransGest.Core.Modeles;

/// <summary>
/// CLASSE ABSTRAITE : tout ce qui est enregistré en base a un identifiant.
/// On ne crée jamais une « EntiteBase » toute seule : on crée une Agence, un Client, etc.
/// </summary>
public abstract class EntiteBase
{
    public int Id { get; set; }

    /// <summary>Texte affiché dans les listes. Chaque classe le redéfinit (polymorphisme).</summary>
    public abstract string Libelle { get; }

    public override string ToString() => Libelle;
}
