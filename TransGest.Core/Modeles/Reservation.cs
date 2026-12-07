namespace TransGest.Core.Modeles;

/// <summary>La réservation d'un siège sur un départ par un client.</summary>
public class Reservation : EntiteBase
{
    public int DepartId { get; set; }
    public int ClientId { get; set; }
    public int NumeroSiege { get; set; }
    public decimal Montant { get; set; }
    public int? VendeurId { get; set; }
    public DateTime CreeeLe { get; set; } = DateTime.Now;
    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;

    public bool PeutEtreAnnulee => Statut is StatutReservation.EnAttente or StatutReservation.Payee;

    public override string Libelle => $"Réservation n°{Id} · siège {NumeroSiege} · {Statut}";
}
