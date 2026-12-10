using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Paiements;

namespace TransGest.Depots.Billets
{
    /// <summary>
    /// Consultation des ventes (lecture seule) et calcul du chiffre d'affaires.
    /// La période porte sur la date d'ÉMISSION du billet ; les bornes de dates sont inclusives.
    /// Chiffre d'affaires NET = prix des billets émis moins les remboursements REUSSI liés à ces billets.
    /// </summary>
    public class DepotHistoriqueVentes
    {
        private const string ChaineConnexion = ConfigurationConnexionMySql.ChaineConnexion;

        private const string JointureRemboursements =
            " LEFT JOIN remboursements_mobiles r ON r.billet_id = b.id AND r.statut = @reussi ";

        private const string ConditionPeriode = " b.date_emission >= @debut AND b.date_emission < @finExclue ";

        /// <summary>Tous les billets émis sur la période (VALIDE et ANNULE), du plus récent au plus ancien.</summary>
        public List<Billet> ListerVentes(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            var ventes = new List<Billet>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT " + DepotBillets.ColonnesBillet + " FROM billets b WHERE" + ConditionPeriode + "ORDER BY b.date_emission DESC", cn))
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
                "SELECT " + DepotBillets.ColonnesBillet + " FROM billets b WHERE b.client_id = @id ORDER BY b.date_emission DESC", cn))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ventes.Add(DepotBillets.MapperBillet(r));
            }
            return ventes;
        }

        /// <summary>Chiffre d'affaires net de la période (billets émis moins remboursements réussis).</summary>
        public decimal CalculerChiffreAffaires(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(b.montant - COALESCE(r.montant, 0)), 0) FROM billets b" + JointureRemboursements +
                "WHERE" + ConditionPeriode, cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        /// <summary>Total des remboursements réussis liés aux billets émis sur la période.</summary>
        public decimal CalculerMontantRembourse(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(r.montant), 0) FROM billets b" + JointureRemboursements.Replace("LEFT JOIN", "INNER JOIN") +
                "WHERE" + ConditionPeriode, cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public int CompterBilletsVendus(DateTime debut, DateTime fin)
        {
            return Compter(debut, fin, Billet.StatutValide);
        }

        public int CompterBilletsAnnules(DateTime debut, DateTime fin)
        {
            return Compter(debut, fin, Billet.StatutAnnule);
        }

        /// <summary>Chiffre d'affaires net jour par jour (clé = date d'émission sans heure).</summary>
        public Dictionary<DateTime, decimal> CalculerChiffreAffairesParJour(DateTime debut, DateTime fin)
        {
            VerifierPeriode(debut, fin);
            var resultat = new Dictionary<DateTime, decimal>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT DATE(b.date_emission) AS jour, SUM(b.montant - COALESCE(r.montant, 0)) AS total FROM billets b" +
                JointureRemboursements + "WHERE" + ConditionPeriode + "GROUP BY DATE(b.date_emission) ORDER BY jour", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        resultat[r.GetDateTime("jour").Date] = r.GetDecimal("total");
            }
            return resultat;
        }

        private int Compter(DateTime debut, DateTime fin, string statut)
        {
            VerifierPeriode(debut, fin);
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM billets b WHERE" + ConditionPeriode + "AND b.statut = @statut", cn))
            {
                AjouterPeriode(cmd, debut, fin);
                cmd.Parameters.AddWithValue("@statut", statut);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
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
            cmd.Parameters.AddWithValue("@reussi", RemboursementMobile.StatutReussi);
        }
    }
}
