using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TransGest.Modeles.Clients;

namespace TransGest.Depots.Clients
{
    /// <summary>CRUD complet des clients + recherche par CNI / Téléphone (MySQL WampServer).</summary>
    // TODO : aligner la signature sur IRepository.cs du dépôt (hypothèse : GetAll/GetById/Add/Update/Delete).
    public class DepotClients : IRepository<Client>
    {
        // TODO : reprendre à l'identique la chaîne de connexion de DepotAgences.cs
        private const string ChaineConnexion = "Server=127.0.0.1;Port=3306;Database=transgest;Uid=root;Pwd=;";

        private const string Colonnes = "id, nom, telephone, numero_cni";

        public IEnumerable<Client> GetAll()
        {
            var clients = new List<Client>();
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("SELECT " + Colonnes + " FROM clients ORDER BY nom", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) clients.Add(Mapper(r));
            }
            return clients;
        }

        public Client GetById(int id)
        {
            return LireUn("SELECT " + Colonnes + " FROM clients WHERE id = @v", id);
        }

        public Client RechercherParCNI(string numeroCni)
        {
            return LireUn("SELECT " + Colonnes + " FROM clients WHERE numero_cni = @v",
                (numeroCni ?? string.Empty).Trim().ToUpperInvariant());
        }

        public Client RechercherParTelephone(string telephone)
        {
            return LireUn("SELECT " + Colonnes + " FROM clients WHERE telephone = @v",
                TransGest.Services.Paiements.ValidateurOperateurMobile.NormaliserTelephone(telephone));
        }

        public void Add(Client client)
        {
            if (client == null) throw new ArgumentNullException("client");
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "INSERT INTO clients (nom, telephone, numero_cni) VALUES (@nom, @tel, @cni)", cn))
            {
                AjouterParametres(cmd, client);
                cn.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("Un client avec ce numéro de CNI existe déjà.", ex);
                }
                client.Id = (int)cmd.LastInsertedId;
            }
        }

        public void Update(Client client)
        {
            if (client == null) throw new ArgumentNullException("client");
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand(
                "UPDATE clients SET nom=@nom, telephone=@tel, numero_cni=@cni WHERE id=@id", cn))
            {
                AjouterParametres(cmd, client);
                cmd.Parameters.AddWithValue("@id", client.Id);
                cn.Open();
                int lignes;
                try { lignes = cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("Ce numéro de CNI appartient déjà à un autre client.", ex);
                }
                // Selon la configuration du connecteur, 0 peut signifier "valeurs identiques" et non "introuvable".
                if (lignes == 0 && GetById(client.Id) == null)
                    throw new InvalidOperationException("Client introuvable (id " + client.Id + ").");
            }
        }

        public void Delete(int id)
        {
            using (var cn = new MySqlConnection(ChaineConnexion))
            using (var cmd = new MySqlCommand("DELETE FROM clients WHERE id = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                int lignes;
                try { lignes = cmd.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    throw new InvalidOperationException("Suppression impossible : ce client a des paiements ou des billets.", ex);
                }
                if (lignes == 0) throw new InvalidOperationException("Client introuvable (id " + id + ").");
            }
        }

        // ───── utilitaires privés ─────
        private Client LireUn(string sql, object valeur)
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

        private static void AjouterParametres(MySqlCommand cmd, Client c)
        {
            cmd.Parameters.AddWithValue("@nom", c.Nom);
            cmd.Parameters.AddWithValue("@tel", c.Telephone);
            cmd.Parameters.AddWithValue("@cni", c.NumeroCNI);
        }

        private static Client Mapper(MySqlDataReader r)
        {
            return new Client
            {
                Id = r.GetInt32("id"),
                Nom = r.GetString("nom"),
                Telephone = r.GetString("telephone"),
                NumeroCNI = r.GetString("numero_cni")
            };
        }
    }
}
