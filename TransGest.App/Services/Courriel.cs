using System.IO;
using System.Net;
using System.Net.Mail;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : ENVOI D'E-MAILS PAR GMAIL (code du mot de passe oublié)
/// L'application se connecte au serveur d'envoi de Gmail (smtp.gmail.com, port 587, connexion chiffrée)
/// avec le compte Gmail de l'agence et un « mot de passe d'application » (pas le vrai mot de passe du compte).
///
/// Réglage, sur chaque PC qui envoie des e-mails : fichier %AppData%\TransGest\gmail.txt
///     transgest.agence@gmail.com
///     abcd efgh ijkl mnop        (le mot de passe d'application de 16 lettres donné par Google)
///     direction@exemple.com      (facultatif : l'adresse de l'administration, qui reçoit les rapports)
/// L'administrateur peut le remplir depuis l'onglet « Règles de vente » (bouton d'e-mail de test).
/// Ce fichier reste sur le PC : il n'est jamais mis sur Git.
/// Quand un e-mail ne part pas, une notification « E-mail non envoyé » donne la raison dans la cloche.
/// </summary>
public static class Courriel
{
    private static readonly string Fichier =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TransGest", "gmail.txt");

    private static (string Adresse, string MotDePasse, string Administration)? Compte()
    {
        try
        {
            if (!File.Exists(Fichier)) return null;
            var lignes = File.ReadAllLines(Fichier).Select(l => l.Trim()).Where(l => l != "").ToArray();
            if (lignes.Length < 2 || !lignes[0].Contains('@')) return null;
            string admin = lignes.Length >= 3 && lignes[2].Contains('@') ? lignes[2] : lignes[0];
            return (lignes[0], lignes[1].Replace(" ", ""), admin);   // Google affiche le mot de passe d'application avec des espaces
        }
        catch { return null; }
    }

    /// <summary>true si le compte Gmail de l'agence est réglé sur ce PC.</summary>
    public static bool EstConfigure => Compte() != null;

    /// <summary>L'adresse Gmail qui envoie (vide si rien n'est réglé).</summary>
    public static string AdresseExpediteur => Compte()?.Adresse ?? "";

    /// <summary>L'adresse qui reçoit les rapports du chef d'agence (par défaut : l'adresse de l'agence).</summary>
    public static string AdresseAdministration => Compte()?.Administration ?? "";

    /// <summary>Écrit le fichier gmail.txt de ce PC. Mot de passe vide = on garde celui qui est déjà enregistré.</summary>
    public static string? Enregistrer(string adresse, string motDePasse, string administration)
    {
        adresse = adresse.Trim(); administration = administration.Trim();
        motDePasse = motDePasse.Replace(" ", "").Trim();
        if (motDePasse == "") motDePasse = Compte()?.MotDePasse ?? "";
        if (!adresse.Contains('@')) return "Tapez l'adresse Gmail de l'agence.";
        if (motDePasse.Length != 16) return "Le mot de passe d'application de Google fait 16 lettres.";
        if (administration != "" && !administration.Contains('@')) return "L'adresse de l'administration n'est pas valide.";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);
            File.WriteAllLines(Fichier, administration == "" ? new[] { adresse, motDePasse } : new[] { adresse, motDePasse, administration });
            return null;
        }
        catch (Exception ex) { return "Impossible d'écrire le réglage : " + ex.Message; }
    }

    /// <summary>« m*****@gmail.com » : on montre où part le code sans afficher toute l'adresse.</summary>
    public static string Masquer(string email)
    {
        int at = email.IndexOf('@');
        if (at <= 1) return email;
        return email[0] + new string('*', at - 1) + email[at..];
    }

    /// <summary>
    /// Envoie un e-mail (avec une pièce jointe si besoin). Renvoie null si c'est parti, sinon la raison.
    /// signaler = true : en cas d'échec, une notification « E-mail non envoyé » apparaît dans la cloche.
    /// </summary>
    public static async Task<string?> EnvoyerAsync(string destinataire, string sujet, string texte,
                                                   string? pieceJointe = null, bool signaler = true)
    {
        string? raison = await Essayer(destinataire, sujet, texte, pieceJointe);
        if (raison != null && signaler) Signaler(destinataire, sujet, raison);
        return raison;
    }

    private static async Task<string?> Essayer(string destinataire, string sujet, string texte, string? pieceJointe)
    {
        var compte = Compte();
        if (compte == null) return "L'envoi d'e-mails n'est pas réglé sur ce poste (onglet Règles de vente de l'administrateur).";
        try
        {
            using var message = new MailMessage(new MailAddress(compte.Value.Adresse, "TransGest"), new MailAddress(destinataire))
            {
                Subject = sujet,
                Body = texte,
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
            };
            if (pieceJointe != null && File.Exists(pieceJointe)) message.Attachments.Add(new Attachment(pieceJointe));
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
        catch (FormatException)
        {
            return $"L'adresse « {destinataire} » n'est pas une adresse e-mail valide.";
        }
        catch (SmtpException ex) when (ex.InnerException is System.Net.Sockets.SocketException || ex.InnerException is IOException)
        {
            return "Pas de connexion avec Gmail : vérifiez internet (ou un antivirus qui bloque le port 587).";
        }
        catch (Exception ex)
        {
            return "L'e-mail n'a pas pu partir : " + ex.Message;
        }
    }

    /// <summary>Une notification dans la cloche du poste qui a essayé d'envoyer (et de l'administrateur).</summary>
    private static void Signaler(string destinataire, string sujet, string raison)
    {
        try
        {
            string cible = Session.Utilisateur is { } u ? $"Utilisateur:{u.Id}" : $"Role:{(int)TransGest.Core.Models.Role.Administrateur}";
            Session.Communication.Notifier(cible, "E-mail non envoyé", $"« {sujet} » pour {destinataire} : {raison}", "e-mail");
        }
        catch { /* base injoignable : rien de plus à faire */ }
    }
}
