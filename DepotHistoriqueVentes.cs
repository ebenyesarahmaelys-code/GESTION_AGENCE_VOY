using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Billets;

namespace TransGest.Depots.Billets
{
    /// <summary>
    /// Consultation des ventes (lecture seule) et calcul du chiffre d'affaires.
    /// Un billet n'existant qu'après paiement confirmé, la table billets = les ventes réelles.
    /// Les bornes de dates sont inclusives (fin = jusqu'à 23:59:59 du jour donné).
    /// </summary>
    public class DepotHistoriqueVentes
    {
        // TODO : reprendre à l'identique la chaîne de connexion de DepotAgences.cs
        private const string ChaineConnexion = "Server=127.0.0.1;Port=3306;Database=transgest;Uid=root;Pwd=;";

        public List<Billet> ListerVentes(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            var ventes = new List<Billet>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT " + DepotBillets.ColonnesBillet + " FROM billets " +
                "WHERE date_emission >= @debut AND date_emission < @finExclue ORDER BY date_emission DESC", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ventes.Add(DepotBillets.MapperBillet(r));
            }
            return ventes;
        }

        public List<Billet> ListerVentesParClient(int clientId)
        {
            var ventes = new List<Billet>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT " + DepotBillets.ColonnesBillet + " FROM billets WHERE client_id = @id ORDER BY date_emission DESC", cn))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ventes.Add(DepotBillets.MapperBillet(r));
            }
            return ventes;
        }

        public decimal CalculerChiffreAffaires(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(montant), 0) FROM billets WHERE date_emission >= @debut AND date_emission < @finExclue", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public int CompterBilletsVendus(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM billets WHERE date_emission >= @debut AND date_emission < @finExclue", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Chiffre d'affaires jour par jour (clé = date sans heure).</summary>
        public Dictionary<DateTime, decimal> CalculerChiffreAffairesParJour(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            var resultat = new Dictionary<DateTime, decimal>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT DATE(date_emission) AS jour, SUM(montant) AS total FROM billets " +
                "WHERE date_emission >= @debut AND date_emission < @finExclue GROUP BY DATE(date_emission) ORDER BY jour", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        resultat[r.GetDateTime("jour").Date] = r.GetDecimal("total");
            }
            return resultat;
        }

        private static void VerifierPeriode(DateTime debut, DateTime fin)
        {
            if (fin.Date < debut.Date)
                throw new ArgumentException("La date de fin ne peut pas précéder la date de début.");
        }

        private static void AjouterPeriode(MySqlCommand cmd, DateTime debut, DateTime fin)
        {
            cmd.Parameters.AddWithValue("@debut", debut.Date);
            cmd.Parameters.AddWithValue("@finExclue", fin.Date.AddDays(1));
        }
    }
}
