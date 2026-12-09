using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TransGest.Core.Models;
using TransGest.Core.Services;
using TransGest.Data;

namespace TransGest.App.Services;

/// <summary>
/// Les documents du chef d'agence, en PDF A4 : le MANIFESTE (liste des passagers d'un voyage),
/// la FICHE DE ROUTE (le document du voyage, à signer) et le RAPPORT DU JOUR (caisse + voyages).
/// </summary>
public static class DocumentsPdf
{
    private const string Ambre = "#E09400", Gris = "#666666", Clair = "#F3F3F3", Trait = "#DDDDDD";

    public static string Dossier => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TransGest", "Documents");

    // ------------------------------------------------------------------
    // Manifeste
    // ------------------------------------------------------------------

    public static string Manifeste(Depart depart, List<LigneManifeste> passagers, string agence, string auteur)
    {
        string fichier = Chemin($"Manifeste_{depart.Ligne!.CodeOrigine}-{depart.Ligne.CodeDestination}_{depart.DateHeure:yyyyMMdd_HHmm}");
        Document.Create(doc => doc.Page(page =>
        {
            Page(page);
            page.Header().Element(e => EnTete(e, "MANIFESTE DES PASSAGERS", agence, depart));
            page.Content().PaddingTop(14).Column(col =>
            {
                col.Item().Row(r =>
                {
                    Case(r.RelativeItem(), "PASSAGERS", $"{passagers.Count} / {depart.Capacite}");
                    Case(r.RelativeItem(), "EMBARQUÉS", passagers.Count(p => p.Statut == StatutBillet.Utilise).ToString());
                    Case(r.RelativeItem(), "BAGAGES", $"{passagers.Sum(p => p.NombreBagages)} · {passagers.Sum(p => p.PoidsBagages):0.#} kg");
                    Case(r.RelativeItem(), "CHAUFFEUR", depart.NomChauffeur);
                });

                col.Item().PaddingTop(14).Table(t =>
                {
                    t.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(38); c.ConstantColumn(105); c.RelativeColumn(2); c.RelativeColumn(1.3f);
                        c.RelativeColumn(1.3f); c.RelativeColumn(2); c.ConstantColumn(40);
                    });
                    t.Header(h =>
                    {
                        foreach (var titre in new[] { "CODE", "BILLET", "PASSAGER", "TÉLÉPHONE", "N° CNI", "BAGAGES", "À BORD" })
                            h.Cell().Background(Clair).Padding(5).Text(titre).FontSize(7).Bold().FontColor(Gris);
                    });
                    foreach (var p in passagers)
                    {
                        Cellule(t, depart.CodeEmbarquement(p.Siege), true);
                        Cellule(t, p.Numero);
                        Cellule(t, p.Passager, true);
                        Cellule(t, p.Telephone);
                        Cellule(t, string.IsNullOrWhiteSpace(p.Cni) ? "-" : p.Cni);
                        Cellule(t, p.NombreBagages == 0 ? "-" : $"{p.CodesBagages} ({p.PoidsBagages:0.#} kg)");
                        // case à cocher à l'embarquement (déjà cochée si le contrôleur l'a scanné)
                        t.Cell().BorderBottom(0.5f).BorderColor(Trait).Padding(5).AlignCenter()
                            .Width(11).Height(11).Border(1).BorderColor(Gris)
                            .Background(p.Statut == StatutBillet.Utilise ? "#333333" : "#FFFFFF");
                    }
                });

                if (passagers.Count == 0)
                    col.Item().PaddingTop(20).AlignCenter().Text("Aucun billet vendu pour ce voyage.").FontColor(Gris);

                col.Item().PaddingTop(30).Row(r =>
                {
                    Signature(r.RelativeItem(), "Le chef d'agence");
                    r.ConstantItem(20);
                    Signature(r.RelativeItem(), "Le chauffeur");
                    r.ConstantItem(20);
                    Signature(r.RelativeItem(), "Le contrôleur");
                });
            });
            PiedDePage(page, auteur);
        })).GeneratePdf(fichier);
        return fichier;
    }

    // ------------------------------------------------------------------
    // Fiche de route
    // ------------------------------------------------------------------

    public static string FicheDeRoute(Depart depart, Chauffeur? chauffeur, List<LigneManifeste> passagers, string agence, string auteur)
    {
        var ligne = depart.Ligne!;
        var arrivee = depart.DateHeure.AddMinutes(ligne.DureeMinutes);
        string fichier = Chemin($"FicheDeRoute_{ligne.CodeOrigine}-{ligne.CodeDestination}_{depart.DateHeure:yyyyMMdd_HHmm}");
        int recette = passagers.Count * Tarifs.PrixBillet(ligne, depart.Classe);

        Document.Create(doc => doc.Page(page =>
        {
            Page(page);
            page.Header().Element(e => EnTete(e, "FICHE DE ROUTE", agence, depart));
            page.Content().PaddingTop(14).Column(col =>
            {
                Section(col, "LE VOYAGE");
                col.Item().Row(r =>
                {
                    Case(r.RelativeItem(), "LIGNE", ligne.ToString());
                    Case(r.RelativeItem(), "VAGUE", "V" + depart.Vague);
                    Case(r.RelativeItem(), "DÉPART PRÉVU", depart.DateHeure.ToString("dd/MM/yyyy HH:mm"));
                    Case(r.RelativeItem(), "ARRIVÉE PRÉVUE", arrivee.ToString("dd/MM/yyyy HH:mm"));
                });

                Section(col, "LE CAR ET LE CHAUFFEUR");
                col.Item().Row(r =>
                {
                    Case(r.RelativeItem(), "CAR", $"{depart.Vehicule!.Modele} {depart.Vehicule.Immatriculation}");
                    Case(r.RelativeItem(), "CLASSE · PLACES", $"{(depart.Classe == Classe.Vip ? "VIP" : "Standard")} · {depart.Capacite}");
                    Case(r.RelativeItem(), "CHAUFFEUR", chauffeur?.Nom ?? depart.NomChauffeur);
                    Case(r.RelativeItem(), "TÉL. · PERMIS", chauffeur == null ? "-" : $"{chauffeur.Telephone} · {chauffeur.NumeroPermis}");
                });

                Section(col, "LE CHARGEMENT");
                col.Item().Row(r =>
                {
                    Case(r.RelativeItem(), "PASSAGERS", $"{passagers.Count} / {depart.Capacite}");
                    Case(r.RelativeItem(), "BAGAGES EN SOUTE", $"{passagers.Sum(p => p.NombreBagages)} · {passagers.Sum(p => p.PoidsBagages):0.#} kg");
                    Case(r.RelativeItem(), "RECETTE BILLETS", Tarifs.Fcfa(recette));
                    Case(r.RelativeItem(), "MANIFESTE", "joint");
                });

                Section(col, "CONTRÔLE AVANT DÉPART (à cocher)");
                col.Item().Row(r =>
                {
                    foreach (var point in new[] { "Pneus", "Freins", "Feux", "Carburant", "Trousse de secours", "Papiers du car" })
                        r.RelativeItem().Row(x =>
                        {
                            x.ConstantItem(11).Height(11).Border(1).BorderColor(Gris);
                            x.RelativeItem().PaddingLeft(5).Text(point).FontSize(9);
                        });
                });

                Section(col, "À REMPLIR PENDANT LE VOYAGE");
                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                    foreach (var titre in new[] { "Heure réelle de départ", "Kilométrage au départ", "Heure réelle d'arrivée", "Kilométrage à l'arrivée" })
                        t.Cell().Border(0.5f).BorderColor(Trait).Padding(6).Column(c =>
                        {
                            c.Item().Text(titre).FontSize(8).FontColor(Gris);
                            c.Item().Height(22);
                        });
                });
                col.Item().PaddingTop(8).Border(0.5f).BorderColor(Trait).Padding(6).Column(c =>
                {
                    c.Item().Text("Incidents / observations").FontSize(8).FontColor(Gris);
                    c.Item().Height(60);
                });

                col.Item().PaddingTop(26).Row(r =>
                {
                    Signature(r.RelativeItem(), "Le chef d'agence (départ)");
                    r.ConstantItem(20);
                    Signature(r.RelativeItem(), "Le chauffeur");
                    r.ConstantItem(20);
                    Signature(r.RelativeItem(), "Agence d'arrivée (visa)");
                });
            });
            PiedDePage(page, auteur);
        })).GeneratePdf(fichier);
        return fichier;
    }

    // ------------------------------------------------------------------
    // Rapport du jour
    // ------------------------------------------------------------------

    public static string RapportDuJour(RapportJour rapport, string auteur)
    {
        string fichier = Chemin($"Rapport_{rapport.Jour:yyyyMMdd}");
        Document.Create(doc => doc.Page(page =>
        {
            Page(page);
            page.Header().Column(col =>
            {
                col.Item().Row(r =>
                {
                    r.RelativeItem().Text("TRANSGEST").FontSize(13).Bold().FontColor(Ambre).LetterSpacing(0.15f);
                    r.AutoItem().Text(rapport.Agence).FontSize(10).FontColor(Gris);
                });
                col.Item().PaddingTop(6).Text($"RAPPORT DU JOUR · {rapport.Jour:dddd dd/MM/yyyy}".ToUpperInvariant()).FontSize(18).Bold();
                col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Trait);
            });
            page.Content().PaddingTop(14).Column(col =>
            {
                col.Item().Row(r =>
                {
                    Case(r.RelativeItem(), "BILLETS VENDUS", rapport.TotalBillets.ToString());
                    Case(r.RelativeItem(), "ENCAISSÉ", Tarifs.Fcfa(rapport.TotalMontant));
                    Case(r.RelativeItem(), "VOYAGES DU JOUR", rapport.Voyages.Count.ToString());
                    Case(r.RelativeItem(), "REMPLISSAGE MOYEN", rapport.Voyages.Count == 0 ? "-"
                        : $"{rapport.Voyages.Average(v => v.Capacite == 0 ? 0 : v.Occupees * 100.0 / v.Capacite):0} %");
                });

                Section(col, "CAISSE PAR CAISSIER");
                TableauSimple(col, rapport.ParCaissier, "CAISSIER");
                Section(col, "CAISSE PAR MOYEN DE PAIEMENT");
                TableauSimple(col, rapport.ParMoyen, "MOYEN");

                Section(col, "VOYAGES DU JOUR");
                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(c => { c.ConstantColumn(50); c.RelativeColumn(2); c.ConstantColumn(40); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                    t.Header(h =>
                    {
                        foreach (var titre in new[] { "HEURE", "LIGNE", "VAGUE", "CAR", "REMPLISSAGE", "RECETTE" })
                            h.Cell().Background(Clair).Padding(5).Text(titre).FontSize(7).Bold().FontColor(Gris);
                    });
                    foreach (var v in rapport.Voyages)
                    {
                        Cellule(t, v.Heure.ToString("HH:mm"), true);
                        Cellule(t, v.Ligne);
                        Cellule(t, "V" + v.Vague);
                        Cellule(t, v.Car);
                        Cellule(t, $"{v.Occupees}/{v.Capacite} ({(v.Capacite == 0 ? 0 : v.Occupees * 100 / v.Capacite)} %)");
                        Cellule(t, Tarifs.Fcfa(v.Recette), true);
                    }
                });
                if (rapport.Voyages.Count == 0)
                    col.Item().PaddingTop(8).Text("Aucun voyage programmé ce jour-là.").FontColor(Gris);

                col.Item().PaddingTop(12).Text($"Billets annulés ce jour : {rapport.Annulations}").FontSize(9).FontColor(Gris);

                col.Item().PaddingTop(30).Row(r =>
                {
                    Signature(r.RelativeItem(), "Le chef d'agence");
                    r.ConstantItem(40);
                    Signature(r.RelativeItem(), "Visa de la direction");
                });
            });
            PiedDePage(page, auteur);
        })).GeneratePdf(fichier);
        return fichier;
    }

    // ------------------------------------------------------------------
    // Petits morceaux communs
    // ------------------------------------------------------------------

    private static string Chemin(string nom)
    {
        QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;
        Directory.CreateDirectory(Dossier);
        return Path.Combine(Dossier, nom + ".pdf");
    }

    private static void Page(PageDescriptor page)
    {
        page.Size(PageSizes.A4);
        page.Margin(36);
        page.PageColor("#FFFFFF");
        page.DefaultTextStyle(s => s.FontSize(9).FontColor("#111111"));
    }

    private static void EnTete(IContainer e, string titre, string agence, Depart depart) => e.Column(col =>
    {
        col.Item().Row(r =>
        {
            r.RelativeItem().Text("TRANSGEST").FontSize(13).Bold().FontColor(Ambre).LetterSpacing(0.15f);
            r.AutoItem().Text(agence).FontSize(10).FontColor(Gris);
        });
        col.Item().PaddingTop(6).Row(r =>
        {
            r.RelativeItem().Text(titre).FontSize(18).Bold();
            r.AutoItem().AlignBottom().Text($"Voyage {depart.Lettre} · {depart.Ligne} · {depart.DateHeure:dd/MM/yyyy HH:mm} · {depart.Vehicule?.Immatriculation}")
                .FontSize(10).Bold().FontColor(Ambre);
        });
        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Trait);
    });

    private static void PiedDePage(PageDescriptor page, string auteur) =>
        page.Footer().Row(r =>
        {
            r.RelativeItem().Text($"Édité le {DateTime.Now:dd/MM/yyyy HH:mm} par {auteur}").FontSize(7).FontColor(Gris);
            r.AutoItem().Text(t =>
            {
                t.Span("Page ").FontSize(7).FontColor(Gris);
                t.CurrentPageNumber().FontSize(7).FontColor(Gris);
                t.Span(" / ").FontSize(7).FontColor(Gris);
                t.TotalPages().FontSize(7).FontColor(Gris);
            });
        });

    private static void Section(ColumnDescriptor col, string titre) =>
        col.Item().PaddingTop(16).PaddingBottom(6).Text(titre).FontSize(8).Bold().FontColor(Ambre).LetterSpacing(0.08f);

    private static void Case(IContainer c, string titre, string valeur) =>
        c.PaddingRight(6).Background(Clair).Padding(8).Column(col =>
        {
            col.Item().Text(titre).FontSize(7).Bold().FontColor(Gris);
            col.Item().PaddingTop(2).Text(valeur).FontSize(11).Bold();
        });

    private static void Cellule(TableDescriptor t, string texte, bool gras = false)
    {
        var txt = t.Cell().BorderBottom(0.5f).BorderColor(Trait).Padding(5).Text(texte).FontSize(8.5f);
        if (gras) txt.Bold();
    }

    private static void TableauSimple(ColumnDescriptor col, List<LigneRapport> lignes, string titre)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(); c.RelativeColumn(); });
            t.Header(h =>
            {
                foreach (var x in new[] { titre, "BILLETS", "MONTANT" })
                    h.Cell().Background(Clair).Padding(5).Text(x).FontSize(7).Bold().FontColor(Gris);
            });
            foreach (var l in lignes)
            {
                Cellule(t, l.Libelle, true);
                Cellule(t, l.Billets.ToString());
                Cellule(t, Tarifs.Fcfa(l.Montant));
            }
        });
        if (lignes.Count == 0) col.Item().PaddingTop(4).Text("Aucune vente.").FontColor(Gris);
    }

    private static void Signature(IContainer c, string qui) =>
        c.Column(col =>
        {
            col.Item().Height(40).BorderBottom(0.5f).BorderColor(Gris);
            col.Item().PaddingTop(4).Text(qui).FontSize(8).FontColor(Gris);
        });
}
