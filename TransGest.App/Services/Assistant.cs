using System.Globalization;
using System.Text;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.Services;

/// <summary>
/// L'ASSISTANT de l'administrateur. Il comprend des questions en français courant (« combien on a vendu aujourd'hui ? »,
/// « quelle ligne marche le mieux cette semaine ? », « comment ça se passe à Douala ? », « prévision pour demain »…)
/// et répond en phrases, à partir des VRAIES données de la base.
/// Fonctionnement : on repère des mots-clés (intention), la période (aujourd'hui, hier, semaine, mois) et l'agence
/// citée, puis on interroge les statistiques. Tout se fait sur le PC : pas d'Internet, pas d'IA externe.
/// </summary>
public static class Assistant
{
    public static readonly string[] Suggestions =
    {
        "Comment ça se passe aujourd'hui ?", "Combien on a vendu cette semaine ?", "Quelle ligne marche le mieux ce mois-ci ?",
        "Compare avec hier", "Quels voyages sont presque pleins ?", "Prévision pour demain", "Qui a le plus vendu aujourd'hui ?",
        "Combien d'annulations cette semaine ?", "Quelles promos sont en cours ?", "Rapports des agences"
    };

    public static string Repondre(string question)
    {
        string q = Normaliser(question);
        if (q.Trim() == "") return "Posez-moi une question sur l'activité, par exemple : « Comment ça se passe aujourd'hui ? »";

        var (du, au, periode) = Periode(q);
        var agence = Session.Admin.Agences().FirstOrDefault(a => q.Contains(Normaliser(a.Ville)));
        int? agenceId = agence?.Id;
        string ou = agence == null ? "sur tout le réseau" : $"à {agence.Ville}";

        if (Contient(q, "bonjour", "salut", "bonsoir", "hello"))
            return $"Bonjour {Session.Utilisateur?.Nom.Split(' ')[0]} ! Je peux vous faire le point sur les ventes, les lignes, les agences, les voyages presque pleins, les prévisions, les annulations et les promotions. Essayez : « Comment ça se passe aujourd'hui ? »";
        if (Contient(q, "aide", "que peux", "quoi demander", "quelles questions"))
            return "Vous pouvez me demander : " + string.Join(" ; ", Suggestions) + ". Vous pouvez aussi citer une ville (Yaoundé, Douala, Bafoussam) et une période (aujourd'hui, hier, cette semaine, ce mois-ci).";

        if (Contient(q, "prevision", "prevoir", "prevu", "demain", "semaine prochaine", "combien de passagers"))
            return Previsions(q, agenceId, ou);
        if (Contient(q, "compar") || (q.Contains("hier") && Contient(q, "par rapport", "versus", "vs", "difference")))
            return Comparer(agenceId, ou);
        if (Contient(q, "plein", "complet", "remplissage", "alerte", "vague"))
            return Pleins(agenceId, ou);
        if (Contient(q, "annul", "rembours"))
        {
            var b = Session.Statistiques.BilanPeriode(du, au, agenceId);
            return b.Annulations == 0 ? $"Aucune annulation {periode} {ou}."
                : $"{b.Annulations} annulation(s) {periode} {ou}, pour {Tarifs.Fcfa(b.Rembourse)} remboursés aux clients.";
        }
        if (Contient(q, "promo", "reduction", "code"))
        {
            var promos = Session.Communication.PromotionsEnCours(DateTime.Now);
            return promos.Count == 0 ? "Aucune promotion en cours. Vous pouvez en créer une dans l'onglet Promotions."
                : $"{promos.Count} promotion(s) en cours : " + string.Join(" ; ", promos.Select(p => $"{p.Libelle} ({p.Resume})")) + ".";
        }
        if (Contient(q, "rapport"))
        {
            var recus = Session.Communication.RapportsRecus();
            int nonLus = recus.Count(r => !r.Lu);
            return recus.Count == 0 ? "Aucun chef d'agence n'a encore envoyé de rapport."
                : $"{recus.Count} rapport(s) reçu(s), dont {nonLus} non lu(s). Le dernier : {recus[0].Agence}, journée du {recus[0].Jour:dd/MM}, {recus[0].Billets} billets et {Tarifs.Fcfa(recus[0].Montant)}.";
        }
        if (Contient(q, "en ligne", "internet", "a confirmer", "confirm"))
        {
            var b = Session.Statistiques.BilanPeriode(du, au, agenceId);
            return $"{b.EnLigne} réservation(s) en ligne {periode} {ou}. En ce moment, {b.AConfirmer} réservation(s) en ligne attendent d'être confirmées au guichet.";
        }
        if (Contient(q, "caissier", "vendeur", "guichet", "qui a le plus", "meilleur employe"))
            return Classement(Session.Statistiques.ParCaissier(du, au, agenceId), "Ventes par vendeur", periode, ou);
        if (Contient(q, "ligne", "trajet", "destination"))
            return Classement(Session.Statistiques.ParLigne(du, au, agenceId), "Classement des lignes", periode, ou);
        if (Contient(q, "agence", "ville") && agence == null)
            return Classement(Session.Statistiques.ParAgence(du, au), "Classement des agences", periode, "");
        if (Contient(q, "bus", "flotte", "chauffeur", "vehicule", "car "))
        {
            var bus = Session.Admin.Vehicules().Where(v => agenceId == null || v.AgenceId == agenceId).ToList();
            var chauffeurs = Session.Admin.Chauffeurs().Where(c => agenceId == null || c.AgenceId == agenceId).ToList();
            return $"Flotte {ou} : {bus.Count} bus ({bus.Count(v => v.Classe == Classe.Vip)} VIP, {bus.Count(v => v.Classe == Classe.Standard)} Standard, {bus.Sum(v => v.Capacite)} places au total) et {chauffeurs.Count} chauffeur(s).";
        }
        if (Contient(q, "vend", "billet", "recette", "argent", "encaiss", "chiffre", "gagne", "combien"))
        {
            var b = Session.Statistiques.BilanPeriode(du, au, agenceId);
            return $"{Majuscule(periode)} {ou} : {b.Billets} billet(s) vendu(s) et {Tarifs.Fcfa(b.Montant)} encaissés (remboursements déduits), dont {b.EnLigne} réservation(s) en ligne.";
        }
        if (Contient(q, "resume", "bilan", "comment", "situation", "point", "se passe", "ca va", "nouvelles", "activite"))
            return Resume(du, au, periode, agenceId, ou);

        return "Je n'ai pas compris la question. Essayez par exemple : « " + Suggestions[0] + " », « " + Suggestions[2] + " » ou « " + Suggestions[5] + " ».";
    }

    // ------------------------------------------------------------------

    private static string Resume(DateTime du, DateTime au, string periode, int? agenceId, string ou)
    {
        var b = Session.Statistiques.BilanPeriode(du, au, agenceId);
        var lignes = Session.Statistiques.ParLigne(du, au, agenceId);
        var pleins = Session.Statistiques.PresquePleins(DateTime.Now, 90, agenceId);
        var promos = Session.Communication.PromotionsEnCours(DateTime.Now);
        var sb = new StringBuilder();
        sb.Append($"{Majuscule(periode)} {ou} : {b.Billets} billet(s) vendu(s), {Tarifs.Fcfa(b.Montant)} encaissés, {b.Voyages} voyage(s) programmé(s)");
        sb.Append(b.Voyages > 0 ? $", remplissage moyen de {b.Remplissage} %. " : ". ");
        if (lignes.Count > 0) sb.Append($"La ligne qui marche le mieux est {lignes[0].Nom} avec {lignes[0].Billets} billet(s). ");
        sb.Append(pleins.Count == 0 ? "Aucun voyage n'est presque plein. " : $"{pleins.Count} voyage(s) sont remplis à plus de 90 % : pensez à ajouter une vague. ");
        if (b.Annulations > 0) sb.Append($"{b.Annulations} annulation(s), {Tarifs.Fcfa(b.Rembourse)} remboursés. ");
        if (b.AConfirmer > 0) sb.Append($"{b.AConfirmer} réservation(s) en ligne attendent la confirmation au guichet. ");
        if (promos.Count > 0) sb.Append($"{promos.Count} promotion(s) en cours.");
        return sb.ToString().Trim();
    }

    private static string Comparer(int? agenceId, string ou)
    {
        var aujourdhui = Session.Statistiques.BilanPeriode(DateTime.Today, DateTime.Today.AddDays(1), agenceId);
        var hier = Session.Statistiques.BilanPeriode(DateTime.Today.AddDays(-1), DateTime.Today, agenceId);
        string Evolution(int a, int h) => h == 0 ? (a == 0 ? "stable" : "en hausse (rien hier)") : a >= h ? $"en hausse de {(a - h) * 100 / h} %" : $"en baisse de {(h - a) * 100 / h} %";
        return $"Aujourd'hui {ou} : {aujourdhui.Billets} billets et {Tarifs.Fcfa(aujourdhui.Montant)}. Hier : {hier.Billets} billets et {Tarifs.Fcfa(hier.Montant)}. " +
               $"Les ventes sont {Evolution(aujourdhui.Billets, hier.Billets)}, la recette est {Evolution(aujourdhui.Montant, hier.Montant)}.";
    }

    private static string Pleins(int? agenceId, string ou)
    {
        var pleins = Session.Statistiques.PresquePleins(DateTime.Now, 90, agenceId);
        if (pleins.Count == 0) return $"Aucun voyage à venir n'est rempli à 90 % ou plus {ou}.";
        return $"{pleins.Count} voyage(s) presque plein(s) {ou} : " +
               string.Join(" ; ", pleins.Take(6).Select(p => $"{p.Ligne} le {p.Heure:dd/MM à HH:mm}, {p.Occupees} places sur {p.Capacite}")) +
               ". Le chef d'agence peut ajouter une vague.";
    }

    private static string Previsions(string q, int? agenceId, string ou)
    {
        var jour = q.Contains("aujourd") ? DateTime.Today : DateTime.Today.AddDays(1);
        int jours = Contient(q, "semaine") ? 7 : 1;
        var prev = Session.Statistiques.Previsions(agenceId, jours + (jour == DateTime.Today ? 0 : 1), DateTime.Today)
            .Where(p => p.Jour >= jour && p.Prevus > 0).ToList();
        if (prev.Count == 0) return $"Je n'ai pas encore assez de ventes passées {ou} pour faire une prévision. Il faut quelques jours d'historique.";
        if (jours == 1)
            return $"Prévision pour le {jour:dddd dd/MM} {ou} : " + string.Join(" ; ", prev.Select(p =>
                       $"{p.Ligne}, environ {p.Prevus} passagers, soit {p.BusConseilles} bus" +
                       (p.VoyagesProgrammes < p.BusConseilles ? $" (seulement {p.VoyagesProgrammes} programmé(s))" : ""))) + ".";
        return $"Prévision sur 7 jours {ou} : environ {prev.Sum(p => p.Prevus)} passagers au total. Le jour le plus chargé serait le " +
               $"{prev.GroupBy(p => p.Jour).OrderByDescending(g => g.Sum(p => p.Prevus)).First().Key:dddd dd/MM}.";
    }

    private static string Classement(List<Classement> liste, string titre, string periode, string ou)
    {
        if (liste.Count == 0) return $"Aucune vente {periode} {ou}.";
        return $"{titre} {periode} {ou} : " + string.Join(" ; ", liste.Take(5).Select((x, i) => $"{i + 1}. {x.Nom}, {x.Billets} billet(s), {Tarifs.Fcfa(x.Montant)}")) + ".";
    }

    /// <summary>La période citée dans la question (aujourd'hui par défaut).</summary>
    private static (DateTime Du, DateTime Au, string Libelle) Periode(string q)
    {
        var t = DateTime.Today;
        if (q.Contains("hier") && !Contient(q, "compar")) return (t.AddDays(-1), t, "hier");
        if (Contient(q, "semaine")) return (t.AddDays(-6), t.AddDays(1), "ces 7 derniers jours");
        if (Contient(q, "mois")) return (t.AddDays(-29), t.AddDays(1), "ces 30 derniers jours");
        return (t, t.AddDays(1), "aujourd'hui");
    }

    private static bool Contient(string q, params string[] mots) => mots.Any(q.Contains);

    private static string Majuscule(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];

    /// <summary>Minuscules, sans accents ni apostrophes typographiques : « Prévision » → « prevision ».</summary>
    public static string Normaliser(string texte)
    {
        var sb = new StringBuilder();
        foreach (char ch in texte.Replace('’', '\'').Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(ch));
        return " " + sb + " ";
    }
}
