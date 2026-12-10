using System.Linq;
using System.Text.RegularExpressions;
using TransGest.Modeles.Paiements;

namespace TransGest.Services.Paiements
{
    /// <summary>
    /// Vérifie les préfixes camerounais Orange Money / MTN MoMo.
    /// Orange : 69x et 655-659  |  MTN : 67x, 68x et 650-654.
    /// </summary>
    public static class ValidateurOperateurMobile
    {
        private static readonly Regex RegexOrange = new Regex(@"^(69\d|65[5-9])\d{6}$", RegexOptions.Compiled);
        private static readonly Regex RegexMtn = new Regex(@"^(67\d|68\d|65[0-4])\d{6}$", RegexOptions.Compiled);
        private static readonly Regex RegexMobileCamerounais = new Regex(@"^6\d{8}$", RegexOptions.Compiled);

        /// <summary>Ramène un numéro saisi (+237 6xx.., 00237.., espaces) au format 9 chiffres.</summary>
        public static string NormaliserTelephone(string brut)
        {
            if (string.IsNullOrWhiteSpace(brut)) return string.Empty;

            string n = new string(brut.Where(c => char.IsDigit(c) || c == '+').ToArray());
            if (n.StartsWith("+237")) n = n.Substring(4);
            else if (n.StartsWith("00237")) n = n.Substring(5);
            else if (n.StartsWith("237") && n.Length == 12) n = n.Substring(3);
            return n;
        }

        public static bool EstTelephoneMobileCamerounais(string telephone)
        {
            return RegexMobileCamerounais.IsMatch(NormaliserTelephone(telephone));
        }

        public static bool EstNumeroOrangeMoney(string telephone)
        {
            return RegexOrange.IsMatch(NormaliserTelephone(telephone));
        }

        public static bool EstNumeroMtnMomo(string telephone)
        {
            return RegexMtn.IsMatch(NormaliserTelephone(telephone));
        }

        /// <summary>Retourne PaiementMobile.CodeOrangeMoney, CodeMtnMomo, ou null si inconnu.</summary>
        public static string DetecterOperateur(string telephone)
        {
            if (EstNumeroOrangeMoney(telephone)) return PaiementMobile.CodeOrangeMoney;
            if (EstNumeroMtnMomo(telephone)) return PaiementMobile.CodeMtnMomo;
            return null;
        }

        /// <summary>Vérifie que le numéro du paiement correspond bien à l'opérateur choisi.</summary>
        public static bool ValiderPaiement(PaiementMobile paiement, out string erreur)
        {
            erreur = null;
            if (paiement == null) { erreur = "Le paiement est obligatoire."; return false; }
            if (paiement.Montant <= 0) { erreur = "Le montant doit être supérieur à zéro."; return false; }
            if (string.IsNullOrWhiteSpace(paiement.NumeroTelephone)) { erreur = "Le numéro de téléphone est obligatoire."; return false; }
            if (string.IsNullOrWhiteSpace(paiement.ReferenceTransaction)) { erreur = "La référence de transaction est obligatoire."; return false; }

            string detecte = DetecterOperateur(paiement.NumeroTelephone);
            if (detecte == null)
            {
                erreur = "Ce numéro n'appartient ni à Orange Money ni à MTN MoMo.";
                return false;
            }
            if (detecte != paiement.CodeOperateur)
            {
                erreur = "Ce numéro n'est pas un numéro " + paiement.NomOperateur + ".";
                return false;
            }
            return true;
        }
    }
}
