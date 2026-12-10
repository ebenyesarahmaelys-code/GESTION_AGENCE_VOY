using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace TransGest.Services.Billets
{
    /// <summary>
    /// Génère un numéro de billet au format TG-YYYYMMDD-XXXX.
    /// XXXX : 4 caractères aléatoires (alphabet sans I/O/0/1, ~1 million de combinaisons par jour).
    /// Unicité GARANTIE par l'index UNIQUE MySQL (uq_billets_numero_unique) :
    /// DepotBillets régénère un numéro en cas de collision (erreur MySQL 1062).
    /// </summary>
    public static class GenerateurNumeroBillet
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // 32 caractères => pas de biais avec un octet % 32
        private const int LongueurSuffixe = 4;
        private static readonly RandomNumberGenerator Alea = RandomNumberGenerator.Create();
        private static readonly Regex RegexFormat = new Regex(@"^TG-\d{8}-[A-HJ-NP-Z2-9]{4}$", RegexOptions.Compiled);

        public static string Generer(DateTime date)
        {
            byte[] octets = new byte[LongueurSuffixe];
            Alea.GetBytes(octets);

            char[] suffixe = new char[LongueurSuffixe];
            for (int i = 0; i < LongueurSuffixe; i++)
                suffixe[i] = Alphabet[octets[i] % Alphabet.Length];

            return "TG-" + date.ToString("yyyyMMdd") + "-" + new string(suffixe);
        }

        public static bool EstFormatValide(string numero)
        {
            return numero != null && RegexFormat.IsMatch(numero);
        }
    }
}
