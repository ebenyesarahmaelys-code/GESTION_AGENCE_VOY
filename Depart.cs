using System;

namespace TransGest.Modeles.Departs
{
    /// <summary>Entité métier : un départ de bus (trajet, date/heure, prix, nombre de places).</summary>
    public class Depart
    {
        public int Id { get; set; }
        public string VilleDepart { get; set; }
        public string VilleArrivee { get; set; }
        public DateTime DateHeureDepart { get; set; }
        public decimal Prix { get; set; }           // FCFA
        public int NombrePlaces { get; set; }

        public override string ToString()
        {
            return VilleDepart + " > " + VilleArrivee + " - " + DateHeureDepart.ToString("dd/MM/yyyy HH:mm")
                + " - " + Prix.ToString("N0") + " FCFA";
        }
    }
}
