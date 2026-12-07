namespace TransGest.Core.Modeles;

/// <summary>Une ligne entre deux agences, avec ses prix et sa durée.</summary>
public class Ligne : EntiteBase
{
    private decimal _prixStandard;
    private decimal _prixVip;

    public int AgenceDepartId { get; set; }
    public int AgenceArriveeId { get; set; }
    public string VilleDepart { get; set; } = "";   // rempli à la lecture (affichage)
    public string VilleArrivee { get; set; } = "";  // rempli à la lecture (affichage)
    public int DureeMinutes { get; set; }

    public decimal PrixStandard
    {
        get => _prixStandard;
        set { if (value <= 0) throw new ArgumentException("Le prix doit être positif."); _prixStandard = value; }
    }

    public decimal PrixVip
    {
        get => _prixVip;
        set { if (value <= 0) throw new ArgumentException("Le prix doit être positif."); _prixVip = value; }
    }

    public decimal Prix(Classe classe) => classe == Classe.Vip ? PrixVip : PrixStandard;

    public override string Libelle => $"{VilleDepart} → {VilleArrivee}";
}
