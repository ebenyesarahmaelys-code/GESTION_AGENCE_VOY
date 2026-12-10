using System.Collections.Generic;
using System.Text.RegularExpressions;
using TransGest.Modeles.Clients;
using TransGest.Services.Paiements;

namespace TransGest.Services.Clients
{
    /// <summary>Validation des champs obligatoires et des formats CNI / Téléphone.</summary>
    public static class ValidateurClient
    {
        // TODO : ajuster si le format de CNI de l'agence est plus strict.
        private static readonly Regex RegexCni = new Regex(@"^[A-Z0-9]{8,12}$", RegexOptions.Compiled);

        /// <summary>Nettoie les champs (espaces, majuscules, téléphone sur 9 chiffres). À appeler avant Valider.</summary>
        public static void Normaliser(Client client)
        {
            if (client == null) return;
            client.Nom = (client.Nom ?? string.Empty).Trim();
            client.Telephone = ValidateurOperateurMobile.NormaliserTelephone(client.Telephone);
            client.NumeroCNI = (client.NumeroCNI ?? string.Empty).Trim().ToUpperInvariant();
        }

        public static bool Valider(Client client, out List<string> erreurs)
        {
            erreurs = new List<string>();
            if (client == null)
            {
                erreurs.Add("Le client est obligatoire.");
                return false;
            }

            Normaliser(client);

            if (client.Nom.Length == 0) erreurs.Add("Le nom est obligatoire.");
            else if (client.Nom.Length < 2) erreurs.Add("Le nom doit contenir au moins 2 caractères.");
            else if (client.Nom.Length > 150) erreurs.Add("Le nom ne doit pas dépasser 150 caractères.");

            if (client.Telephone.Length == 0) erreurs.Add("Le téléphone est obligatoire.");
            else if (!ValidateurOperateurMobile.EstTelephoneMobileCamerounais(client.Telephone))
                erreurs.Add("Téléphone invalide : 9 chiffres commençant par 6 (ex: 677 12 34 56).");

            if (client.NumeroCNI.Length == 0) erreurs.Add("Le numéro de CNI est obligatoire.");
            else if (!RegexCni.IsMatch(client.NumeroCNI))
                erreurs.Add("Numéro de CNI invalide : 8 à 12 lettres/chiffres.");

            return erreurs.Count == 0;
        }
    }
}
