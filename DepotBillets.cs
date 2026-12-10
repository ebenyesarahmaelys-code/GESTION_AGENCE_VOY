using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Paiements;
using TransGest.Modeles.Reservations;
using TransGest.Services.Billets;

namespace TransGest.Depots.Billets
{
    /// <summary>
    /// Création de billet avec numéro unique, uniquement après un paiement CONFIRME
    /// et sur une place préalablement réservée (réservation ACTIVE du même client).
    /// </summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotBillets : IRepository<Billet>
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;

        /// <summary>Toujours utilisé avec l'alias "b" : FROM billets b.</summary>
        internal const string ColonnesBillet =
            "b.id, b.numero_unique, b.paiement_id, b.reservation_id, b.client_id, b.depart_id, b.numero_place, " +
            "b.montant, b.statut, b.date_emission, b.date_annulation, b.motif_annulation";

        private const int NombreMaxTentativesNumero = 5;
        private const string IndexNumeroUnique = "uq_billets_numero_unique";
        private const string IndexDepartPlace = "uq_billets_depart_place";
        private const string IndexReservation = "uq_billets_reservation";

        public IEnumerable<Billet> GetAll()
        {
            var liste = new List<Billet>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + ColonnesBillet + " FROM billets b ORDER BY b.date_emission DESC", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(MapperBillet(r));
            }
            return liste;
        }

        public Billet GetById(int id) { return LireUn("b.id = @v", id); }

        public Billet RechercherParNumeroUnique(string numeroUnique)
        {
            return LireUn("b.numero_unique = @v", (numeroUnique ?? string.Empty).Trim().ToUpperInvariant());
        }

        /// <summary>Un billet s'émet via CreerBilletApresPaiement (billet.PaiementId, ReservationId et ClientId requis).</summary>
        public void Add(Billet billet) { CreerBilletApresPaiement(billet); }

        /// <summary>Un billet émis ne se modifie pas ; l'annulation passe par DepotAnnulationsBillets.</summary>
        public void Update(Billet billet)
        {
            throw new NotSupportedException("Un billet émis n'est pas modifiable (voir DepotAnnulationsBillets pour l'annulation).");
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Un billet émis ne peut pas être supprimé : annulez-le (DepotAnnulationsBillets).");
        }

        /// <summary>
        /// Transaction : verrouille paiement et réservation, vérifie (paiement CONFIRME, réservation ACTIVE,
        /// même client), génère un numéro TG-YYYYMMDD-XXXX et l'insère (nouvelle tentative en cas de collision),
        /// puis passe la réservation à CONFIRMEE.
        /// Renseigne billet.Id, NumeroUnique, DepartId, NumeroPlace, Montant et DateEmission.
        /// </summary>
        public Billet CreerBilletApresPaiement(Billet billet)
        {
            if (billet == null) throw new ArgumentNullException("billet");
            if (billet.PaiementId <= 0) throw new ArgumentException("Le paiement du billet est obligatoire.", "billet");
            if (billet.ReservationId <= 0) throw new ArgumentException("La réservation de la place est obligatoire.", "billet");
            if (billet.ClientId <= 0) throw new ArgumentException("Le client du billet est obligatoire.", "billet");

            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1. Paiement : existence + statut + montant + client (verrou FOR UPDATE)
                        string statutPaiement;
                        decimal montantPaye;
                        int clientPayeur;
                        using (var cmd = new MySqlCommand(
                            "SELECT statut, montant, client_id FROM paiements_mobiles WHERE id = @id FOR UPDATE", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", billet.PaiementId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                    throw new InvalidOperationException("Paiement introuvable : impossible d'émettre le billet.");
                                statutPaiement = r.GetString("statut");
                                montantPaye = r.GetDecimal("montant");
                                clientPayeur = r.GetInt32("client_id");
                            }
                        }
                        if (statutPaiement != PaiementMobile.StatutConfirme)
                            throw new InvalidOperationException("Le paiement n'est pas confirmé : billet non émis.");
                        if (clientPayeur != billet.ClientId)
                            throw new InvalidOperationException("Le client du billet ne correspond pas au client qui a payé.");

                        // 2. Réservation : ACTIVE, même client (verrou FOR UPDATE)
                        string statutReservation;
                        int clientReservation;
                        using (var cmd = new MySqlCommand(
                            "SELECT depart_id, numero_place, client_id, statut FROM reservations_places WHERE id = @id FOR UPDATE", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", billet.ReservationId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                    throw new InvalidOperationException("Réservation introuvable : billet non émis.");
                                billet.DepartId = r.GetInt32("depart_id");
                                billet.NumeroPlace = r.GetInt32("numero_place");
                                clientReservation = r.GetInt32("client_id");
                                statutReservation = r.GetString("statut");
                            }
                        }
                        if (statutReservation != ReservationPlace.StatutActive)
                            throw new InvalidOperationException("La réservation n'est plus active (" + statutReservation + ") : billet non émis.");
                        if (clientReservation != billet.ClientId)
                            throw new InvalidOperationException("La place est réservée pour un autre client.");

                        billet.Montant = montantPaye;
                        billet.DateEmission = DateTime.Now;
                        billet.Statut = Billet.StatutValide;

                        // 3. Insertion avec numéro unique (nouvelle tentative sur collision)
                        for (int tentative = 1; tentative <= NombreMaxTentativesNumero; tentative++)
                        {
                            billet.NumeroUnique = GenerateurNumeroBillet.Generer(billet.DateEmission);
                            try
                            {
                                using (var cmd = new MySqlCommand(
                                    "INSERT INTO billets (numero_unique, paiement_id, reservation_id, client_id, depart_id, numero_place, montant, statut, place_active, date_emission) " +
                                    "VALUES (@num, @paiement, @reservation, @client, @depart, @place, @montant, @statut, 1, @date)", cn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@num", billet.NumeroUnique);
                                    cmd.Parameters.AddWithValue("@paiement", billet.PaiementId);
                                    cmd.Parameters.AddWithValue("@reservation", billet.ReservationId);
                                    cmd.Parameters.AddWithValue("@client", billet.ClientId);
                                    cmd.Parameters.AddWithValue("@depart", billet.DepartId);
                                    cmd.Parameters.AddWithValue("@place", billet.NumeroPlace);
                                    cmd.Parameters.AddWithValue("@montant", billet.Montant);
                                    cmd.Parameters.AddWithValue("@statut", Billet.StatutValide);
                                    cmd.Parameters.AddWithValue("@date", billet.DateEmission);
                                    cmd.ExecuteNonQuery();
                                    billet.Id = (int)cmd.LastInsertedId;
                                }
                            }
                            catch (MySqlException ex) when (ex.Number == 1062)
                            {
                                if (ex.Message.Contains(IndexNumeroUnique)) continue; // collision : nouveau numéro
                                if (ex.Message.Contains(IndexDepartPlace))
                                    throw new InvalidOperationException("Cette place est déjà vendue pour ce départ.", ex);
                                if (ex.Message.Contains(IndexReservation))
                                    throw new InvalidOperationException("Un billet a déjà été émis pour cette réservation.", ex);
                                throw new InvalidOperationException("Un billet a déjà été émis pour ce paiement.", ex);
                            }

                            // 4. La réservation devient CONFIRMEE (la place reste occupée)
                            using (var cmd = new MySqlCommand(
                                "UPDATE reservations_places SET statut = @confirmee WHERE id = @id", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@confirmee", ReservationPlace.StatutConfirmee);
                                cmd.Parameters.AddWithValue("@id", billet.ReservationId);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            return billet;
                        }
                        throw new InvalidOperationException("Impossible de générer un numéro de billet unique.");
                    }
                    catch
                    {
                        // Si la connexion est perdue, MySQL annule lui-même la transaction :
                        // on ne laisse pas l'échec du Rollback masquer l'erreur d'origine.
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        // ───── utilitaires ─────
        private Billet LireUn(string condition, object valeur)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + ColonnesBillet + " FROM billets b WHERE " + condition, cn))
            {
                cmd.Parameters.AddWithValue("@v", valeur);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapperBillet(r) : null;
            }
        }

        /// <summary>Réutilisé par DepotHistoriqueVentes.</summary>
        internal static Billet MapperBillet(MySqlDataReader r)
        {
            int colAnnulation = r.GetOrdinal("date_annulation");
            int colMotif = r.GetOrdinal("motif_annulation");
            return new Billet
            {
                Id = r.GetInt32("id"),
                NumeroUnique = r.GetString("numero_unique"),
                PaiementId = r.GetInt32("paiement_id"),
                ReservationId = r.GetInt32("reservation_id"),
                ClientId = r.GetInt32("client_id"),
                DepartId = r.GetInt32("depart_id"),
                NumeroPlace = r.GetInt32("numero_place"),
                Montant = r.GetDecimal("montant"),
                Statut = r.GetString("statut"),
                DateEmission = r.GetDateTime("date_emission"),
                DateAnnulation = r.IsDBNull(colAnnulation) ? (DateTime?)null : r.GetDateTime(colAnnulation),
                MotifAnnulation = r.IsDBNull(colMotif) ? null : r.GetString(colMotif)
            };
        }
    }
}
