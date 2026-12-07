namespace TransGest.Core.Modeles.Paiements;

/// <summary>
/// POLYMORPHISME : classe abstraite. Le guichet manipule un « Paiement » sans savoir
/// si c'est des espèces, Orange Money ou MTN MoMo : chaque sous-classe calcule
/// ses propres frais et fait sa propre vérification.
/// </summary>
public abstract class Paiement : EntiteBase
{
    public int ReservationId { get; set; }
    public decimal Montant { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>Nom du moyen de paiement affiché à l'écran.</summary>
    public abstract string Moyen { get; }

    /// <summary>Frais ajoutés au montant (0 par défaut).</summary>
    public virtual decimal Frais() => 0m;

    /// <summary>Montant total à payer.</summary>
    public decimal Total => Montant + Frais();

    /// <summary>Vérifie le paiement. Renvoie null si c'est bon, sinon le message d'erreur.</summary>
    public abstract string? Valider();

    public override string Libelle => $"{Moyen} · {Total:N0} FCFA";
}
