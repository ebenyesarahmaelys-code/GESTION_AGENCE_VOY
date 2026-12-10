using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Departs;

namespace TransGest.Depots.Departs
{
    /// <summary>CRUD des départs de bus (MySQL WampServer).</summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt.
    public class DepotDeparts : IRepository<Depart>
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;
        private const string Colonnes = "id, ville_depart, ville_arrivee, date_heure_depart, prix, nombre_places";

        public IEnumerable<Depart> GetAll()
        {
            return Lister("SELECT " + Colonnes + " FROM departs ORDER BY date_heure_depart", null);
        }

        /// <summary>Départs dont l'heure n'est pas encore passée (ceux que l'on peut encore vendre).</summary>
        public List<Depart> ListerDepartsAVenir(DateTime maintenant)
        {
            return Lister("SELECT " + Colonnes + " FROM departs WHERE date_heure_depart > @now ORDER BY date_heure_depart", maintenant);
        }

        public Depart GetById(int id)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM departs WHERE id = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Mapper(r) : null;
            }
        }

        public void Add(Depart depart)
        {
            if (depart == null) throw new ArgumentNullException("depart");
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "INSERT INTO departs (ville_depart, ville_arrivee, date_heure_depart, prix, nombre_places) " +
                "VALUES (@vd, @va, @date, @prix, @places)", cn))
            {
                AjouterParametres(cmd, depart);
                cn.Open();
                cmd.ExecuteNonQuery();
                depart.Id = (int)cmd.LastInsertedId;
            }
        }

        public void Update(Depart depart)
        {
            if (depart == null) throw new ArgumentNullException("depart");
            using (var cn = new MySqlConnection(ChaineConnexion))
            {
                cn.Open();

                // On ne peut pas supprimer des places déjà occupées (réservées ou vendues).
                using (var cmd = new MySqlCommand(
                    "SELECT COALESCE(MAX(numero_place), 0) FROM reservations_places WHERE depart_id = @id AND place_active = 1", cn))
                {
                    cmd.Parameters.AddWithValue("@id", depart.Id);
                    int placeMax = Convert.ToInt32(cmd.ExecuteScalar());
                    if (placeMax > depart.NombrePlaces)
                        throw new InvalidOperationException("Impossible de descendre à " + depart.NombrePlaces +
                            " places : la place " + placeMax + " est déjà occupée.");
                }

                using (var cmd = new MySqlCommand(
                    "UPDATE departs SET ville_depart=@vd, ville_arrivee=@va, date_heure_depart=@date, prix=@prix, nombre_places=@places WHERE id=@id", cn))
                {
                    AjouterParametres(cmd, depart);
                    cmd.Parameters.AddWithValue("@id", depart.Id);
                    int lignes = cmd.ExecuteNonQuery();
                    if (lignes == 0 && GetById(depart.Id) == null)
                        throw new InvalidOperationException("Départ introuvable (id " + depart.Id + ").");
                }
            }
        }

        public void Delete(int id)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("DELETE FROM departs WHERE id = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                int lignes;
                try { lignes = cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    throw new InvalidOperationException("Suppression impossible : ce départ a des réservations ou des billets.", ex);
                }
                if (lignes == 0) throw new InvalidOperationException("Départ introuvable (id " + id + ").");
            }
        }

        // ───── utilitaires privés ─────
        private List<Depart> Lister(string sql, object parametreNow)
        {
            var liste = new List<Depart>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(sql, cn))
            {
                if (parametreNow != null) cmd.Parameters.AddWithValue("@now", parametreNow);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) liste.Add(Mapper(r));
            }
            return liste;
        }

        private static void AjouterParametres(MySqlCommand cmd, Depart d)
        {
            cmd.Parameters.AddWithValue("@vd", d.VilleDepart);
            cmd.Parameters.AddWithValue("@va", d.VilleArrivee);
            cmd.Parameters.AddWithValue("@date", d.DateHeureDepart);
            cmd.Parameters.AddWithValue("@prix", d.Prix);
            cmd.Parameters.AddWithValue("@places", d.NombrePlaces);
        }

        private static Depart Mapper(MySqlDataReader r)
        {
            return new Depart
            {
                Id = r.GetInt32("id"),
                VilleDepart = r.GetString("ville_depart"),
                VilleArrivee = r.GetString("ville_arrivee"),
                DateHeureDepart = r.GetDateTime("date_heure_depart"),
                Prix = r.GetDecimal("prix"),
                NombrePlaces = r.GetInt32("nombre_places")
            };
        }
    }
}
