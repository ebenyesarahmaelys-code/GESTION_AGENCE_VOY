using System;
using System.Collections.Generic;
using TransGest.Modeles.Departs;

namespace TransGest.Services.Departs
{
    /// <summary>Validation d'un départ de bus avant enregistrement.</summary>
    public static class ValidateurDepart
    {
        public const int PlacesMaximum = 100; // TODO : ajuster à la capacité maximale des bus de l'agence

        /// <summary>exigerDateFuture : vrai à la création ; faux pour modifier un départ déjà passé.</summary>
        public static bool Valider(Depart depart, bool exigerDateFuture, out List<string> erreurs)
        {
            erreurs = new List<string>();
            if (depart == null)
            {
                erreurs.Add("Le départ est obligatoire.");
                return false;
            }

            depart.VilleDepart = (depart.VilleDepart ?? string.Empty).Trim();
            depart.VilleArrivee = (depart.VilleArrivee ?? string.Empty).Trim();

            if (depart.VilleDepart.Length == 0) erreurs.Add("La ville de départ est obligatoire.");
            else if (depart.VilleDepart.Length > 80) erreurs.Add("La ville de départ ne doit pas dépasser 80 caractères.");

            if (depart.VilleArrivee.Length == 0) erreurs.Add("La ville d'arrivée est obligatoire.");
            else if (depart.VilleArrivee.Length > 80) erreurs.Add("La ville d'arrivée ne doit pas dépasser 80 caractères.");

            if (depart.VilleDepart.Length > 0 && string.Equals(depart.VilleDepart, depart.VilleArrivee, StringComparison.OrdinalIgnoreCase))
                erreurs.Add("La ville d'arrivée doit être différente de la ville de départ.");

            if (depart.Prix <= 0) erreurs.Add("Le prix doit être supérieur à zéro.");
            else if (depart.Prix != Math.Round(depart.Prix, 0)) erreurs.Add("Le prix doit être un nombre entier de FCFA.");

            if (depart.NombrePlaces < 1 || depart.NombrePlaces > PlacesMaximum)
                erreurs.Add("Le nombre de places doit être compris entre 1 et " + PlacesMaximum + ".");

            if (exigerDateFuture && depart.DateHeureDepart <= DateTime.Now)
                erreurs.Add("La date et l'heure de départ doivent être dans le futur.");

            return erreurs.Count == 0;
        }
    }
}
