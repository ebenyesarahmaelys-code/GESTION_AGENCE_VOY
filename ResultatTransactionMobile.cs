namespace TransGest.Modeles.Paiements
{
    /// <summary>Réponse d'une passerelle Mobile Money (paiement ou remboursement).</summary>
    public class ResultatTransactionMobile
    {
        public bool Reussi { get; private set; }
        public string ReferenceOperateur { get; private set; }
        public string Message { get; private set; }

        public static ResultatTransactionMobile Succes(string referenceOperateur)
        {
            return new ResultatTransactionMobile { Reussi = true, ReferenceOperateur = referenceOperateur, Message = "Transaction réussie." };
        }

        public static ResultatTransactionMobile Echec(string message)
        {
            return new ResultatTransactionMobile { Reussi = false, Message = message };
        }
    }
}
