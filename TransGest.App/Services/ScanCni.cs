using OpenCvSharp;
using TransGest.Core.Services;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage.Streams;

namespace TransGest.App.Services;

/// <summary>
/// >>> FONCTIONNALITE : SCAN DE LA CNI (lecture de l'image)
/// Utilise l'OCR INTÉGRÉ à Windows 10/11 : gratuit, hors ligne, sans clé ni compte.
/// L'image (photo de la webcam ou fichier) est préparée avec OpenCV, lue par l'OCR,
/// puis le texte est analysé par LecteurCni (nom et numéro de CNI).
/// </summary>
public static class ScanCni
{
    /// <summary>Lit une image (webcam ou fichier) et renvoie ce qu'on a trouvé sur la carte.</summary>
    public static async Task<(InfosCni Infos, List<string> Texte)> LireAsync(Mat image)
    {
        var lignes = new List<string>();
        // 1er essai : l'image en niveaux de gris, à une taille que l'OCR accepte
        using (var prete = Preparer(image, contraste: false)) lignes.AddRange(await OcrAsync(prete));
        var infos = LecteurCni.Analyser(lignes);
        if (!infos.Rien && infos.Nom != "" && infos.Numero != "") return (infos, lignes);

        // 2e essai : contraste renforcé (utile sous une lumière faible)
        using (var prete = Preparer(image, contraste: true)) lignes.AddRange(await OcrAsync(prete));
        return (LecteurCni.Analyser(lignes), lignes);
    }

    public static Task<(InfosCni Infos, List<string> Texte)> LireFichierAsync(string chemin)
    {
        using var image = Cv2.ImRead(chemin, ImreadModes.Color);
        if (image.Empty()) throw new InvalidOperationException("Impossible d'ouvrir cette image.");
        return LireAsync(image);
    }

    private static Mat Preparer(Mat source, bool contraste)
    {
        var gris = new Mat();
        if (source.Channels() == 1) source.CopyTo(gris);
        else Cv2.CvtColor(source, gris, source.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);

        // l'OCR de Windows refuse les images trop grandes ; les trop petites sont agrandies (texte plus lisible)
        double max = OcrEngine.MaxImageDimension - 10;
        double cote = Math.Max(gris.Width, gris.Height);
        double echelle = cote > max ? max / cote : cote < 1200 ? Math.Min(2.0, max / cote) : 1.0;
        if (Math.Abs(echelle - 1.0) > 0.01) Cv2.Resize(gris, gris, new OpenCvSharp.Size(0, 0), echelle, echelle, InterpolationFlags.Cubic);

        if (contraste)
        {
            using var clahe = Cv2.CreateCLAHE(3.0, new OpenCvSharp.Size(8, 8));
            clahe.Apply(gris, gris);
        }
        return gris;
    }

    private static async Task<List<string>> OcrAsync(Mat image)
    {
        var moteur = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("fr"))
                     ?? OcrEngine.TryCreateFromUserProfileLanguages()
                     ?? throw new InvalidOperationException("La reconnaissance de texte de Windows n'est pas disponible sur ce PC (langue française à installer dans Paramètres › Langue).");

        Cv2.ImEncode(".png", image, out byte[] octets);
        using var flux = new InMemoryRandomAccessStream();
        using (var ecrivain = new DataWriter(flux.GetOutputStreamAt(0)))
        {
            ecrivain.WriteBytes(octets);
            await ecrivain.StoreAsync();
            await ecrivain.FlushAsync();
            ecrivain.DetachStream();
        }
        flux.Seek(0);
        var decodeur = await BitmapDecoder.CreateAsync(flux);
        using var bitmap = await decodeur.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
        var resultat = await moteur.RecognizeAsync(bitmap);
        return resultat.Lines.Select(l => l.Text).ToList();
    }
}
