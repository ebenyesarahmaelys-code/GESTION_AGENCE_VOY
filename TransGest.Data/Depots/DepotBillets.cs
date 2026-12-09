using static TransGest.Data.BaseDeDonnees;

namespace TransGest.Data.Depots;

// =====================================================================
// DÉPÔT DES BILLETS : Tracy (branches feature/billets et feature/historique-ventes)
// Chaque action importante est notée avec _db.Journaliser(c, "...") (l'admin la voit en direct).
// =====================================================================
public class DepotBillets
{
    private readonly BaseDeDonnees _db;
    public DepotBillets(BaseDeDonnees db) => _db = db;

    // Requête commune pour lire les billets.
    private const string SelectBillets =
        "SELECT Id, ReservationId, Numero, EmisLe, Statut FROM Billets ";

    // >>> FONCTIONNALITE : ÉMETTRE UN BILLET après le paiement
    /// <summary>
    /// Émet le billet d'une réservation payée, avec un numéro unique du type TG-0712-YDE-0042.
    /// Renvoie le billet existant s'il y en a déjà un, ou null si la réservation n'existe pas ou n'est pas payée.
    /// </summary>
    public Billet? Emettre(int reservationId)
    {
        // Un billet existe déjà pour cette réservation : on le renvoie, sans en créer un second.
        var existant = TrouverParReservation(reservationId);
        if (existant != null) return existant;

        using var c = _db.Ouvrir();

        // La réservation doit exister et être payée.
        using var cmdStatut = Commande(c, "SELECT Statut FROM Reservations WHERE Id = @id", ("@id", reservationId));
        object? statut = cmdStatut.ExecuteScalar();
        if (statut == null) return null;
        if ((StatutReservation)Convert.ToInt32(statut) != StatutReservation.Payee) return null;

        // Code de l'agence de départ de la ligne (ex. YDE).
        using var cmdCode = Commande(c,
            "SELECT a.Code FROM Reservations r " +
            "JOIN Departs d ON d.Id = r.DepartId " +
            "JOIN Lignes l ON l.Id = d.LigneId " +
            "JOIN Agences a ON a.Id = l.AgenceDepartId " +
            "WHERE r.Id = @id", ("@id", reservationId));
        string? codeAgence = cmdCode.ExecuteScalar() as string;
        if (string.IsNullOrWhiteSpace(codeAgence)) return null;

        // Numéro suivant : on compte les billets déjà émis aujourd'hui pour cette agence.
        DateTime maintenant = DateTime.Now;
        string prefixe = FormaterNumero(maintenant, codeAgence, 0);
        prefixe = prefixe[..^4]; // on enlève le "0000" final
        int rang = (int)Compter(c, "SELECT COUNT(*) FROM Billets WHERE Numero LIKE @p", ("@p", prefixe + "%")) + 1;

        // Si un autre poste prend le même numéro en même temps, MySQL refuse le doublon (colonne UNIQUE) :
        // on essaie alors le numéro suivant, jusqu'à 5 fois.
        Billet? billet = null;
        for (int essai = 0; essai < 5 && billet == null; essai++)
        {
            string numero = FormaterNumero(maintenant, codeAgence, rang + essai);
            try
            {
                Executer(c, "INSERT INTO Billets (ReservationId, Numero, EmisLe, Statut) VALUES (@r, @n, @e, @s)",
                    ("@r", reservationId), ("@n", numero), ("@e", maintenant), ("@s", (int)StatutBillet.Valide));
                billet = new Billet
                {
                    Id = (int)DernierId(c),
                    ReservationId = reservationId,
                    Numero = numero,
                    EmisLe = maintenant,
                    Statut = StatutBillet.Valide
                };
            }
            catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
            {
                // Numéro déjà pris par un autre poste : on passe au suivant.
            }
        }
        if (billet == null) return null;

        _db.Journaliser(c, $"Billet émis : {billet.Numero} (réservation n°{reservationId})");
        return billet;
    }

    // >>> FONCTIONNALITE : RETROUVER UN BILLET PAR RÉSERVATION
    /// <summary>Cherche le billet d'une réservation ; renvoie null s'il n'y en a pas encore.</summary>
    public Billet? TrouverParReservation(int reservationId)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectBillets + "WHERE ReservationId = @rid", ("@rid", reservationId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : RETROUVER UN BILLET PAR SON NUMÉRO
    /// <summary>Cherche un billet par son numéro (utile à l'embarquement) ; renvoie null s'il n'existe pas.</summary>
    public Billet? TrouverParNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;
        using var c = _db.Ouvrir();
        using var cmd = Commande(c, SelectBillets + "WHERE Numero = @num", ("@num", numero.Trim().ToUpperInvariant()));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Lire(r) : null;
    }

    // >>> FONCTIONNALITE : HISTORIQUE DES VENTES entre deux dates
    /// <summary>
    /// Renvoie les réservations payées créées entre deux dates (la journée de fin est comprise),
    /// de la plus récente à la plus ancienne.
    /// </summary>
    public List<Reservation> Ventes(DateTime debut, DateTime fin)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c,
            "SELECT Id, DepartId, ClientId, NumeroSiege, Montant, VendeurId, CreeeLe, Statut FROM Reservations " +
            "WHERE Statut = @payee AND CreeeLe >= @debut AND CreeeLe < @fin ORDER BY CreeeLe DESC",
            ("@payee", (int)StatutReservation.Payee), ("@debut", debut.Date), ("@fin", fin.Date.AddDays(1)));
        using var r = cmd.ExecuteReader();
        var liste = new List<Reservation>();
        while (r.Read()) liste.Add(LireReservation(r));
        return liste;
    }

    // >>> FONCTIONNALITE : HISTORIQUE DÉTAILLÉ DES VENTES
    /// <summary>
    /// Comme Ventes, mais avec le nom du client, le trajet, le vendeur et le numéro de billet,
    /// prêt à être affiché dans un tableau.
    /// </summary>
    public List<VenteDetail> VentesDetaillees(DateTime debut, DateTime fin)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c,
            "SELECT r.Id, r.CreeeLe, cl.Nom, ad.Ville, aa.Ville, r.NumeroSiege, r.Montant, IFNULL(e.Nom,''), IFNULL(b.Numero,'') " +
            "FROM Reservations r " +
            "JOIN Clients cl ON cl.Id = r.ClientId " +
            "JOIN Departs d ON d.Id = r.DepartId " +
            "JOIN Lignes l ON l.Id = d.LigneId " +
            "JOIN Agences ad ON ad.Id = l.AgenceDepartId " +
            "JOIN Agences aa ON aa.Id = l.AgenceArriveeId " +
            "LEFT JOIN Employes e ON e.Id = r.VendeurId " +
            "LEFT JOIN Billets b ON b.ReservationId = r.Id " +
            "WHERE r.Statut = @payee AND r.CreeeLe >= @debut AND r.CreeeLe < @fin ORDER BY r.CreeeLe DESC",
            ("@payee", (int)StatutReservation.Payee), ("@debut", debut.Date), ("@fin", fin.Date.AddDays(1)));
        using var r = cmd.ExecuteReader();
        var liste = new List<VenteDetail>();
        while (r.Read())
            liste.Add(new VenteDetail(
                ReservationId: r.GetInt32(0),
                Date: r.GetDateTime(1),
                Client: r.GetString(2),
                Trajet: $"{r.GetString(3)} → {r.GetString(4)}",
                Siege: r.GetInt32(5),
                Montant: r.GetDecimal(6),
                Vendeur: r.GetString(7),
                NumeroBillet: r.GetString(8)));
        return liste;
    }

    // >>> FONCTIONNALITE : TOTAL DES VENTES
    /// <summary>Renvoie le montant total encaissé (réservations payées) entre deux dates, la journée de fin comprise.</summary>
    public decimal TotalVentes(DateTime debut, DateTime fin)
    {
        using var c = _db.Ouvrir();
        using var cmd = Commande(c,
            "SELECT IFNULL(SUM(Montant), 0) FROM Reservations " +
            "WHERE Statut = @payee AND CreeeLe >= @debut AND CreeeLe < @fin",
            ("@payee", (int)StatutReservation.Payee), ("@debut", debut.Date), ("@fin", fin.Date.AddDays(1)));
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    // ------------------------------------------------------------------
    // Forme du numéro de billet : TG-jjMM-CODEAGENCE-0000 (ex. TG-0712-YDE-0042)
    private static string FormaterNumero(DateTime date, string codeAgence, int rang) =>
        $"TG-{date:ddMM}-{codeAgence.Trim().ToUpperInvariant()}-{rang:0000}";

    // Transforme une ligne du résultat SQL en objet Billet.
    // Ordre des colonnes du SELECT : 0 Id, 1 ReservationId, 2 Numero, 3 EmisLe, 4 Statut
    private static Billet Lire(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            ReservationId = r.GetInt32(1),
            Numero = r.GetString(2),
            EmisLe = r.GetDateTime(3),
            Statut = (StatutBillet)r.GetInt32(4)
        };

    // Transforme une ligne du résultat SQL en objet Reservation.
    // Ordre des colonnes : 0 Id, 1 DepartId, 2 ClientId, 3 NumeroSiege, 4 Montant, 5 VendeurId, 6 CreeeLe, 7 Statut
    private static Reservation LireReservation(MySqlConnector.MySqlDataReader r) =>
        new()
        {
            Id = r.GetInt32(0),
            DepartId = r.GetInt32(1),
            ClientId = r.GetInt32(2),
            NumeroSiege = r.GetInt32(3),
            Montant = r.GetDecimal(4),
            VendeurId = r.IsDBNull(5) ? null : r.GetInt32(5),
            CreeeLe = r.GetDateTime(6),
            Statut = (StatutReservation)r.GetInt32(7)
        };
}

/// <summary>Une vente de l'historique, prête à être affichée (client, trajet, siège, montant, vendeur, billet).</summary>
public record VenteDetail(
    int ReservationId,
    DateTime Date,
    string Client,
    string Trajet,
    int Siege,
    decimal Montant,
    string Vendeur,
    string NumeroBillet);