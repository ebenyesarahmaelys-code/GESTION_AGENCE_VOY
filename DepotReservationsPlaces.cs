using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Reservations;

namespace TransGest.Depots.Reservations
{
    /// <summary>
    /// Réservation temporaire des places avant paiement.
    /// Une place est occupée tant qu'une réservation a place_active = 1 (index UNIQUE en base) ;
    /// le verrou sur la ligne du départ sérialise les réservations d'un même départ.
    /// </summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotReservationsPlaces : IRepository<ReservationPlace>
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;
        private const string Colonnes = "id, depart_id, numero_place, client_id, statut, date_creation, date_expiration";

        public IEnumerable<ReservationPlace> GetAll()
        {
            var liste = new List<ReservationPlace>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM reservations_places ORDER BY date_creation DESC", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(Mapper(r));
            }
            return liste;
        }

        public ReservationPlace GetById(int id)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM reservations_places WHERE id = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Mapper(r) : null;
            }
        }

        /// <summary>
        /// Réserve la place (statut ACTIVE) jusqu'à reservation.DateExpiration et renseigne Id, DateCreation, Statut.
        /// Lève InvalidOperationException si la place est déjà occupée, hors limites, ou si le départ est passé.
        /// </summary>
        public void Add(ReservationPlace reservation)
        {
            if (reservation == null) throw new ArgumentNullException("reservation");
            if (reservation.DepartId <= 0) throw new ArgumentException("Le départ est obligatoire.", "reservation");
            if (reservation.ClientId <= 0) throw new ArgumentException("Le client est obligatoire.", "reservation");
            if (reservation.NumeroPlace <= 0) throw new ArgumentException("Le numéro de place doit être supérieur à zéro.", "reservation");

            DateTime maintenant = DateTime.Now;
            if (reservation.DateExpiration <= maintenant)
                throw new ArgumentException("La date d'expiration doit être dans le futur.", "reservation");

            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1. Verrouille le départ et contrôle place / date
                        int nombrePlaces;
                        DateTime dateDepart;
                        using (var cmd = new MySqlCommand(
                            "SELECT nombre_places, date_heure_depart FROM departs WHERE id = @d FOR UPDATE", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@d", reservation.DepartId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) throw new InvalidOperationException("Départ introuvable.");
                                nombrePlaces = r.GetInt32("nombre_places");
                                dateDepart = r.GetDateTime("date_heure_depart");
                            }
                        }
                        if (reservation.NumeroPlace > nombrePlaces)
                            throw new InvalidOperationException("Cette place n'existe pas : le bus a " + nombrePlaces + " places.");
                        if (dateDepart <= maintenant)
                            throw new InvalidOperationException("Ce départ est déjà passé.");

                        // 2. Libère une éventuelle réservation périmée sur cette place
                        using (var cmd = new MySqlCommand(
                            "UPDATE reservations_places SET statut = @expiree, place_active = NULL " +
                            "WHERE depart_id = @d AND numero_place = @p AND statut = @active AND date_expiration <= @now", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@expiree", ReservationPlace.StatutExpiree);
                            cmd.Parameters.AddWithValue("@active", ReservationPlace.StatutActive);
                            cmd.Parameters.AddWithValue("@d", reservation.DepartId);
                            cmd.Parameters.AddWithValue("@p", reservation.NumeroPlace);
                            cmd.Parameters.AddWithValue("@now", maintenant);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Réserve (l'index UNIQUE refuse une place déjà occupée)
                        try
                        {
                            using (var cmd = new MySqlCommand(
                                "INSERT INTO reservations_places (depart_id, numero_place, client_id, statut, place_active, date_creation, date_expiration) " +
                                "VALUES (@d, @p, @c, @statut, 1, @creation, @expiration)", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@d", reservation.DepartId);
                                cmd.Parameters.AddWithValue("@p", reservation.NumeroPlace);
                                cmd.Parameters.AddWithValue("@c", reservation.ClientId);
                                cmd.Parameters.AddWithValue("@statut", ReservationPlace.StatutActive);
                                cmd.Parameters.AddWithValue("@creation", maintenant);
                                cmd.Parameters.AddWithValue("@expiration", reservation.DateExpiration);
                                cmd.ExecuteNonQuery();
                                reservation.Id = (int)cmd.LastInsertedId;
                            }
                        }
                        catch (MySqlException ex) when (ex.Number == 1062)
                        {
                            throw new InvalidOperationException("Cette place est déjà réservée ou vendue.", ex);
                        }
                        catch (MySqlException ex) when (ex.Number == 1452)
                        {
                            throw new InvalidOperationException("Client introuvable.", ex);
                        }

                        tx.Commit();
                        reservation.Statut = ReservationPlace.StatutActive;
                        reservation.DateCreation = maintenant;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public void Update(ReservationPlace reservation)
        {
            throw new NotSupportedException("Une réservation ne se modifie pas : utilisez Prolonger ou Liberer.");
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Une réservation ne se supprime pas : utilisez Liberer.");
        }

        /// <summary>
        /// Repousse l'expiration d'une réservation ACTIVE non expirée (jamais plus tôt qu'avant).
        /// Vrai si la réservation est valide après l'appel.
        /// </summary>
        public bool Prolonger(int reservationId, DateTime nouvelleExpiration, DateTime maintenant)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var cmd = new MySqlCommand(
                    "UPDATE reservations_places SET date_expiration = GREATEST(date_expiration, @e) " +
                    "WHERE id = @id AND statut = @active AND date_expiration > @now", cn))
                {
                    cmd.Parameters.AddWithValue("@e", nouvelleExpiration);
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    cmd.Parameters.AddWithValue("@active", ReservationPlace.StatutActive);
                    cmd.Parameters.AddWithValue("@now", maintenant);
                    if (cmd.ExecuteNonQuery() > 0) return true;
                }
            }
            // 0 ligne : soit non valide, soit valeur inchangée selon le connecteur
            ReservationPlace r = GetById(reservationId);
            return r != null && r.EstValideA(maintenant);
        }

        /// <summary>Libère une réservation ACTIVE (annulation par le client ou échec de vente). Vrai si elle a été libérée.</summary>
        public bool Liberer(int reservationId)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "UPDATE reservations_places SET statut = @liberee, place_active = NULL WHERE id = @id AND statut = @active", cn))
            {
                cmd.Parameters.AddWithValue("@liberee", ReservationPlace.StatutLiberee);
                cmd.Parameters.AddWithValue("@id", reservationId);
                cmd.Parameters.AddWithValue("@active", ReservationPlace.StatutActive);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Marque comme EXPIREE toutes les réservations ACTIVE périmées. Retourne leur nombre.</summary>
        public int ExpirerReservationsPerimees(DateTime maintenant)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "UPDATE reservations_places SET statut = @expiree, place_active = NULL WHERE statut = @active AND date_expiration <= @now", cn))
            {
                cmd.Parameters.AddWithValue("@expiree", ReservationPlace.StatutExpiree);
                cmd.Parameters.AddWithValue("@active", ReservationPlace.StatutActive);
                cmd.Parameters.AddWithValue("@now", maintenant);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Numéros de places occupées : vendues (CONFIRMEE) ou réservées et non expirées.</summary>
        public List<int> ListerPlacesOccupees(int departId, DateTime maintenant)
        {
            var places = new List<int>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT numero_place FROM reservations_places WHERE depart_id = @d AND place_active = 1 " +
                "AND (statut = @confirmee OR date_expiration > @now) ORDER BY numero_place", cn))
            {
                cmd.Parameters.AddWithValue("@d", departId);
                cmd.Parameters.AddWithValue("@confirmee", ReservationPlace.StatutConfirmee);
                cmd.Parameters.AddWithValue("@now", maintenant);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) places.Add(r.GetInt32("numero_place"));
            }
            return places;
        }

        private static ReservationPlace Mapper(MySqlDataReader r)
        {
            return new ReservationPlace
            {
                Id = r.GetInt32("id"),
                DepartId = r.GetInt32("depart_id"),
                NumeroPlace = r.GetInt32("numero_place"),
                ClientId = r.GetInt32("client_id"),
                Statut = r.GetString("statut"),
                DateCreation = r.GetDateTime("date_creation"),
                DateExpiration = r.GetDateTime("date_expiration")
            };
        }
    }
}
