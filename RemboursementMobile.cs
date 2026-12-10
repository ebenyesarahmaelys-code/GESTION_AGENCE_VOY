using System;

namespace TransGest.Modeles.Paiements
{
    /// <summary>
    /// Remboursement d'un paiement mobile : annulation de billet (BilletId renseigné)
    /// ou remboursement automatique quand le billet n'a pas pu être émis (BilletId null).
    /// </summary>
    public class RemboursementMobile
    {
        public const string StatutEnAttente = "EN_ATTENTE";
        public const string StatutReussi = "REUSSI";
        public const string StatutEchec = "ECHEC";

        public int Id { get; set; }
        public int PaiementId { get; set; }
        public int? BilletId { get; set; }
        public decimal Montant { get; set; }
        public string Motif { get; set; }
        public string ReferenceOperateur { get; set; }
        public string Statut { get; set; } = StatutEnAttente;
        public DateTime DateCreation { get; set; } = DateTime.Now;
    }
}
