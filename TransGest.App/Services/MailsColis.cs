using TransGest.Core.Models;
using TransGest.Core.Services;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : ENVOI DE COLIS — les e-mails envoyés à l'expéditeur ET au destinataire à chaque étape
/// (enregistré, en route, reporté au départ suivant, arrivé, retiré). L'envoi se fait en arrière-plan avec Gmail :
/// l'écran n'attend pas. Sans adresse e-mail, rien n'est envoyé (l'étiquette et le reçu suffisent).
/// </summary>
public static class MailsColis
{
    public static void Enregistre(Colis k) => Envoyer(k, $"Colis {k.Code} enregistré",
        $"Le colis {k.Code} ({k.Contenu}, {k.Poids:0.#} kg) de {k.ExpediteurNom} pour {k.DestinataireNom} est enregistré.\n" +
        $"Il partira avec le car {k.Trajet} du {k.DateDepart:dddd dd/MM à HH:mm}.\nPrix payé : {Tarifs.Fcfa(k.Prix)}.");

    public static void EnRoute(IEnumerable<Colis> colis)
    {
        foreach (var k in colis) Envoyer(k, $"Colis {k.Code} en route",
            $"Le colis {k.Code} est parti à {DateTime.Now:HH:mm} avec le car {k.Trajet}. Vous recevrez un message à son arrivée à {k.Destination}.");
    }

    public static void Reportes(IEnumerable<Colis> colis)
    {
        foreach (var k in colis) Envoyer(k, $"Colis {k.Code} : départ suivant",
            k.DateDepart == DateTime.MinValue
                ? $"Le colis {k.Code} n'a pas pu être chargé dans le car de ce jour. Il partira avec le prochain car {k.Trajet}."
                : $"Le colis {k.Code} n'a pas pu être chargé dans le car de ce jour. Il partira avec le car suivant, le {k.DateDepart:dddd dd/MM à HH:mm}.");
    }

    public static void Arrives(IEnumerable<Colis> colis)
    {
        foreach (var k in colis) Envoyer(k, $"Colis {k.Code} arrivé à {k.Destination}",
            $"Le colis {k.Code} est arrivé à la gare de {k.Destination}.\n" +
            $"{k.DestinataireNom} peut le retirer au guichet avec le code {k.Code} et sa CNI.");
    }

    public static void Retire(Colis k) => Envoyer(k, $"Colis {k.Code} retiré",
        $"Le colis {k.Code} a été remis à {k.DestinataireNom} le {DateTime.Now:dd/MM à HH:mm}. Merci d'avoir choisi TransGest.");

    private static void Envoyer(Colis k, string sujet, string texte)
    {
        foreach (var email in new[] { k.ExpediteurEmail, k.DestinataireEmail }.Where(e => e.Contains('@')).Distinct())
            _ = Courriel.EnvoyerAsync(email, "TransGest · " + sujet, texte + "\n\nTransGest");
    }
}
