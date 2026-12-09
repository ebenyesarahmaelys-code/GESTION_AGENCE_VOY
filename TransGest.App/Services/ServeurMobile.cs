using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace TransGest.App.Services;

/// <summary>
/// Le téléphone du contrôleur comme scanner.
/// L'application démarre un petit serveur web sur le PC (port 5050). Le téléphone, connecté au MÊME Wi-Fi,
/// ouvre la page en scannant le QR code affiché sur l'écran Embarquement. Il photographie le QR code d'un billet,
/// la page le décode (jsQR) et l'envoie au PC, qui contrôle avec les mêmes règles que l'écran (classe Controle).
/// Sécurité : chaque activation crée un JETON secret, mis dans le QR code ; sans lui, le serveur refuse tout.
/// </summary>
public sealed class ServeurMobile
{
    public const int Port = 5050;

    private WebApplication? _app;
    private readonly Func<(int DepartId, string Titre, string Compteur)?> _voyage;
    private readonly int _controleurId;

    /// <summary>Prévient l'écran du PC (appelé depuis le serveur : l'écran doit repasser sur son propre fil).</summary>
    public event Action<ResultatScan>? Scan;
    public event Action? TelephoneVu;

    public string Jeton { get; } = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
    public string Adresse => $"http://{AdresseIp() ?? "localhost"}:{Port}/?t={Jeton}";
    public bool Actif => _app != null;

    public ServeurMobile(Func<(int DepartId, string Titre, string Compteur)?> voyage, int controleurId)
    {
        _voyage = voyage;
        _controleurId = controleurId;
    }

    public async Task DemarrerAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory });
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls($"http://0.0.0.0:{Port}");
        var app = builder.Build();

        app.MapGet("/", () => Results.Content(Ressource("Mobile.index.html"), "text/html; charset=utf-8"));
        app.MapGet("/jsQR.js", () => Results.Content(Ressource("Mobile.jsQR.js"), "text/javascript; charset=utf-8"));

        // L'état affiché en haut du téléphone (le voyage choisi sur le PC + le compteur)
        app.MapGet("/api/etat", (HttpRequest req) =>
        {
            if (!JetonOk(req)) return Results.Unauthorized();
            TelephoneVu?.Invoke();
            var v = Executer(_voyage);
            return Results.Json(new { voyage = v?.Titre ?? "Aucun voyage choisi sur le PC", compteur = v?.Compteur ?? "" });
        });

        app.MapPost("/api/scan", async (HttpRequest req) =>
        {
            if (!JetonOk(req)) return Results.Unauthorized();
            var corps = await req.ReadFromJsonAsync<Demande>();
            var v = Executer(_voyage);
            if (v == null || string.IsNullOrWhiteSpace(corps?.Code))
                return Results.Json(new ResultatScan("Erreur", "Choisissez d'abord le voyage sur le PC", "", "", 0, false));
            var r = Executer(() => Controle.Analyser(corps.Code, v.Value.DepartId));
            Scan?.Invoke(r);
            return Results.Json(r);
        });

        app.MapPost("/api/embarquer", async (HttpRequest req) =>
        {
            if (!JetonOk(req)) return Results.Unauthorized();
            var corps = await req.ReadFromJsonAsync<Demande>();
            var r = Executer(() => Controle.Embarquer(corps?.BilletId ?? 0, _controleurId));
            Scan?.Invoke(r);
            return Results.Json(r);
        });

        await app.StartAsync();
        _app = app;
    }

    public async Task ArreterAsync()
    {
        if (_app == null) return;
        var app = _app;
        _app = null;
        await app.StopAsync();
        await app.DisposeAsync();
    }

    private sealed record Demande(string? Code, int BilletId);

    private bool JetonOk(HttpRequest req) => req.Query["t"] == Jeton;

    /// <summary>Les accès à la base et à l'écran se font sur le fil de l'interface (comme un clic sur le PC).</summary>
    private static T Executer<T>(Func<T> action) => System.Windows.Application.Current.Dispatcher.Invoke(action);

    private static string Ressource(string nom)
    {
        using var flux = typeof(ServeurMobile).Assembly.GetManifestResourceStream(nom)
                         ?? throw new FileNotFoundException("Ressource manquante : " + nom);
        using var lecteur = new StreamReader(flux);
        return lecteur.ReadToEnd();
    }

    /// <summary>
    /// L'adresse IP du PC sur le Wi-Fi / réseau local (celle que le téléphone doit appeler).
    /// On écarte les cartes réseau virtuelles (Hyper-V, WSL, VirtualBox, VMware, VPN…) dont l'adresse n'est pas joignable
    /// par le téléphone, et on préfère le Wi-Fi, puis le câble Ethernet.
    /// </summary>
    public static string? AdresseIp() => AdressesPossibles().FirstOrDefault();

    public static List<string> AdressesPossibles()
    {
        string[] virtuelles = { "virtual", "vethernet", "hyper-v", "wsl", "vmware", "virtualbox", "vbox", "docker", "vpn", "tap", "tunnel", "bluetooth" };
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                        && n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                        && !virtuelles.Any(v => (n.Name + " " + n.Description).ToLowerInvariant().Contains(v)))
            .OrderByDescending(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
            .ThenByDescending(n => n.GetIPProperties().GatewayAddresses.Any(g => !g.Address.ToString().StartsWith("0.")))
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => a.Address)
            .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !a.ToString().StartsWith("169.254"))
            .Select(a => a.ToString())
            .Distinct()
            .ToList();
    }
}
