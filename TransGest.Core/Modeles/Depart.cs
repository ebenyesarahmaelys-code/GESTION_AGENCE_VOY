namespace TransGest.Core.Modeles;

/// <summary>Un voyage précis : une ligne, une date et heure, un car et un chauffeur.</summary>
public class Depart : EntiteBase
{
    public int LigneId { get; set; }
    public int VehiculeId { get; set; }
    public int ChauffeurId { get; set; }
    public DateTime DateHeure { get; set; }
    public StatutDepart Statut { get; set; } = StatutDepart.Ouvert;
    public string Trajet { get; set; } = "";        // rempli à la lecture (affichage)

    public bool EnVente => Statut == StatutDepart.Ouvert && DateHeure > DateTime.Now;

    public override string Libelle => $"{DateHeure:dd/MM HH:mm} · {Trajet}";
}
