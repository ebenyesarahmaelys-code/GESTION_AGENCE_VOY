using MySqlConnector;
using TransGest.Core.Models;
using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data;

/// <summary>Ce que le GO a fait partir : le voyage, les colis partis et ceux reportés au départ suivant.</summary>
public record ResultatDepart(Depart Depart, List<Colis> ColisPartis, List<Colis> ColisReportes);

/// <summary>Ce que l'arrivée confirmée a terminé : le voyage et les colis arrivés.</summary>
public record ResultatArrivee(Depart Depart, List<Colis> ColisArrives, int Kilometres);

/// <summary>Une alerte « papiers et entretien » : un car ou un chauffeur, ce qui expire, et quand.</summary>
public record AlertePapier(string Type, int Id, string Qui, string Quoi, DateTime? Date, int KmDepuisVidange, bool Expire)
{
    /// <summary>« Expirée le 30/11 », « Dans 12 jours », « 5 200 km depuis la dernière ».</summary>
    public string Echeance => Quoi == "vidange" ? $"{KmDepuisVidange:#,0} km depuis la dernière".Replace(',', ' ')
        : Date is not DateTime d ? "" : Expire ? $"Expiré(e) le {d:dd/MM/yyyy}" : $"Dans {(d - DateTime.Today).Days} jour(s), le {d:dd/MM}";
}

/// <summary>
/// >>> FONCTIONNALITE : SUIVI DES VOYAGES, PAPIERS ET ENTRETIEN
/// - GO (contrôleur) : le car quitte la gare → il apparaît sur la carte, les colis chargés partent.
/// - Arrivé (chef d'agence, quand la gare d'arrivée appelle) : le voyage se termine, les colis sont arrivés,
///   le kilométrage du car augmente de la distance de la ligne.
/// - Papiers : visite technique, assurance (cars) et permis (chauffeurs). Expirés → on ne peut pas les programmer.
///   Vidange : alerte tous les 5 000 km (n'empêche pas de programmer).
/// </summary>
public class DepotSuivi
{
    public const int AlerteJours = 30;
    public const int IntervalleVidangeKm = 5000;

    private readonly BaseDeDonnees _db;
    public DepotSuivi(BaseDeDonnees db) => _db = db;

    /// <summary>GO : le car part. La vente est fermée, l'heure de départ réelle est notée, les colis partent.</summary>
    public (ResultatDepart? Resultat, string? Erreur) Partir(int departId, int controleurId, DateTime maintenant)
    {
        var depart = new DepotDeparts(_db).ParId(departId);
        if (depart == null) return (null, "Voyage introuvable.");
        if (depart.Statut >= StatutDepart.Parti) return (null, "Ce car est déjà parti.");
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        Executer(c, "UPDATE Departs SET Statut = $s, ParLe = $m WHERE Id = $d", tx,
            ("$s", (int)StatutDepart.Parti), ("$m", Texte(maintenant)), ("$d", departId));
        // plus de vente : les places gardées pendant un paiement sont libérées
        Executer(c, "UPDATE PlacesDepart SET Statut = 0, VerrouilleeJusqua = NULL, VerrouilleePar = NULL WHERE DepartId = $d AND Statut = 1", tx, ("$d", departId));
        var (partis, reportes) = DepotColis.Partir(c, tx, departId, maintenant);
        DepotCommunication.Notifier(c, tx, $"Agence:{depart.AgenceId}", "Car parti",
            $"Voyage {depart.Lettre} · {depart.Ligne} ({depart.Vehicule?.Immatriculation}) est parti à {maintenant:HH:mm} avec {depart.Embarques} passager(s) et {partis.Count} colis.", "voyage");
        DepotAudit.Ajouter(c, tx, controleurId, $"GO : voyage #{departId} parti", $"{depart.Embarques} passager(s), {partis.Count} colis, {reportes.Count} reporté(s)", maintenant);
        tx.Commit();
        depart.Statut = StatutDepart.Parti; depart.ParLe = maintenant;
        return (new ResultatDepart(depart, partis, reportes), null);
    }

    /// <summary>Arrivé : le chef d'agence confirme (la gare d'arrivée a appelé). Fin du voyage, colis arrivés, kilométrage du car.</summary>
    public (ResultatArrivee? Resultat, string? Erreur) Arriver(int departId, int chefId, DateTime maintenant)
    {
        var depart = new DepotDeparts(_db).ParId(departId);
        if (depart == null) return (null, "Voyage introuvable.");
        if (depart.Statut != StatutDepart.Parti) return (null, depart.Statut == StatutDepart.Arrive ? "Ce voyage est déjà arrivé." : "Ce car n'est pas encore parti (le contrôleur n'a pas appuyé sur GO).");
        int km = depart.Ligne?.DistanceOuEstimation ?? 0;
        using var c = _db.Ouvrir();
        using var tx = c.BeginTransaction();
        Executer(c, "UPDATE Departs SET Statut = $s, ArriveLe = $m WHERE Id = $d", tx,
            ("$s", (int)StatutDepart.Arrive), ("$m", Texte(maintenant)), ("$d", departId));
        Executer(c, "UPDATE Vehicules SET Kilometrage = Kilometrage + $km WHERE Id = $v", tx, ("$km", km), ("$v", depart.VehiculeId));
        var arrives = DepotColis.Arriver(c, tx, departId, maintenant);
        DepotAudit.Ajouter(c, tx, chefId, $"Arrivée confirmée : voyage #{departId}", $"{depart.Ligne} · {arrives.Count} colis · +{km} km", maintenant);
        tx.Commit();
        depart.Statut = StatutDepart.Arrive; depart.ArriveLe = maintenant;
        return (new ResultatArrivee(depart, arrives, km), null);
    }

    /// <summary>Les cars sur la route (GO fait, arrivée pas encore confirmée), pour le chef d'agence.</summary>
    public List<Depart> EnRoute(int agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, DepotDeparts.SelectDepart + " WHERE d.AgenceId = $a AND d.Statut = $s ORDER BY d.ParLe", null,
            ("$a", agenceId), ("$s", (int)StatutDepart.Parti));
        return DepotDeparts.LireDeparts(cmd);
    }

    // ------------------------------------------------------------------
    // Papiers et entretien
    // ------------------------------------------------------------------

    /// <summary>Les cars de l'agence avec leurs papiers et leur kilométrage.</summary>
    public List<Vehicule> Vehicules(int agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, """
            SELECT Id, Immatriculation, Modele, Classe, Capacite, AgenceId, FinVisite, FinAssurance, Kilometrage, KmDerniereVidange
            FROM Vehicules WHERE AgenceId = $a ORDER BY Classe, Immatriculation
            """, null, ("$a", agenceId));
        var liste = new List<Vehicule>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Vehicule
            {
                Id = r.GetInt32(0), Immatriculation = r.GetString(1), Modele = r.GetString(2), Classe = (Classe)r.GetInt32(3),
                Capacite = r.GetInt32(4), AgenceId = r.GetInt32(5),
                FinVisite = JourOuNull(r.IsDBNull(6) ? null : r.GetString(6)), FinAssurance = JourOuNull(r.IsDBNull(7) ? null : r.GetString(7)),
                Kilometrage = r.GetInt32(8), KmDerniereVidange = r.GetInt32(9)
            });
        return liste;
    }

    /// <summary>Les chauffeurs de l'agence avec la date d'expiration de leur permis.</summary>
    public List<Chauffeur> Chauffeurs(int agenceId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, "SELECT Id, Nom, IFNULL(Telephone, ''), IFNULL(NumeroPermis, ''), AgenceId, FinPermis FROM Chauffeurs WHERE AgenceId = $a ORDER BY Nom",
            null, ("$a", agenceId));
        var liste = new List<Chauffeur>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            liste.Add(new Chauffeur
            {
                Id = r.GetInt32(0), Nom = r.GetString(1), Telephone = r.GetString(2), NumeroPermis = r.GetString(3), AgenceId = r.GetInt32(4),
                FinPermis = JourOuNull(r.IsDBNull(5) ? null : r.GetString(5))
            });
        return liste;
    }

    /// <summary>
    /// Pourquoi ce car ne peut pas faire un voyage à cette date (null = il peut) : visite technique ou assurance expirée
    /// (ou qui expire avant le voyage). Une date pas encore renseignée ne bloque pas.
    /// </summary>
    public static string? RaisonCar(Vehicule v, DateTime jourVoyage)
    {
        if (v.FinVisite is DateTime fv && fv.Date < jourVoyage.Date) return $"Visite technique expirée le {fv:dd/MM}";
        if (v.FinAssurance is DateTime fa && fa.Date < jourVoyage.Date) return $"Assurance expirée le {fa:dd/MM}";
        return null;
    }

    public static string? RaisonChauffeur(Chauffeur ch, DateTime jourVoyage) =>
        ch.FinPermis is DateTime fp && fp.Date < jourVoyage.Date ? $"Permis expiré le {fp:dd/MM}" : null;

    /// <summary>Petit rappel non bloquant affiché à côté du car (« Vidange à prévoir »).</summary>
    public static string? AvertissementCar(Vehicule v) => v.KmDepuisVidange >= IntervalleVidangeKm ? "Vidange à prévoir" : null;

    /// <summary>Toutes les alertes de l'agence : expirés (rouge) puis ce qui expire dans les 30 jours (orange), et les vidanges.</summary>
    public List<AlertePapier> Alertes(int agenceId, DateTime aujourdhui)
    {
        var alertes = new List<AlertePapier>();
        void Ajouter(string type, int id, string qui, string quoi, DateTime? date)
        {
            if (date is not DateTime d) return;
            if (d.Date < aujourdhui.Date) alertes.Add(new AlertePapier(type, id, qui, quoi, d, 0, true));
            else if (d.Date <= aujourdhui.Date.AddDays(AlerteJours)) alertes.Add(new AlertePapier(type, id, qui, quoi, d, 0, false));
        }
        foreach (var v in Vehicules(agenceId))
        {
            Ajouter("car", v.Id, v.Immatriculation, "visite technique", v.FinVisite);
            Ajouter("car", v.Id, v.Immatriculation, "assurance", v.FinAssurance);
            if (v.KmDepuisVidange >= IntervalleVidangeKm) alertes.Add(new AlertePapier("car", v.Id, v.Immatriculation, "vidange", null, v.KmDepuisVidange, false));
        }
        foreach (var ch in Chauffeurs(agenceId)) Ajouter("chauffeur", ch.Id, ch.Nom, "permis de conduire", ch.FinPermis);
        return alertes.OrderByDescending(a => a.Expire).ThenBy(a => a.Date ?? DateTime.MaxValue).ToList();
    }

    /// <summary>Le chef renouvelle un papier : nouvelle date de fin (quoi = « visite technique », « assurance » ou « permis de conduire »).</summary>
    public string? Renouveler(string type, int id, string quoi, DateTime nouvelleFin, int utilisateurId)
    {
        if (nouvelleFin.Date <= DateTime.Today) return "La nouvelle date de fin doit être dans le futur.";
        string? sql = (type, quoi) switch
        {
            ("car", "visite technique") => "UPDATE Vehicules SET FinVisite = $f WHERE Id = $id",
            ("car", "assurance") => "UPDATE Vehicules SET FinAssurance = $f WHERE Id = $id",
            ("chauffeur", "permis de conduire") => "UPDATE Chauffeurs SET FinPermis = $f WHERE Id = $id",
            _ => null
        };
        if (sql == null) return "Papier inconnu.";
        using var c = _db.Ouvrir();
        Executer(c, sql, null, ("$f", Jour(nouvelleFin)), ("$id", id));
        DepotAudit.Ajouter(c, null, utilisateurId, $"Renouvelé : {quoi} ({type} #{id})", $"jusqu'au {nouvelleFin:dd/MM/yyyy}", DateTime.Now);
        return null;
    }

    /// <summary>La vidange est faite : on repart de zéro à partir du kilométrage actuel.</summary>
    public void VidangeFaite(int vehiculeId, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Vehicules SET KmDerniereVidange = Kilometrage WHERE Id = $id", null, ("$id", vehiculeId));
        DepotAudit.Ajouter(c, null, utilisateurId, $"Vidange faite (car #{vehiculeId})", "", DateTime.Now);
    }

    /// <summary>Saisie des papiers d'un car (écran admin ou chef) : dates et kilométrage.</summary>
    public void EnregistrerPapiersCar(int vehiculeId, DateTime? finVisite, DateTime? finAssurance, int? kilometrage, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Vehicules SET FinVisite = $v, FinAssurance = $a, Kilometrage = IFNULL($k, Kilometrage) WHERE Id = $id", null,
            ("$v", Jour(finVisite)), ("$a", Jour(finAssurance)), ("$k", kilometrage), ("$id", vehiculeId));
        DepotAudit.Ajouter(c, null, utilisateurId, $"Papiers du car #{vehiculeId} mis à jour", "", DateTime.Now);
    }

    public void EnregistrerPermis(int chauffeurId, DateTime? finPermis, int utilisateurId)
    {
        using var c = _db.Ouvrir();
        Executer(c, "UPDATE Chauffeurs SET FinPermis = $f WHERE Id = $id", null, ("$f", Jour(finPermis)), ("$id", chauffeurId));
        DepotAudit.Ajouter(c, null, utilisateurId, $"Permis du chauffeur #{chauffeurId} mis à jour", "", DateTime.Now);
    }
}
