using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Paiements;
using TransGest.Services.Billets;

namespace TransGest.Depots.Billets
{
    /// <summary>Création de billet avec numéro unique, uniquement après un paiement CONFIRME.</summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotBillets : IRepository<Billet>
    {
        // TODO : reprendre à l'identique la chaîne de connexion de DepotAgences.cs
        private const string ChaineConnexion = "Server=127.0.0.1;Port=3306;Database=transgest;Uid=root;Pwd=;";

        internal const string ColonnesBillet =
            "id, numero_unique, paiement_id, client_id, depart_id, numero_place, montant, date_emission";

        private const int NombreMaxTentativesNumero = 5;
        private const string IndexNumeroUnique = "uq_billets_numero_unique";
        private const string IndexDepartPlace = "uq_billets_depart_place";

        public IEnumerable<Billet> GetAll()
        {
            var liste = new List<Billet>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + ColonnesBillet + " FROM billets ORDER BY date_emission DESC", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(MapperBillet(r));
            }
            return liste;
        }

        public Billet GetById(int id) { return LireUn("id = @v", id); }

        public Billet RechercherParNumeroUnique(string numeroUnique)
        {
            return LireUn("numero_unique = @v", (numeroUnique ?? string.Empty).Trim().ToUpperInvariant());
        }

        public void Add(Billet billet) { CreerBilletApresPaiement(billet); }

        /// <summary>Un billet ne se modifie pas : annuler/rééditer passe par une règle métier dédiée.</summary>
        public void Update(Billet billet)
        {
            throw new NotSupportedException("Un billet émis n'est pas modifiable.");
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Un billet émis ne peut pas être supprimé (traçabilité).");
        }

        /// <summary>
        /// Transaction : verrouille le paiement, vérifie qu'il est CONFIRME, génère un numéro
        /// TG-YYYYMMDD-XXXX et l'insère (régénération automatique en cas de collision).
        /// Renseigne billet.Id, billet.NumeroUnique et billet.Montant.
        /// </summary>
        public Billet CreerBilletApresPaiement(Billet billet)
        {
            if (billet == null) throw new ArgumentNullException("billet");
            if (billet.PaiementId <= 0) throw new ArgumentException("Le paiement du billet est obligatoire.", "billet");
            if (billet.ClientId <= 0) throw new ArgumentException("Le client du billet est obligatoire.", "billet");
            if (billet.DepartId <= 0) throw new ArgumentException("Le départ du billet est obligatoire.", "billet");
            if (billet.NumeroPlace <= 0) throw new ArgumentException("Le numéro de place doit être supérieur à zéro.", "billet");

            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        // 1. Paiement : existence + statut + montant (verrou FOR UPDATE)
                        string statut;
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
                                statut = r.GetString("statut");
                                montantPaye = r.GetDecimal("montant");
                                clientPayeur = r.GetInt32("client_id");
                            }
                        }
                        if (statut != PaiementMobile.StatutConfirme)
                            throw new InvalidOperationException("Le paiement n'est pas confirmé : billet non émis.");

                        if (clientPayeur != billet.ClientId)
                            throw new InvalidOperationException("Le client du billet ne correspond pas au client qui a payé.");

                        billet.Montant = montantPaye;
                        billet.DateEmission = DateTime.Now;

                        // 2. Insertion avec numéro unique (retry sur collision)
                        for (int tentative = 1; tentative <= NombreMaxTentativesNumero; tentative++)
                        {
                            billet.NumeroUnique = GenerateurNumeroBillet.Generer(billet.DateEmission);
                            try
                            {
                                using (var cmd = new MySqlCommand(
                                    "INSERT INTO billets (numero_unique, paiement_id, client_id, depart_id, numero_place, montant, date_emission) " +
                                    "VALUES (@num, @paiement, @client, @depart, @place, @montant, @date)", cn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@num", billet.NumeroUnique);
                                    cmd.Parameters.AddWithValue("@paiement", billet.PaiementId);
                                    cmd.Parameters.AddWithValue("@client", billet.ClientId);
                                    cmd.Parameters.AddWithValue("@depart", billet.DepartId);
                                    cmd.Parameters.AddWithValue("@place", billet.NumeroPlace);
                                    cmd.Parameters.AddWithValue("@montant", billet.Montant);
                                    cmd.Parameters.AddWithValue("@date", billet.DateEmission);
                                    cmd.ExecuteNonQuery();
                                    billet.Id = (int)cmd.LastInsertedId;
                                }
                                tx.Commit();
                                return billet;
                            }
                            catch (MySqlException ex) when (ex.Number == 1062)
                            {
                                if (ex.Message.Contains(IndexNumeroUnique)) continue; // collision : nouveau numéro
                                if (ex.Message.Contains(IndexDepartPlace))
                                    throw new InvalidOperationException("Cette place est déjà vendue pour ce départ.", ex);
                                throw new InvalidOperationException("Un billet a déjà été émis pour ce paiement.", ex);
                            }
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
            using (var cmd = new MySqlCommand("SELECT " + ColonnesBillet + " FROM billets WHERE " + condition, cn))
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
            return new Billet
            {
                Id = r.GetInt32("id"),
                NumeroUnique = r.GetString("numero_unique"),
                PaiementId = r.GetInt32("paiement_id"),
                ClientId = r.GetInt32("client_id"),
                DepartId = r.GetInt32("depart_id"),
                NumeroPlace = r.GetInt32("numero_place"),
                Montant = r.GetDecimal("montant"),
                DateEmission = r.GetDateTime("date_emission")
            };
        }
    }
}
