namespace TransGest.Services.Billets
{
    /// <summary>Issue d'une annulation de billet.</summary>
    public class ResultatAnnulationBillet
    {
        public bool Reussi { get; private set; }
        public string Message { get; private set; }
        public decimal MontantRembourse { get; private set; }

        /// <summary>Vrai si l'annulation est faite mais que le remboursement mobile reste à reprendre.</summary>
        public bool RemboursementEnAttente { get; private set; }

        public static ResultatAnnulationBillet Succes(string message, decimal montantRembourse, bool remboursementEnAttente)
        {
            return new ResultatAnnulationBillet
            {
                Reussi = true,
                Message = message,
                MontantRembourse = montantRembourse,
                RemboursementEnAttente = remboursementEnAttente
            };
        }

        public static ResultatAnnulationBillet Echec(string message)
        {
            return new ResultatAnnulationBillet { Reussi = false, Message = message };
        }
    }
}
