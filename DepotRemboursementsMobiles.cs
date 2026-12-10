using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Paiements;

namespace TransGest.Depots.Paiements
{
    /// <summary>
    /// Enregistrement et suivi des remboursements Mobile Money.
    /// Cycle : EN_ATTENTE, puis REUSSI ou ECHEC (un ECHEC peut être relancé). Jamais supprimé.
    /// </summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotRemboursementsMobiles : IRepository<RemboursementMobile>
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;
        private const string Colonnes = "id, paiement_id, billet_id, montant, motif, reference_operateur, statut, date_creation";

        public IEnumerable<RemboursementMobile> GetAll()
        {
            return Lister("SELECT " + Colonnes + " FROM remboursements_mobiles ORDER BY date_creation DESC", null);
        }

        public List<RemboursementMobile> ListerParStatut(string statut)
        {
            return Lister("SELECT " + Colonnes + " FROM remboursements_mobiles WHERE statut = @s ORDER BY date_creation", statut);
        }

        public RemboursementMobile GetById(int id)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM remboursements_mobiles WHERE id = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Mapper(r) : null;
            }
        }

        /// <summary>Enregistre un remboursement EN_ATTENTE et renseigne remboursement.Id.</summary>
        public void Add(RemboursementMobile remboursement)
        {
            if (remboursement == null) throw new ArgumentNullException("remboursement");
            if (remboursement.PaiementId <= 0) throw new ArgumentException("Le paiement est obligatoire.", "remboursement");
            if (remboursement.Montant <= 0) throw new ArgumentException("Le montant doit être supérieur à zéro.", "remboursement");
            if (string.IsNullOrWhiteSpace(remboursement.Motif)) throw new ArgumentException("Le motif est obligatoire.", "remboursement");

            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "INSERT INTO remboursements_mobiles (paiement_id, billet_id, montant, motif, statut, date_creation) " +
                "VALUES (@p, @b, @m, @motif, @s, @date)", cn))
            {
                cmd.Parameters.AddWithValue("@p", remboursement.PaiementId);
                cmd.Parameters.AddWithValue("@b", remboursement.BilletId.HasValue ? (object)remboursement.BilletId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@m", remboursement.Montant);
                cmd.Parameters.AddWithValue("@motif", remboursement.Motif);
                cmd.Parameters.AddWithValue("@s", RemboursementMobile.StatutEnAttente);
                cmd.Parameters.AddWithValue("@date", remboursement.DateCreation);
                cn.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("Ce billet a déjà un remboursement.", ex);
                }
                remboursement.Id = (int)cmd.LastInsertedId;
                remboursement.Statut = RemboursementMobile.StatutEnAttente;
            }
        }

        public void Update(RemboursementMobile remboursement)
        {
            throw new NotSupportedException("Utilisez MarquerReussi ou MarquerEchec.");
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Un remboursement ne peut pas être supprimé (traçabilité financière).");
        }

        public void MarquerReussi(int remboursementId, string referenceOperateur)
        {
            ChangerStatut(remboursementId, RemboursementMobile.StatutReussi, referenceOperateur);
        }

        public void MarquerEchec(int remboursementId)
        {
            ChangerStatut(remboursementId, RemboursementMobile.StatutEchec, null);
        }

        private void ChangerStatut(int id, string nouveauStatut, string referenceOperateur)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var cmd = new MySqlCommand(
                    "UPDATE remboursements_mobiles SET statut=@s, reference_operateur=COALESCE(@ref, reference_operateur) " +
                    "WHERE id=@id AND statut <> @reussi", cn))
                {
                    cmd.Parameters.AddWithValue("@s", nouveauStatut);
                    cmd.Parameters.AddWithValue("@ref", (object)referenceOperateur ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@reussi", RemboursementMobile.StatutReussi);
                    if (cmd.ExecuteNonQuery() > 0) return;
                }
            }
            RemboursementMobile actuel = GetById(id);
            if (actuel == null) throw new InvalidOperationException("Remboursement introuvable (id " + id + ").");
            if (actuel.Statut != nouveauStatut)
                throw new InvalidOperationException("Ce remboursement est déjà " + actuel.Statut + " : son statut ne peut plus changer.");
        }

        private List<RemboursementMobile> Lister(string sql, string statut)
        {
            var liste = new List<RemboursementMobile>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(sql, cn))
            {
                if (statut != null) cmd.Parameters.AddWithValue("@s", statut);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(Mapper(r));
            }
            return liste;
        }

        private static RemboursementMobile Mapper(MySqlDataReader r)
        {
            int colBillet = r.GetOrdinal("billet_id");
            int colRef = r.GetOrdinal("reference_operateur");
            return new RemboursementMobile
            {
                Id = r.GetInt32("id"),
                PaiementId = r.GetInt32("paiement_id"),
                BilletId = r.IsDBNull(colBillet) ? (int?)null : r.GetInt32(colBillet),
                Montant = r.GetDecimal("montant"),
                Motif = r.GetString("motif"),
                ReferenceOperateur = r.IsDBNull(colRef) ? null : r.GetString(colRef),
                Statut = r.GetString("statut"),
                DateCreation = r.GetDateTime("date_creation")
            };
        }
    }
}
