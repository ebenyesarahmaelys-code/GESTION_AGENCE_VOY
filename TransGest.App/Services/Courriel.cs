using System.IO;
using System.Net;
using System.Net.Mail;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : ENVOI D'E-MAILS PAR GMAIL (code du mot de passe oublié)
/// L'application se connecte au serveur d'envoi de Gmail (smtp.gmail.com, port 587, connexion chiffrée)
/// avec le compte Gmail de l'agence et un « mot de passe d'application » (pas le vrai mot de passe du compte).
///
/// Réglage, sur chaque PC qui envoie des e-mails : fichier %AppData%\TransGest\gmail.txt avec deux lignes
///     transgest.agence@gmail.com
///     abcd efgh ijkl mnop        (le mot de passe d'application de 16 lettres donné par Google)
/// Ce fichier reste sur le PC : il n'est jamais mis sur Git.
/// </summary>
public static class Courriel
{
    private static readonly string Fichier =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "gmail.txt");

    private static (string Adresse, string MotDePasse)? Compte()
    {
        try
        {
            if (!File.Exists(Fichier)) return null;
            var lignes = File.ReadAllLines(Fichier).Select(l => l.Trim()).Where(l => l != "").ToArray();
            if (lignes.Length < 2 || !lignes[0].Contains('@')) return null;
            return (lignes[0], lignes[1].Replace(" ", ""));   // Google affiche le mot de passe d'application avec des espaces
        }
        catch { return null; }
    }

    /// <summary>true si le compte Gmail de l'agence est réglé sur ce PC.</summary>
    public static bool EstConfigure => Compte() != null;

    /// <summary>« m*****@gmail.com » : on montre où part le code sans afficher toute l'adresse.</summary>
    public static string Masquer(string email)
    {
        int at = email.IndexOf('@');
        if (at <= 1) return email;
        return email[0] + new string('*', at - 1) + email[at..];
    }

    /// <summary>Envoie un e-mail. Renvoie null si c'est parti, sinon la raison (pas d'internet, compte mal réglé…).</summary>
    public static async Task<string?> EnvoyerAsync(string destinataire, string sujet, string texte)
    {
        var compte = Compte();
        if (compte == null) return "L'envoi d'e-mails n'est pas réglé sur ce poste.";
        try
        {
            using var message = new MailMessage(new MailAddress(compte.Value.Adresse, "TransGest"), new MailAddress(destinataire))
            {
                Subject = sujet,
                Body = texte,
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
            };
            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(compte.Value.Adresse, compte.Value.MotDePasse),
                Timeout = 20000,
            };
            await smtp.SendMailAsync(message);
            return null;
        }
        catch (SmtpException ex) when (ex.StatusCode == SmtpStatusCode.MustIssueStartTlsFirst || ex.Message.Contains("5.7"))
        {
            return "Gmail a refusé la connexion : vérifiez l'adresse et le mot de passe d'application.";
        }
        catch (Exception)
        {
            return "L'e-mail n'a pas pu partir (pas de connexion internet ?).";
        }
    }
}
