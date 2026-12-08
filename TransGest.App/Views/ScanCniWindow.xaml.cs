using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using OpenCvSharp;
using TransGest.App.Services;
using Window = System.Windows.Window;

namespace TransGest.App.Views;

/// <summary>
/// >>> FONCTIONNALITE : SCAN DE LA CNI (fenêtre)
/// Affiche la webcam en direct ; « Capturer » prend l'image et la fait lire (OCR de Windows).
/// « Importer une photo » sert si la webcam est mauvaise (photo prise au téléphone, scanner…).
/// Le caissier vérifie et corrige avant de cliquer sur « Utiliser ces informations ».
/// </summary>
public partial class ScanCniWindow : Window
{
    public string NomLu => TxtNom.Text.Trim();
    public string CniLue => TxtCni.Text.Trim();

    private readonly CancellationTokenSource _arret = new();
    private Mat? _derniereImage;
    private readonly object _verrou = new();

    /// <summary>Crée la fenêtre, posée au-dessus de la fenêtre active.</summary>
    public static ScanCniWindow Creer()
    {
        var fenetre = new ScanCniWindow();
        var active = System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive && w != fenetre);
        if (active != null) fenetre.Owner = active;
        else fenetre.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        return fenetre;
    }

    public ScanCniWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => DemarrerCamera();
        Closed += (_, _) => ArreterCamera();
    }

    // ------------------------------------------------------------------
    // Webcam en direct
    // ------------------------------------------------------------------
    private void DemarrerCamera()
    {
        TxtCamera.Text = "Ouverture de la webcam…";
        Task.Run(() =>
        {
            try
            {
                // la caméra est ouverte, lue et libérée dans CE fil uniquement
                using var cam = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                if (!cam.IsOpened()) { Dispatcher.Invoke(() => PasDeCamera()); return; }
                cam.Set(VideoCaptureProperties.FrameWidth, 1280);
                cam.Set(VideoCaptureProperties.FrameHeight, 720);
                Dispatcher.Invoke(() => TxtCamera.Text = "");
                using var image = new Mat();
                while (!_arret.IsCancellationRequested)
                {
                    if (!cam.Read(image) || image.Empty()) { Thread.Sleep(50); continue; }
                    lock (_verrou) { _derniereImage?.Dispose(); _derniereImage = image.Clone(); }
                    Cv2.ImEncode(".bmp", image, out byte[] octets);
                    if (_arret.IsCancellationRequested) break;
                    Dispatcher.Invoke(() => Apercu.Source = VersImage(octets));
                    Thread.Sleep(60);   // environ 15 images par seconde
                }
                cam.Release();
            }
            catch
            {
                if (!_arret.IsCancellationRequested)
                    try { Dispatcher.Invoke(() => PasDeCamera()); } catch { /* fenêtre déjà fermée */ }
            }
        });
    }

    private void PasDeCamera()
    {
        TxtCamera.Text = "Aucune webcam trouvée. Utilisez « Importer une photo » (photo de la carte prise au téléphone, par exemple).";
        BtnCapturer.IsEnabled = false;
    }

    private void ArreterCamera()
    {
        _arret.Cancel();   // le fil de la webcam s'arrête et libère la caméra tout seul
        lock (_verrou) { _derniereImage?.Dispose(); _derniereImage = null; }
    }

    private static BitmapImage VersImage(byte[] octets)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.StreamSource = new MemoryStream(octets);
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }

    // ------------------------------------------------------------------
    // Capturer / importer, puis lire
    // ------------------------------------------------------------------
    private async void OnCapturer(object sender, RoutedEventArgs e)
    {
        Mat? photo;
        lock (_verrou) photo = _derniereImage?.Clone();
        if (photo == null) { TxtEtat.Text = "La webcam n'a pas encore d'image. Réessayez dans une seconde."; return; }
        using (photo) await Lire(() => ScanCni.LireAsync(photo));
    }

    private async void OnImporter(object sender, RoutedEventArgs e)
    {
        var choix = new OpenFileDialog { Title = "Photo de la CNI", Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
        if (choix.ShowDialog(this) != true) return;
        try
        {
            using var image = Cv2.ImRead(choix.FileName, ImreadModes.Color);
            if (!image.Empty())
            {
                Cv2.ImEncode(".bmp", image, out byte[] octets);
                Apercu.Source = VersImage(octets);
            }
        }
        catch { /* l'aperçu n'est pas indispensable */ }
        await Lire(() => ScanCni.LireFichierAsync(choix.FileName));
    }

    private async Task Lire(Func<Task<(TransGest.Core.Services.InfosCni Infos, List<string> Texte)>> lecture)
    {
        TxtEtat.Text = "Lecture de la carte…";
        IsEnabled = false;
        try
        {
            var (infos, _) = await lecture();
            if (infos.Rien)
            {
                TxtEtat.Text = "Rien de lisible. Rapprochez la carte, évitez les reflets et réessayez, ou saisissez à la main.";
                return;
            }
            if (infos.Nom != "") TxtNom.Text = infos.Nom;
            if (infos.Numero != "") TxtCni.Text = infos.Numero;
            TxtEtat.Text = (infos.DepuisZoneMachine ? "Lu dans la zone lisible par machine (<<<). " : "Lu sur le recto de la carte. ")
                           + (infos.Nom == "" || infos.Numero == "" ? "Il manque une information : complétez à la main. " : "")
                           + "Vérifiez avant de valider.";
        }
        catch (Exception ex)
        {
            TxtEtat.Text = "Lecture impossible : " + ex.Message;
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private void OnChamp(object sender, System.Windows.Controls.TextChangedEventArgs e) =>
        BtnUtiliser.IsEnabled = NomLu != "" || CniLue != "";

    private void OnUtiliser(object sender, RoutedEventArgs e) => DialogResult = true;
    private void OnAnnuler(object sender, RoutedEventArgs e) => DialogResult = false;
}
