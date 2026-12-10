using TransGest.Modeles.Billets;

namespace TransGest.Services.Billets
{
    /// <summary>Issue d'une vente de billet (succès + billet, ou échec + message à afficher).</summary>
    public class ResultatVenteBillet
    {
        public bool Reussi { get; private set; }
        public string Message { get; private set; }
        public Billet Billet { get; private set; }

        public static ResultatVenteBillet Succes(Billet billet)
        {
            return new ResultatVenteBillet { Reussi = true, Billet = billet, Message = "Billet émis : " + billet.NumeroUnique };
        }

        public static ResultatVenteBillet Echec(string message)
        {
            return new ResultatVenteBillet { Reussi = false, Message = message };
        }
    }
}
