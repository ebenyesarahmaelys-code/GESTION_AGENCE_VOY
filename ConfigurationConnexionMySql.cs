namespace TransGest.Depots
{
    /// <summary>Chaîne de connexion MySQL (WampServer) partagée par tous les dépôts.</summary>
    public static class ConfigurationConnexionMySql
    {
        // TODO : reprendre à l'identique la chaîne de connexion de DepotAgences.cs
        public const string ChaineConnexion = "Server=127.0.0.1;Port=3306;Database=transgest;Uid=root;Pwd=;";
    }
}
