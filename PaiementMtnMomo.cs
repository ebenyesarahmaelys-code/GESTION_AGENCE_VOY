namespace TransGest.Modeles.Paiements
{
    /// <summary>Paiement via MTN Mobile Money (Cameroun).</summary>
    public class PaiementMtnMomo : PaiementMobile
    {
        public override string CodeOperateur { get { return CodeMtnMomo; } }
        public override string NomOperateur { get { return "MTN MoMo"; } }

        // TODO : remplacer par le barème officiel MTN MoMo (valeur illustrative).
        protected override decimal TauxFrais { get { return 0.01m; } }
    }
}
