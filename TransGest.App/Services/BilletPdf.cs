using System.Diagnostics;
using System.IO;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TransGest.Core.Models;
using TransGest.Core.Services;

namespace TransGest.App.Services;

/// <summary>
/// Fabrique les billets en PDF (QuestPDF) avec un QR code (QRCoder) qui contient le numéro du billet.
/// Une page A5 paysage par passager (Standard = blanc, VIP = noir et or), puis une ÉTIQUETTE par bagage
/// (10 × 15 cm, à coller sur le bagage, avec un talon que le passager garde).
/// </summary>
public static class BilletPdf
{
    public static string Dossier => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TransGest", "Billets");

    /// <summary>Crée le PDF et renvoie son chemin.</summary>
    public static string Generer(Depart depart, IReadOnlyList<Billet> billets, IReadOnlyList<Bagage> bagages, string vendeur, MoyenPaiement moyen, bool duplicata = false, string? bonReservation = null)
    {
        QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;   // pas de plantage si une police manque un caractère
        Directory.CreateDirectory(Dossier);
        string fichier = Path.Combine(Dossier, $"{billets[0].Numero}{(billets.Count > 1 ? $"_+{billets.Count - 1}" : "")}{(duplicata ? "_duplicata" : "")}{(bonReservation != null ? "_bon" : "")}.pdf");

        Document.Create(doc =>
        {
            foreach (var billet in billets)
            {
                var sesBagages = bagages.Where(b => b.BilletId == billet.Id).ToList();
                doc.Page(page => Page(page, depart, billet, sesBagages, vendeur, moyen, duplicata, bonReservation));
            }
            // Les étiquettes bagages, après les billets
            foreach (var bagage in bagages)
            {
                var billet = billets.First(b => b.Id == bagage.BilletId);
                doc.Page(page => Etiquette(page, depart, billet, bagage));
            }
        }).GeneratePdf(fichier);

        return fichier;
    }

    /// <summary>Ouvre le PDF avec le lecteur par défaut de Windows (pour imprimer).</summary>
    public static void Ouvrir(string fichier) =>
        Process.Start(new ProcessStartInfo(fichier) { UseShellExecute = true });

    private static void Page(PageDescriptor page, Depart depart, Billet billet, List<Bagage> bagages, string vendeur, MoyenPaiement moyen, bool duplicata, string? bonReservation)
    {
        bool vip = billet.Classe == Classe.Vip;
        string fond = vip ? "#121212" : "#FFFFFF";
        string texte = vip ? "#F2F2F2" : "#111111";
        string accent = vip ? "#E3C16F" : "#E09400";
        string discret = vip ? "#9A9A9A" : "#666666";
        var ligne = depart.Ligne!;

        page.Size(PageSizes.A5.Landscape());
        page.Margin(0);
        page.PageColor(fond);
        page.DefaultTextStyle(s => s.FontSize(10).FontColor(texte));

        // ScaleToFit : si le contenu dépasse (nom long, plusieurs bagages, texte anglais), il est réduit au lieu de faire planter le PDF
        page.Content().Padding(28).ScaleToFit().Row(row =>
        {
            // ---------- partie principale ----------
            row.RelativeItem().PaddingRight(20).Column(col =>
            {
                col.Item().Row(r =>
                {
                    r.RelativeItem().Text("TRANSGEST").FontSize(14).Bold().FontColor(accent).LetterSpacing(0.15f);
                    r.AutoItem().Border(1).BorderColor(accent).PaddingVertical(3).PaddingHorizontal(10)
                        .Text(vip ? Langue.T("VIP · CLASSE AFFAIRES", "VIP · BUSINESS CLASS") : "STANDARD").FontSize(9).Bold().FontColor(accent);
                });

                // Bandeaux sur leur propre ligne (le texte peut passer à la ligne : pas de débordement, même en anglais)
                if (bonReservation != null)
                    col.Item().PaddingTop(8).Background("#4CC3FF").PaddingVertical(4).PaddingHorizontal(10)
                        .Text(Langue.T("BON DE RÉSERVATION · À CONFIRMER AU GUICHET", "BOOKING VOUCHER · TO CONFIRM AT THE COUNTER")).FontSize(9).Bold().FontColor("#0A0E13");
                if (duplicata)
                    col.Item().PaddingTop(8).Background("#FF6B6B").PaddingVertical(4).PaddingHorizontal(10)
                        .Text("DUPLICATA").FontSize(9).Bold().FontColor("#FFFFFF");

                col.Item().PaddingTop(18).Row(r =>
                {
                    r.RelativeItem().Column(c =>
                    {
                        c.Item().Text(ligne.CodeOrigine).FontSize(34).Bold();
                        c.Item().Text(ligne.Origine).FontColor(discret);
                    });
                    r.AutoItem().AlignMiddle().PaddingHorizontal(10).Text(">").FontSize(26).FontColor(accent);
                    r.RelativeItem().AlignRight().Column(c =>
                    {
                        c.Item().AlignRight().Text(ligne.CodeDestination).FontSize(34).Bold();
                        c.Item().AlignRight().Text(ligne.Destination).FontColor(discret);
                    });
                });

                col.Item().PaddingVertical(14).LineHorizontal(1).LineColor(vip ? "#3A3A3A" : "#DDDDDD");

                col.Item().Row(r =>
                {
                    Info(r.RelativeItem(), Langue.T("DATE", "DATE"), depart.DateHeure.ToString("dd/MM/yyyy"), discret);
                    Info(r.RelativeItem(), Langue.T("HEURE", "TIME"), depart.DateHeure.ToString("HH:mm"), discret);
                    Info(r.RelativeItem(), Langue.T("VAGUE", "WAVE"), depart.Vague.ToString(), discret);
                    Info(r.RelativeItem(), Langue.T("SIÈGE", "SEAT"), billet.Siege.ToString("00"), discret, accent);
                });

                col.Item().PaddingTop(12).Row(r =>
                {
                    Info(r.RelativeItem(2), Langue.T("PASSAGER", "PASSENGER"), billet.NomPassager, discret);
                    Info(r.RelativeItem(), Langue.T("TÉLÉPHONE", "PHONE"), billet.Telephone, discret);
                    Info(r.RelativeItem(), Langue.T("N° CNI", "ID CARD"), string.IsNullOrWhiteSpace(billet.Cni) ? "-" : billet.Cni, discret);
                });

                col.Item().PaddingTop(12).Row(r =>
                {
                    Info(r.RelativeItem(2), Langue.T("BAGAGES", "LUGGAGE"),
                        bagages.Count == 0 ? Langue.T("Aucun bagage en soute", "No hold luggage") : string.Join("  ", bagages.Select(b => $"{b.Code} ({b.Poids:0.#} kg)")), discret);
                    Info(r.RelativeItem(), Langue.T("CAR", "COACH"), depart.Vehicule?.Immatriculation ?? "", discret);
                    Info(r.RelativeItem(), Langue.T("PRIX", "PRICE"), Tarifs.Fcfa(billet.Prix + bagages.Sum(b => b.Frais)), discret, accent);
                });

                col.Item().PaddingTop(14).Text(t =>
                {
                    t.Span(Langue.T($"Vendu par {vendeur} · ", $"Sold by {vendeur} · ") + $"{Moyen(moyen)} · ").FontSize(8).FontColor(discret);
                    var regles = Session.Parametres.Lire();
                    t.Span(Langue.T("Présentez-vous 30 min avant le départ avec votre CNI (billet nominatif). " +
                                    $"Report : pénalité {regles.PenaliteReportPourcent} %. Annulation avant le départ : {regles.RemboursementPourcent} % remboursés.",
                                    "Arrive 30 min before departure with your ID card (personal ticket). " +
                                    $"Change of trip: {regles.PenaliteReportPourcent} % fee. Cancellation before departure: {regles.RemboursementPourcent} % refunded.")).FontSize(8).FontColor(discret);
                });
            });

            // ---------- talon détachable avec le QR code ----------
            row.ConstantItem(170).BorderLeft(1).BorderColor(vip ? "#3A3A3A" : "#CCCCCC").PaddingLeft(20).Column(col =>
            {
                col.Item().Text(Langue.T("EMBARQUEMENT", "BOARDING")).FontSize(9).Bold().FontColor(discret).LetterSpacing(0.1f);
                col.Item().PaddingTop(10).Background("#FFFFFF").Padding(6).Image(QrCode(billet.Numero));
                col.Item().PaddingTop(8).AlignCenter().Text(billet.Numero).FontFamily(Fonts.CourierNew).FontSize(9).Bold();
                // Le code d'embarquement à donner au contrôleur (voyage + siège), lisible même sans scanner
                col.Item().PaddingTop(12).AlignCenter().Text("CODE D'EMBARQUEMENT").FontSize(7).Bold().FontColor(discret);
                col.Item().AlignCenter().Text(depart.CodeEmbarquement(billet.Siege)).FontSize(26).Bold().FontColor(accent);
                col.Item().AlignCenter().Text($"voyage {depart.Lettre} · siège {billet.Siege:00}").FontSize(8).FontColor(discret);
                if (bonReservation != null)
                {
                    col.Item().PaddingTop(6).AlignCenter().Text(Langue.T("CODE À DONNER AU GUICHET", "CODE FOR THE COUNTER")).FontSize(7).Bold().FontColor(discret);
                    col.Item().AlignCenter().Text(bonReservation).FontFamily(Fonts.CourierNew).FontSize(18).Bold().FontColor(accent);
                }
                col.Item().AlignCenter().Text($"{ligne.CodeOrigine} - {ligne.CodeDestination} · {depart.DateHeure:HH:mm}").FontSize(9).FontColor(discret);
            });
        });
    }

    /// <summary>
    /// L'étiquette bagage (10 × 15 cm) : on la colle sur le bagage. Le contrôleur scanne son QR code et vérifie
    /// que le code correspond au siège du billet (S14 sur l'étiquette = siège 14 sur le billet).
    /// En bas, un talon détachable que le passager garde pour récupérer son bagage à l'arrivée.
    /// </summary>
    private static void Etiquette(PageDescriptor page, Depart depart, Billet billet, Bagage bagage)
    {
        var ligne = depart.Ligne!;
        page.Size(new PageSize(283, 425));   // 10 × 15 cm (en points)
        page.Margin(0);
        page.PageColor("#FFFFFF");
        page.DefaultTextStyle(s => s.FontSize(9).FontColor("#111111"));

        page.Content().ScaleToFit().Row(row =>
        {
            row.ConstantItem(14).Background("#FFB020");   // bande ambre (comme sur la maquette)
            row.RelativeItem().Padding(16).Column(col =>
            {
                col.Item().Text("ÉTIQUETTE BAGAGE · TRANSGEST").FontSize(8).Bold().FontColor("#666666").LetterSpacing(0.1f);
                col.Item().PaddingTop(6).Text($"{ligne.CodeOrigine} > {ligne.CodeDestination}").FontSize(30).Bold();
                col.Item().Text($"{ligne.Origine} vers {ligne.Destination}").FontColor("#666666");

                col.Item().PaddingTop(10).Background("#F3F3F3").Padding(8).AlignCenter()
                    .Text(bagage.Code).FontFamily(Fonts.CourierNew).FontSize(11).Bold();

                col.Item().PaddingTop(10).Row(r =>
                {
                    r.RelativeItem().Column(c =>
                    {
                        c.Item().Text(Langue.T("SIÈGE ", "SEAT ") + billet.Siege.ToString("00")).FontSize(16).Bold().FontColor("#E09400");
                        c.Item().PaddingTop(4).Text(billet.NomPassager).Bold();
                        c.Item().Text($"{bagage.Poids:0.#} kg" + (bagage.Frais > 0 ? $" · excédent {Tarifs.Fcfa(bagage.Frais)}" : ""));
                        c.Item().Text($"{depart.DateHeure:dd/MM/yyyy} · {depart.DateHeure:HH:mm} · V{depart.Vague}");
                        c.Item().Text($"Billet {billet.Numero}").FontSize(8).FontColor("#666666");
                    });
                    r.ConstantItem(90).Image(QrCode(bagage.Code));
                });

                // Talon passager (pointillés = à découper)
                col.Item().PaddingTop(16).Column(t =>
                {
                    t.Item().Text("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - -").FontSize(8).FontColor("#999999");
                    t.Item().PaddingTop(6).Text("TALON PASSAGER · à garder pour récupérer le bagage").FontSize(7).Bold().FontColor("#666666");
                    t.Item().PaddingTop(2).Text(bagage.Code).FontFamily(Fonts.CourierNew).FontSize(10).Bold();
                    t.Item().Text($"{billet.NomPassager} · siège {billet.Siege:00} · {bagage.Poids:0.#} kg").FontSize(8);
                });
            });
        });
    }

    /// <summary>
    /// >>> FONCTIONNALITE : COLIS — l'étiquette (10 × 15 cm) collée sur le colis, avec son code et son QR code,
    /// et en bas le reçu que l'expéditeur garde.
    /// </summary>
    public static string EtiquetteColis(Colis k)
    {
        QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;
        Directory.CreateDirectory(Dossier);
        string fichier = Path.Combine(Dossier, $"{k.Code}.pdf");
        Document.Create(doc => doc.Page(page =>
        {
            page.Size(new PageSize(283, 425));
            page.Margin(0);
            page.PageColor("#FFFFFF");
            page.DefaultTextStyle(s => s.FontSize(9).FontColor("#111111"));
            page.Content().ScaleToFit().Row(row =>
            {
                row.ConstantItem(14).Background("#1D4ED8");
                row.RelativeItem().Padding(16).Column(col =>
                {
                    col.Item().Text("COLIS · TRANSGEST").FontSize(8).Bold().FontColor("#666666").LetterSpacing(0.1f);
                    col.Item().PaddingTop(6).Text(k.Destination).FontSize(26).Bold();
                    col.Item().Text($"{k.Trajet} · départ {k.DateDepart:dd/MM HH:mm}").FontColor("#666666");
                    col.Item().PaddingTop(10).Row(r =>
                    {
                        r.RelativeItem().Column(c =>
                        {
                            c.Item().Text(k.Code).FontFamily(Fonts.CourierNew).FontSize(18).Bold();
                            c.Item().PaddingTop(6).Text("Pour : " + k.DestinataireNom).Bold();
                            c.Item().Text(k.DestinataireTelephone);
                            c.Item().PaddingTop(4).Text("De : " + k.ExpediteurNom);
                            c.Item().Text($"{k.Contenu} · {k.Poids:0.#} kg" + (k.Fragile ? " · FRAGILE" : ""));
                        });
                        r.ConstantItem(90).Image(QrCode(k.Code));
                    });
                    col.Item().PaddingTop(16).Column(t =>
                    {
                        t.Item().Text("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - -").FontSize(8).FontColor("#999999");
                        t.Item().PaddingTop(6).Text("REÇU EXPÉDITEUR · à garder").FontSize(7).Bold().FontColor("#666666");
                        t.Item().PaddingTop(2).Text(k.Code).FontFamily(Fonts.CourierNew).FontSize(10).Bold();
                        t.Item().Text($"{k.ExpediteurNom} → {k.DestinataireNom} · {Tarifs.Fcfa(k.Prix)} · {Moyen(k.Moyen)}").FontSize(8);
                        t.Item().Text("Retrait au guichet d'arrivée avec le code et la CNI du destinataire.").FontSize(7).FontColor("#666666");
                    });
                });
            });
        })).GeneratePdf(fichier);
        return fichier;
    }

    private static void Info(IContainer c, string titre, string valeur, string discret, string? couleur = null) =>
        c.Column(col =>
        {
            col.Item().Text(titre).FontSize(8).Bold().FontColor(discret).LetterSpacing(0.1f);
            var t = col.Item().Text(valeur).FontSize(13).Bold();
            if (couleur != null) t.FontColor(couleur);
        });

    private static string Moyen(MoyenPaiement m) => m switch
    {
        MoyenPaiement.OrangeMoney => "Orange Money",
        MoyenPaiement.MtnMomo => "MTN MoMo",
        _ => "Espèces"
    };

    /// <summary>Le QR code (image PNG) qui contient le numéro du billet : le contrôleur le scanne à l'embarquement.</summary>
    private static byte[] QrCode(string contenu)
    {
        using var generateur = new QRCodeGenerator();
        using var donnees = generateur.CreateQrCode(contenu, QRCodeGenerator.ECCLevel.Q);
        return new PngByteQRCode(donnees).GetGraphic(10);
    }
}
