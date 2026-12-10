using TransGest.Modeles.Paiements;

namespace TransGest.Services.Paiements
{
    /// <summary>Crée la bonne sous-classe de PaiementMobile selon l'opérateur.</summary>
    public static class FabriquePaiementMobile
    {
        /// <summary>Retourne null si le code opérateur est inconnu.</summary>
        public static PaiementMobile Creer(string codeOperateur)
        {
            switch (codeOperateur)
            {
                case PaiementMobile.CodeOrangeMoney: return new PaiementOrangeMoney();
                case PaiementMobile.CodeMtnMomo: return new PaiementMtnMomo();
                default: return null;
            }
        }
    }
}
