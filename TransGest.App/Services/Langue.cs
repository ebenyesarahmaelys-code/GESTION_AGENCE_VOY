using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace TransGest.App.Services;

/// <summary>
/// Français / anglais pour l'ESPACE VOYAGEUR (clients anglophones).
/// - Les textes fixes des écrans (titres, boutons, étiquettes) sont traduits avec le dictionnaire ci-dessous :
///   on parcourt les éléments de la fenêtre et on remplace leur texte (l'original est gardé pour revenir au français).
/// - Les textes calculés (messages, statuts, dates) utilisent Langue.T("français", "english").
/// - Les dates passent en anglais (culture en-GB) : « Monday 01/12 ».
/// </summary>
public static class Langue
{
    public static bool Anglais { get; private set; }

    /// <summary>Prévient les écrans pour qu'ils recalculent leurs textes.</summary>
    public static event Action? Changee;

    public static string T(string fr, string en) => Anglais ? en : fr;

    public static void Choisir(bool anglais)
    {
        Anglais = anglais;
        var culture = new CultureInfo(anglais ? "en-GB" : "fr-FR");
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        Changee?.Invoke();
    }

    // Texte d'origine (français) de chaque élément déjà traduit
    private static readonly ConditionalWeakTable<object, string> Originaux = new();

    /// <summary>Traduit (ou remet en français) tous les textes fixes sous cet élément.</summary>
    public static void Traduire(DependencyObject racine)
    {
        foreach (var element in Parcourir(racine))
        {
            switch (element)
            {
                case TextBlock tb when !BindingOperations.IsDataBound(tb, TextBlock.TextProperty):
                    if (tb.Inlines.Count > 1 || tb.Inlines.FirstInline is Run { } r && BindingOperations.IsDataBound(r, Run.TextProperty))
                    {
                        foreach (var run in tb.Inlines.OfType<Run>().Where(x => !BindingOperations.IsDataBound(x, Run.TextProperty)))
                            run.Text = Convertir(run, run.Text);
                    }
                    else tb.Text = Convertir(tb, tb.Text);
                    break;
                case ContentControl cc when cc.Content is string texte && !BindingOperations.IsDataBound(cc, ContentControl.ContentProperty):
                    cc.Content = Convertir(cc, texte);
                    break;
            }
            if (element is FrameworkElement { ToolTip: string bulle } fe && !BindingOperations.IsDataBound(fe, FrameworkElement.ToolTipProperty))
                fe.ToolTip = Convertir(fe.ToolTip, bulle);
        }
    }

    private static string Convertir(object cle, string actuel)
    {
        if (!Originaux.TryGetValue(cle, out var francais)) { francais = actuel; Originaux.Add(cle, francais); }
        return Anglais && Dictionnaire.TryGetValue(francais, out var anglais) ? anglais : francais;
    }

    private static IEnumerable<DependencyObject> Parcourir(DependencyObject parent)
    {
        yield return parent;
        var enfants = new HashSet<DependencyObject>();
        foreach (var e in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>()) enfants.Add(e);
        if (parent is Visual or System.Windows.Media.Media3D.Visual3D)
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++) enfants.Add(VisualTreeHelper.GetChild(parent, i));
        foreach (var enfant in enfants)
            foreach (var d in Parcourir(enfant)) yield return d;
    }

    /// <summary>Les textes fixes de l'espace voyageur (et de la carte) en anglais.</summary>
    private static readonly Dictionary<string, string> Dictionnaire = new()
    {
        ["ESPACE VOYAGEUR"] = "TRAVELLER AREA",
        ["Votre place, réservée\nen deux minutes."] = "Your seat, booked\nin two minutes.",
        ["Choisissez votre car, votre siège, payez par mobile money et voyagez avec votre e-billet."] = "Choose your coach and your seat, pay with mobile money and travel with your e-ticket.",
        ["Votre siège"] = "Your seat",
        ["Choisi sur le plan du car, gardé 15 min pendant l'achat."] = "Picked on the coach plan, held for 15 min while you pay.",
        ["Mobile money"] = "Mobile money",
        ["Paiement Orange Money ou MTN MoMo."] = "Pay with Orange Money or MTN MoMo.",
        ["E-billet"] = "E-ticket",
        ["Un QR code scanné à l'embarquement, et le suivi de votre car."] = "A QR code scanned at boarding, and live tracking of your coach.",
        ["NOS LIGNES"] = "OUR ROUTES",
        ["Connexion"] = "Sign in",
        ["Téléphone"] = "Phone number",
        ["Mot de passe"] = "Password",
        ["Se connecter"] = "Sign in",
        ["Créer mon compte voyageur"] = "Create my traveller account",
        ["Créer mon compte"] = "Create my account",
        ["Nom complet"] = "Full name",
        ["N° CNI"] = "ID card number",
        ["E-mail (facultatif)"] = "E-mail (optional)",
        ["Mot de passe (6 caractères min.)"] = "Password (6 characters min.)",
        ["J'ai déjà un compte"] = "I already have an account",
        ["Déconnexion"] = "Sign out",
        ["Accueil"] = "Home",
        ["Réserver"] = "Book",
        ["Mes voyages"] = "My trips",
        ["Suivre mon car"] = "Track my coach",
        ["Fidélité"] = "Loyalty",
        ["Vos voyages TransGest entre Yaoundé, Douala et Bafoussam."] = "Your TransGest trips between Yaoundé, Douala and Bafoussam.",
        ["VOTRE PROCHAIN VOYAGE"] = "YOUR NEXT TRIP",
        ["Mon e-billet (PDF)"] = "My e-ticket (PDF)",
        ["Suivre mon car sur la carte"] = "Track my coach on the map",
        ["AUCUN VOYAGE PRÉVU"] = "NO TRIP PLANNED",
        ["Où partez-vous ?"] = "Where are you going?",
        ["Choisissez votre trajet, votre siège, et payez par Orange Money ou MTN MoMo."] = "Choose your route and your seat, and pay with Orange Money or MTN MoMo.",
        ["Réserver un voyage"] = "Book a trip",
        ["FIDÉLITÉ"] = "LOYALTY",
        [" pts"] = " pts",
        ["Niveau "] = "Level ",
        ["BILLETS À VENIR"] = "UPCOMING TICKETS",
        ["VOYAGES EFFECTUÉS"] = "TRIPS TAKEN",
        ["BON À SAVOIR"] = "GOOD TO KNOW",
        ["OÙ ALLEZ-VOUS ?"] = "WHERE ARE YOU GOING?",
        ["DÉPART"] = "FROM",
        ["ARRIVÉE"] = "TO",
        ["CLASSE"] = "CLASS",
        ["Toutes"] = "All",
        ["DATE"] = "DATE",
        ["Choisir mes sièges"] = "Choose my seats",
        ["CHOISISSEZ VOS SIÈGES"] = "CHOOSE YOUR SEATS",
        ["Libre"] = "Free",
        ["Mes sièges"] = "My seats",
        ["Pris"] = "Taken",
        ["AVANT · CHAUFFEUR"] = "FRONT · DRIVER",
        ["PASSAGERS"] = "PASSENGERS",
        ["Retour"] = "Back",
        ["Continuer vers le paiement"] = "Continue to payment",
        ["Nom du passager"] = "Passenger name",
        ["PAIEMENT"] = "PAYMENT",
        ["MOYEN DE PAIEMENT"] = "PAYMENT METHOD",
        ["NUMÉRO À DÉBITER"] = "NUMBER TO CHARGE",
        ["CODE PROMO (FACULTATIF)"] = "PROMO CODE (OPTIONAL)",
        ["Payer"] = "Pay",
        ["Réservation enregistrée"] = "Booking registered",
        ["VOTRE CODE DE RÉSERVATION"] = "YOUR BOOKING CODE",
        ["À l'agence, donnez ce code (ou montrez votre bon de réservation) au guichet avec votre CNI : le caissier confirme votre réservation, enregistre vos bagages et vous remet votre billet. Ensuite, embarquement. Venez au moins 30 min avant le départ."] =
            "At the agency, give this code (or show your booking voucher) at the counter with your ID card: the cashier confirms your booking, checks in your luggage and hands you your ticket. Then boarding. Come at least 30 min before departure.",
        ["Mon bon de réservation (PDF)"] = "My booking voucher (PDF)",
        ["Nouvelle réservation"] = "New booking",
        ["MES VOYAGES (achetés en ligne et au guichet)"] = "MY TRIPS (bought online and at the counter)",
        ["Aucun voyage pour l'instant."] = "No trip yet.",
        ["Annuler"] = "Cancel",
        ["PROGRAMME FIDÉLITÉ"] = "LOYALTY PROGRAMME",
        [" points"] = " points",
        ["NIVEAU "] = "LEVEL ",
        ["Voyages effectués : "] = "Trips taken: ",
        ["1 point pour chaque tranche de 1 000 FCFA de billets. Bronze dès le premier voyage, Argent à 40 points, Or à 100 points."] =
            "1 point for every 1,000 FCFA of tickets. Bronze from your first trip, Silver at 40 points, Gold at 100 points.",
        ["NOTIFICATIONS"] = "NOTIFICATIONS",
        ["Tout marquer comme lu"] = "Mark all as read",
        ["Aucune notification."] = "No notifications.",
        // la carte (onglet « Suivre mon car »)
        ["SUIVRE MON CAR"] = "TRACK MY COACH",
        ["Temps réel"] = "Live",
        ["Démonstration"] = "Demo",
        ["Votre car"] = "Your coach",
        ["Cliquez sur un car ou une ville pour voir le détail. Molette : zoom · glisser : déplacer."] = "Click a coach or a city for details. Wheel: zoom · drag: move.",
        ["Recentrer"] = "Recenter",
    };
}
