namespace TransGest.Core.Modeles.Paiements;

// =====================================================================
// PAIEMENTS MOBILES : Tracy (branche feature/paiements)
// Sur le modèle de PaiementEspeces.
// =====================================================================

/// <summary>Paiement par Orange Money.</summary>
public class PaiementOrangeMoney : Paiement
{
    public string NumeroTelephone { get; set; } = "";
    public string CodeTransaction { get; set; } = "";

    public override string Moyen => "Orange Money";

    // TODO : frais Orange Money (ex. 1 % du montant, minimum 50 FCFA)
    public override decimal Frais() => 0m;

    // TODO : vérifier que le numéro commence par 69 ou 65x (Orange), fait 9 chiffres,
    // et que le code de transaction n'est pas vide.
    public override string? Valider() => "Paiement Orange Money : pas encore fait.";
}

/// <summary>Paiement par MTN Mobile Money.</summary>
public class PaiementMtnMomo : Paiement
{
    public string NumeroTelephone { get; set; } = "";
    public string CodeTransaction { get; set; } = "";

    public override string Moyen => "MTN MoMo";

    // TODO : frais MTN MoMo
    public override decimal Frais() => 0m;

    // TODO : vérifier que le numéro commence par 67, 68 ou 65x (MTN), fait 9 chiffres,
    // et que le code de transaction n'est pas vide.
    public override string? Valider() => "Paiement MTN MoMo : pas encore fait.";
}

/// <summary>Fonctions communes aux paiements par téléphone (numéros et frais).</summary>
internal static class OutilsPaiementMobile
{
    /// <summary>Enlève les espaces, tirets, points et l'indicatif +237 d'un numéro de téléphone.</summary>
    public static string NormaliserNumero(string? numero)
    {
        string n = (numero ?? "").Trim().Replace(" ", "").Replace("-", "").Replace(".", "");
        if (n.StartsWith("+237")) n = n[4..];
        else if (n.StartsWith("237") && n.Length == 12) n = n[3..];
        return n;
    }

    /// <summary>Un numéro camerounais valide fait exactement 9 chiffres.</summary>
    public static bool EstNumeroValide(string numero) =>
        numero.Length == 9 && numero.All(char.IsAsciiDigit);

    /// <summary>Frais = un pourcentage du montant, avec un minimum, arrondi au franc.</summary>
    public static decimal CalculerFrais(decimal montant, decimal taux, decimal minimum) =>
        Math.Max(minimum, Math.Round(montant * taux, 0, MidpointRounding.AwayFromZero));
}