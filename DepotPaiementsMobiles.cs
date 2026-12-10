using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Paiements;

namespace TransGest.Depots.Paiements
{
    /// <summary>
    /// Enregistrement et vérification des paiements mobiles en base MySQL.
    /// Un paiement est un enregistrement financier : il ne se supprime pas (Delete non supporté).
    /// </summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotPaiementsMobiles : IRepository<PaiementMobile>
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;

        private const string Colonnes =
            "id, client_id, operateur, numero_telephone, montant, reference_transaction, reference_operateur, statut, date_paiement";

        public IEnumerable<PaiementMobile> GetAll()
        {
            var liste = new List<PaiementMobile>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM paiements_mobiles ORDER BY date_paiement DESC", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(Mapper(r));
            }
            return liste;
        }

        public PaiementMobile GetById(int id)
        {
            return LireUn("SELECT " + Colonnes + " FROM paiements_mobiles WHERE id = @v", id);
        }

        public PaiementMobile RechercherParReference(string referenceTransaction)
        {
            return LireUn("SELECT " + Colonnes + " FROM paiements_mobiles WHERE reference_transaction = @v",
                (referenceTransaction ?? string.Empty).Trim());
        }

        /// <summary>Enregistre le paiement (statut initial EN_ATTENTE) et renseigne paiement.Id.</summary>
        public void Add(PaiementMobile paiement)
        {
            if (paiement == null) throw new ArgumentNullException("paiement");
            if (paiement.ClientId <= 0) throw new ArgumentException("Le client du paiement est obligatoire.", "paiement");
            if (paiement.Montant <= 0) throw new ArgumentException("Le montant doit être supérieur à zéro.", "paiement");
            if (string.IsNullOrWhiteSpace(paiement.NumeroTelephone)) throw new ArgumentException("Le numéro de téléphone est obligatoire.", "paiement");
            if (string.IsNullOrWhiteSpace(paiement.ReferenceTransaction)) throw new ArgumentException("La référence de transaction est obligatoire.", "paiement");
            if (paiement.Statut != PaiementMobile.StatutEnAttente && paiement.Statut != PaiementMobile.StatutConfirme && paiement.Statut != PaiementMobile.StatutEchec)
                throw new ArgumentException("Statut de paiement invalide.", "paiement");

            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "INSERT INTO paiements_mobiles (client_id, operateur, numero_telephone, montant, reference_transaction, reference_operateur, statut, date_paiement) " +
                "VALUES (@client, @op, @tel, @montant, @ref, @refop, @statut, @date)", cn))
            {
                cmd.Parameters.AddWithValue("@client", paiement.ClientId);
                cmd.Parameters.AddWithValue("@op", paiement.CodeOperateur);
                cmd.Parameters.AddWithValue("@tel", paiement.NumeroTelephone);
                cmd.Parameters.AddWithValue("@montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@ref", paiement.ReferenceTransaction);
                cmd.Parameters.AddWithValue("@refop", (object)paiement.ReferenceOperateur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@statut", paiement.Statut);
                cmd.Parameters.AddWithValue("@date", paiement.DatePaiement);
                cn.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("Cette référence de transaction a déjà été enregistrée.", ex);
                }
                paiement.Id = (int)cmd.LastInsertedId;
            }
        }

        /// <summary>Seul le statut est modifiable après enregistrement.</summary>
        public void Update(PaiementMobile paiement)
        {
            if (paiement == null) throw new ArgumentNullException("paiement");
            ChangerStatut(paiement.Id, paiement.Statut, paiement.ReferenceOperateur);
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Un paiement ne peut pas être supprimé (traçabilité financière).");
        }

        public void ConfirmerPaiement(int paiementId) { ChangerStatut(paiementId, PaiementMobile.StatutConfirme, null); }

        /// <summary>Confirme le paiement et enregistre la référence retournée par l'opérateur.</summary>
        public void ConfirmerPaiement(int paiementId, string referenceOperateur)
        {
            ChangerStatut(paiementId, PaiementMobile.StatutConfirme, referenceOperateur);
        }

        public void MarquerPaiementEnEchec(int paiementId) { ChangerStatut(paiementId, PaiementMobile.StatutEchec, null); }

        /// <summary>Vrai si le paiement existe et est CONFIRME.</summary>
        public bool VerifierPaiementConfirme(int paiementId)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM paiements_mobiles WHERE id=@id AND statut=@s", cn))
            {
                cmd.Parameters.AddWithValue("@id", paiementId);
                cmd.Parameters.AddWithValue("@s", PaiementMobile.StatutConfirme);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ───── utilitaires privés ─────

        /// <summary>
        /// Seule transition autorisée : EN_ATTENTE vers CONFIRME ou ECHEC.
        /// Un paiement déjà confirmé (billet possible) ne peut plus passer en échec. Répéter le même statut est sans effet.
        /// </summary>
        private void ChangerStatut(int paiementId, string nouveauStatut, string referenceOperateur)
        {
            if (nouveauStatut != PaiementMobile.StatutConfirme && nouveauStatut != PaiementMobile.StatutEchec)
                throw new ArgumentException("Statut cible invalide : CONFIRME ou ECHEC uniquement.", "nouveauStatut");

            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var cmd = new MySqlCommand(
                    "UPDATE paiements_mobiles SET statut=@s, reference_operateur=COALESCE(@refop, reference_operateur) " +
                    "WHERE id=@id AND statut=@attendu", cn))
                {
                    cmd.Parameters.AddWithValue("@s", nouveauStatut);
                    cmd.Parameters.AddWithValue("@refop", (object)referenceOperateur ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", paiementId);
                    cmd.Parameters.AddWithValue("@attendu", PaiementMobile.StatutEnAttente);
                    if (cmd.ExecuteNonQuery() > 0) return;
                }

                // Aucune ligne modifiée : introuvable, déjà dans ce statut, ou statut final différent.
                string actuel = null;
                using (var cmd = new MySqlCommand("SELECT statut FROM paiements_mobiles WHERE id=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", paiementId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) actuel = r.GetString("statut");
                }
                if (actuel == null)
                    throw new InvalidOperationException("Paiement introuvable (id " + paiementId + ").");
                if (actuel != nouveauStatut)
                    throw new InvalidOperationException("Le paiement est déjà " + actuel + " : son statut ne peut plus changer.");
            }
        }

        private PaiementMobile LireUn(string sql, object valeur)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@v", valeur);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Mapper(r) : null;
            }
        }

        /// <summary>Instancie la bonne sous-classe selon la colonne "operateur".</summary>
        private static PaiementMobile Mapper(MySqlDataReader r)
        {
            string operateur = r.GetString("operateur");
            PaiementMobile p;
            switch (operateur)
            {
                case PaiementMobile.CodeOrangeMoney: p = new PaiementOrangeMoney(); break;
                case PaiementMobile.CodeMtnMomo: p = new PaiementMtnMomo(); break;
                default: throw new InvalidOperationException("Opérateur inconnu en base : " + operateur);
            }
            p.Id = r.GetInt32("id");
            p.ClientId = r.GetInt32("client_id");
            p.NumeroTelephone = r.GetString("numero_telephone");
            p.Montant = r.GetDecimal("montant");
            p.ReferenceTransaction = r.GetString("reference_transaction");
            int colRefOp = r.GetOrdinal("reference_operateur");
            p.ReferenceOperateur = r.IsDBNull(colRefOp) ? null : r.GetString(colRefOp);
            p.Statut = r.GetString("statut");
            p.DatePaiement = r.GetDateTime("date_paiement");
            return p;
        }
    }
}
