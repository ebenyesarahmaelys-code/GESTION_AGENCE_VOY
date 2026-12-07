namespace TransGest.Core.Modeles;

/// <summary>Le billet remis au client après le paiement.</summary>
public class Billet : EntiteBase
{
    public int ReservationId { get; set; }
    public string Numero { get; set; } = "";        // ex. TG-0712-YDE-0042
    public DateTime EmisLe { get; set; } = DateTime.Now;
    public StatutBillet Statut { get; set; } = StatutBillet.Valide;

    public override string Libelle => $"Billet {Numero} · {Statut}";
}
