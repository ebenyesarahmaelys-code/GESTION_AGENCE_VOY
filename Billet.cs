using System;

namespace TransGest.Modeles.Billets
{
    /// <summary>Entité métier : un billet de bus émis après un paiement confirmé et une place réservée.</summary>
    public class Billet
    {
        public const string StatutValide = "VALIDE";
        public const string StatutAnnule = "ANNULE";

        public int Id { get; set; }
        public string NumeroUnique { get; set; }    // Ex: TG-20261208-K7M2
        public int PaiementId { get; set; }         // 1 paiement = 1 billet
        public int ReservationId { get; set; }      // 1 réservation = 1 billet
        public int ClientId { get; set; }
        public int DepartId { get; set; }           // Copié depuis la réservation
        public int NumeroPlace { get; set; }        // Copié depuis la réservation
        public decimal Montant { get; set; }        // Copié depuis le paiement confirmé (hors frais)
        public string Statut { get; set; } = StatutValide;
        public DateTime DateEmission { get; set; } = DateTime.Now;
        public DateTime? DateAnnulation { get; set; }
        public string MotifAnnulation { get; set; }
    }
}
