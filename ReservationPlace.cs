using System;

namespace TransGest.Modeles.Reservations
{
    /// <summary>
    /// Réservation temporaire d'une place AVANT le paiement.
    /// Cycle de vie : ACTIVE, puis CONFIRMEE (billet émis) ou EXPIREE / LIBEREE.
    /// </summary>
    public class ReservationPlace
    {
        public const string StatutActive = "ACTIVE";
        public const string StatutConfirmee = "CONFIRMEE";
        public const string StatutExpiree = "EXPIREE";
        public const string StatutLiberee = "LIBEREE";

        public int Id { get; set; }
        public int DepartId { get; set; }
        public int NumeroPlace { get; set; }
        public int ClientId { get; set; }
        public string Statut { get; set; } = StatutActive;
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public DateTime DateExpiration { get; set; }

        /// <summary>Vrai si la réservation est ACTIVE et pas encore expirée à l'instant donné.</summary>
        public bool EstValideA(DateTime instant)
        {
            return Statut == StatutActive && DateExpiration > instant;
        }
    }
}
