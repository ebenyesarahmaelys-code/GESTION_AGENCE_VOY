namespace TransGest.Core.Modeles.Paiements;

/// <summary>EXEMPLE COMPLET : paiement en espèces au guichet.</summary>
public class PaiementEspeces : Paiement
{
    public decimal SommeRecue { get; set; }

    public override string Moyen => "Espèces";

    public decimal Monnaie => SommeRecue - Total;

    public override string? Valider()
    {
        if (Montant <= 0) return "Le montant doit être positif.";
        if (SommeRecue < Total) return $"Somme insuffisante : il manque {Total - SommeRecue:N0} FCFA.";
        return null;
    }
}
