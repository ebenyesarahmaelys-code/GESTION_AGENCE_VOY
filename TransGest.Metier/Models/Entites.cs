namespace TransGest.Core.Models;

// ============================================================================
// Les « entités » : une classe = une table de la base de données.
// Elles ne contiennent que des données (pas de logique) : la logique est dans Services.
// PROGRAMMATION ORIENTÉE OBJET (voir aussi Poo.cs) :
//   - HÉRITAGE : toutes les entités héritent de EntiteBase (l'Id) ;
//     Client, Chauffeur et Utilisateur héritent de Personne (Nom, Téléphone).
//   - ENCAPSULATION : les valeurs calculées (TauxRemplissage, Complet…) sont en lecture seule.
// ============================================================================

/// <summary>Une gare de l'agence (Yaoundé Mvan, Douala Bonabéri…).</summary>
public class Agence : EntiteBase
{
    public string Nom { get; set; } = "";
    public string Ville { get; set; } = "";
    /// <summary>Code court utilisé dans les codes bagages et billets : YDE, DLA, BAF.</summary>
    public string Code { get; set; } = "";
}

/// <summary>Une ligne : un trajet régulier entre deux agences, avec ses prix.</summary>
public class Ligne : EntiteBase
{
    public int AgenceDepartId { get; set; }
    public int AgenceArriveeId { get; set; }
    public string Origine { get; set; } = "";       // rempli par jointure (affichage)
    public string Destination { get; set; } = "";
    public string CodeOrigine { get; set; } = "";
    public string CodeDestination { get; set; } = "";
    public int PrixStandard { get; set; }            // en FCFA
    public int PrixVip { get; set; }
    public int DureeMinutes { get; set; }
    public override string ToString() => $"{Origine} → {Destination}";
}

/// <summary>Un car ou un bus. Ses sièges sont fabriqués à partir de Capacite et Classe.</summary>
public class Vehicule : EntiteBase
{
    public string Immatriculation { get; set; } = "";
    public string Modele { get; set; } = "";          // Coaster, Bus VIP…
    public Classe Classe { get; set; }
    public int Capacite { get; set; }
    public int AgenceId { get; set; }
    /// <summary>Nombre de sièges par rangée : 4 (2+2) en Standard, 3 (2+1) en VIP.</summary>
    public int SiegesParRangee => Type.SiegesParRangee;

    /// <summary>POLYMORPHISME : le type de car (CarStandard ou CarVip) décide de la disposition des sièges.</summary>
    public TypeDeCar Type => TypeDeCar.Pour(Classe);
    public override string ToString() => $"{Modele} {Immatriculation} · {Capacite} places";
}

public partial class Chauffeur : Personne
{
    public string NumeroPermis { get; set; } = "";
    public int AgenceId { get; set; }
    public override string ToString() => Nom;
}

/// <summary>Un départ précis : une ligne, une date/heure, un numéro de vague, un véhicule, un chauffeur.</summary>
public class Depart : EntiteBase
{
    public int LigneId { get; set; }
    public int AgenceId { get; set; }
    public int VehiculeId { get; set; }
    public int ChauffeurId { get; set; }
    public DateTime DateHeure { get; set; }
    public int Vague { get; set; }
    public StatutDepart Statut { get; set; }
    public int SeuilAlerte { get; set; } = 90;        // en %

    // Rempli par jointure pour l'affichage
    public Ligne? Ligne { get; set; }
    public Vehicule? Vehicule { get; set; }
    public string NomChauffeur { get; set; } = "";
    public int PlacesOccupees { get; set; }           // vendues + verrouillées
    public int Embarques { get; set; }                // passagers déjà montés (billets « Utilisé »)

    /// <summary>La lettre du voyage dans la journée du poste (A = 1er voyage programmé, B = 2e…).</summary>
    public string Lettre { get; set; } = "";

    /// <summary>Le code d'embarquement d'un passager : lettre du voyage + numéro de siège (ex. A33).</summary>
    public string CodeEmbarquement(int siege) => $"{Lettre}{siege:00}";

    public int Capacite => Vehicule?.Capacite ?? 0;
    public Classe Classe => Vehicule?.Classe ?? Classe.Standard;
    /// <summary>Taux de remplissage : CALCULÉ, jamais stocké (c'est la « jauge »).</summary>
    public int TauxRemplissage => Capacite == 0 ? 0 : PlacesOccupees * 100 / Capacite;
    public bool AlerteSeuil => TauxRemplissage >= SeuilAlerte && PlacesOccupees < Capacite;
    public bool Complet => Capacite > 0 && PlacesOccupees >= Capacite;
}

/// <summary>La place n° X pour un départ donné, avec son état (libre / verrouillée / vendue).</summary>
public class PlaceDepart
{
    public int DepartId { get; set; }
    public int Numero { get; set; }
    public StatutPlace Statut { get; set; }
    public DateTime? VerrouilleeJusqua { get; set; }
    public int? VerrouilleePar { get; set; }          // id de l'utilisateur qui a verrouillé
}

public partial class Client : Personne
{
    public string Cni { get; set; } = "";
    public string Email { get; set; } = "";
}

/// <summary>Une réservation = un achat (un ou plusieurs billets si c'est un groupe).</summary>
public class Reservation : EntiteBase
{
    public int? ClientId { get; set; }
    public int DepartId { get; set; }
    public DateTime Date { get; set; }
    public StatutReservation Statut { get; set; }
    public int Montant { get; set; }
    public string Canal { get; set; } = "Guichet";   // Guichet ou EnLigne
    public int? VendeurId { get; set; }               // le caissier (null si en ligne)
    public string Code { get; set; } = "";            // code de réservation en ligne (ex. K7P2QX), à donner au guichet
    public DateTime? ConfirmeeLe { get; set; }        // en ligne : confirmée au guichet (CNI vérifiée) ; au guichet : tout de suite
}

/// <summary>Un billet = un passager sur un siège.</summary>
public class Billet : EntiteBase
{
    public string Numero { get; set; } = "";          // ex. TG-3011-YD-0814 (aussi dans le QR code)
    public int ReservationId { get; set; }
    public int DepartId { get; set; }
    public int Siege { get; set; }
    public string NomPassager { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Cni { get; set; } = "";
    public Classe Classe { get; set; }
    public int Prix { get; set; }
    public StatutBillet Statut { get; set; }
}

public class Bagage : EntiteBase
{
    public int BilletId { get; set; }
    /// <summary>Code unique lié au siège : YDE-DLA-3011-S14-B1.</summary>
    public string Code { get; set; } = "";
    public double Poids { get; set; }
    public int Frais { get; set; }
}

public class Paiement : EntiteBase
{
    public int ReservationId { get; set; }
    public int Montant { get; set; }
    public MoyenPaiement Moyen { get; set; }
    public TypePaiement Type { get; set; }
    public string Reference { get; set; } = "";
    public DateTime Date { get; set; }
}

/// <summary>Un employé qui se connecte. Ses rôles sont dans une table à part (il peut en avoir plusieurs).</summary>
public partial class Utilisateur : Personne
{
    public string Login { get; set; } = "";
    public string MotDePasseHash { get; set; } = "";
    public string Sel { get; set; } = "";
    public int AgenceId { get; set; }
    public bool Actif { get; set; } = true;
    public List<Role> Roles { get; set; } = new();
    public Agence? Agence { get; set; }

    public bool A(Role role) => Roles.Contains(role);
}

/// <summary>Une ligne du journal d'audit : qui a fait quoi, quand, et pourquoi.</summary>
public class EntreeAudit : EntiteBase
{
    public int UtilisateurId { get; set; }
    public string NomUtilisateur { get; set; } = "";
    public string Action { get; set; } = "";
    public string Motif { get; set; } = "";
    public DateTime Date { get; set; }
}

/// <summary>Les règles tarifaires réglées par l'administrateur.</summary>
public class Parametres
{
    public int DureeVerrouMinutes { get; set; } = 15;
    public int FranchiseBagageKg { get; set; } = 15;
    public int FraisBagageExcedent { get; set; } = 500;
    public int PenaliteReportPourcent { get; set; } = 10;
    public int RemboursementPourcent { get; set; } = 90;   // annulation avant le départ : 90 % remboursés
}
