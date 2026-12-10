using System;
using System.Security.Cryptography;

namespace TransGest.Services.Paiements
{
    /// <summary>Génère la référence marchande d'un paiement : PAY-YYYYMMDDHHMMSS-XXXXXX (unique en base).</summary>
    public static class GenerateurReferencePaiement
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // 32 caractères : pas de biais avec octet % 32
        private static readonly RandomNumberGenerator Alea = RandomNumberGenerator.Create();

        public static string Generer(DateTime instant)
        {
            byte[] octets = new byte[6];
            Alea.GetBytes(octets);
            char[] suffixe = new char[6];
            for (int i = 0; i < suffixe.Length; i++)
                suffixe[i] = Alphabet[octets[i] % Alphabet.Length];
            return "PAY-" + instant.ToString("yyyyMMddHHmmss") + "-" + new string(suffixe);
        }
    }
}
