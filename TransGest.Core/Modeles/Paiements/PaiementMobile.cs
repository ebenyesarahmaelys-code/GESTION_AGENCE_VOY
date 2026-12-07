namespace TransGest.Core.Modeles.Paiements;

// =====================================================================
// À COMPLÉTER : OMPIBA (branche feature/paiements)
// Sur le modèle de PaiementEspeces.
// =====================================================================

/// <summary>Paiement par Orange Money.</summary>
public class PaiementOrangeMoney : Paiement
{
    public string NumeroTelephone { get; set; } = "";
    public string CodeTransaction { get; set; } = "";

    public override string Moyen => "Orange Money";

    // TODO Ompiba : frais Orange Money (ex. 1 % du montant, minimum 50 FCFA)
    public override decimal Frais() => 0m;

    // TODO Ompiba : vérifier que le numéro commence par 69 ou 65x (Orange), fait 9 chiffres,
    // et que le code de transaction n'est pas vide.
    public override string? Valider() => "Paiement Orange Money : pas encore fait.";
}

/// <summary>Paiement par MTN Mobile Money.</summary>
public class PaiementMtnMomo : Paiement
{
    public string NumeroTelephone { get; set; } = "";
    public string CodeTransaction { get; set; } = "";

    public override string Moyen => "MTN MoMo";

    // TODO Ompiba : frais MTN MoMo
    public override decimal Frais() => 0m;

    // TODO Ompiba : vérifier que le numéro commence par 67, 68 ou 65x (MTN), fait 9 chiffres,
    // et que le code de transaction n'est pas vide.
    public override string? Valider() => "Paiement MTN MoMo : pas encore fait.";
}
