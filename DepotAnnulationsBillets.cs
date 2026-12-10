using System;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Paiements;
using TransGest.Modeles.Reservations;

namespace TransGest.Depots.Billets
{
    /// <summary>
    /// Annulation d'un billet : libère la place et enregistre le remboursement à effectuer,
    /// le tout dans une seule transaction. L'appel à l'opérateur Mobile Money se fait ensuite (services).
    /// </summary>
    public class DepotAnnulationsBillets
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;

        /// <summary>
        /// Annule le billet VALIDE d'un départ non encore passé.
        /// Si montantARembourser est supérieur à zéro, crée un remboursement EN_ATTENTE et le retourne ; sinon retourne null.
        /// </summary>
        public RemboursementMobile AnnulerBillet(string numeroUnique, string motif, DateTime maintenant, decimal montantARembourser)
        {
            if (string.IsNullOrWhiteSpace(numeroUnique)) throw new ArgumentException("Le numéro de billet est obligatoire.", "numeroUnique");
            if (string.IsNullOrWhiteSpace(motif)) throw new ArgumentException("Le motif d'annulation est obligatoire.", "motif");
            if (motif.Trim().Length > 200) throw new ArgumentException("Le motif ne doit pas dépasser 200 caractères.", "motif");
            if (montantARembourser < 0) throw new ArgumentException("Le montant à rembourser ne peut pas être négatif.", "montantARembourser");

            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1. Billet : existence, statut (verrou FOR UPDATE)
                        int billetId, paiementId, reservationId, departId;
                        decimal montantBillet;
                        string statut;
                        using (var cmd = new MySqlCommand(
                            "SELECT id, paiement_id, reservation_id, depart_id, montant, statut FROM billets WHERE numero_unique = @n FOR UPDATE", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@n", numeroUnique.Trim().ToUpperInvariant());
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) throw new InvalidOperationException("Billet introuvable.");
                                billetId = r.GetInt32("id");
                                paiementId = r.GetInt32("paiement_id");
                                reservationId = r.GetInt32("reservation_id");
                                departId = r.GetInt32("depart_id");
                                montantBillet = r.GetDecimal("montant");
                                statut = r.GetString("statut");
                            }
                        }
                        if (statut == Billet.StatutAnnule) throw new InvalidOperationException("Ce billet est déjà annulé.");
                        if (montantARembourser > montantBillet)
                            throw new InvalidOperationException("Le remboursement ne peut pas dépasser le prix du billet.");

                        // 2. Le départ ne doit pas être passé
                        using (var cmd = new MySqlCommand("SELECT date_heure_depart FROM departs WHERE id = @d", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@d", departId);
                            DateTime dateDepart = Convert.ToDateTime(cmd.ExecuteScalar());
                            if (dateDepart <= maintenant)
                                throw new InvalidOperationException("Le départ est déjà passé : annulation impossible.");
                        }

                        // 3. Annule le billet et libère la place
                        using (var cmd = new MySqlCommand(
                            "UPDATE billets SET statut = @annule, place_active = NULL, date_annulation = @now, motif_annulation = @motif WHERE id = @id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@annule", Billet.StatutAnnule);
                            cmd.Parameters.AddWithValue("@now", maintenant);
                            cmd.Parameters.AddWithValue("@motif", motif.Trim());
                            cmd.Parameters.AddWithValue("@id", billetId);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new MySqlCommand(
                            "UPDATE reservations_places SET statut = @liberee, place_active = NULL WHERE id = @id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@liberee", ReservationPlace.StatutLiberee);
                            cmd.Parameters.AddWithValue("@id", reservationId);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Remboursement à effectuer (le cas échéant)
                        RemboursementMobile remboursement = null;
                        if (montantARembourser > 0)
                        {
                            remboursement = new RemboursementMobile
                            {
                                PaiementId = paiementId,
                                BilletId = billetId,
                                Montant = montantARembourser,
                                Motif = "Annulation du billet " + numeroUnique.Trim().ToUpperInvariant(),
                                Statut = RemboursementMobile.StatutEnAttente,
                                DateCreation = maintenant
                            };
                            using (var cmd = new MySqlCommand(
                                "INSERT INTO remboursements_mobiles (paiement_id, billet_id, montant, motif, statut, date_creation) " +
                                "VALUES (@p, @b, @m, @motif, @s, @date)", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@p", paiementId);
                                cmd.Parameters.AddWithValue("@b", billetId);
                                cmd.Parameters.AddWithValue("@m", montantARembourser);
                                cmd.Parameters.AddWithValue("@motif", remboursement.Motif);
                                cmd.Parameters.AddWithValue("@s", RemboursementMobile.StatutEnAttente);
                                cmd.Parameters.AddWithValue("@date", maintenant);
                                cmd.ExecuteNonQuery();
                                remboursement.Id = (int)cmd.LastInsertedId;
                            }
                        }

                        tx.Commit();
                        return remboursement;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }
    }
}
