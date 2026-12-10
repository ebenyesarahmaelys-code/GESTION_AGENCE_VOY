namespace TransGest.Modeles.Clients
{
    /// <summary>Entité métier : un client de l'agence de voyage.</summary>
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Telephone { get; set; }   // Format stocké : 9 chiffres (ex: 677123456)
        public string NumeroCNI { get; set; }   // Majuscules, alphanumérique
    }
}
