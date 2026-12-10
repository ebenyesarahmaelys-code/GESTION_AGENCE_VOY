namespace TransGest.Modeles.Paiements
{
    /// <summary>Paiement via Orange Money (Cameroun).</summary>
    public class PaiementOrangeMoney : PaiementMobile
    {
        public override string CodeOperateur { get { return CodeOrangeMoney; } }
        public override string NomOperateur { get { return "Orange Money"; } }

        // TODO : remplacer par le barème officiel Orange Money (valeur illustrative).
        protected override decimal TauxFrais { get { return 0.01m; } }
    }
}
