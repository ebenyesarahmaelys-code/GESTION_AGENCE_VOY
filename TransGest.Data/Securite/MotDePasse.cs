using System.Security.Cryptography;

namespace TransGest.Data.Securite;

/// <summary>
/// Les mots de passe ne sont JAMAIS enregistrés en clair : on enregistre une empreinte (hash PBKDF2 + sel).
/// Format stocké : "sel:empreinte" (en Base64).
/// </summary>
public static class MotDePasse
{
    public static string Hacher(string motDePasse)
    {
        byte[] sel = RandomNumberGenerator.GetBytes(16);
        byte[] empreinte = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(sel) + ":" + Convert.ToBase64String(empreinte);
    }

    public static bool Verifier(string motDePasse, string stocke)
    {
        var morceaux = stocke.Split(':');
        if (morceaux.Length != 2) return false;
        byte[] sel = Convert.FromBase64String(morceaux[0]);
        byte[] attendu = Convert.FromBase64String(morceaux[1]);
        byte[] calcule = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(attendu, calcule);
    }
}
