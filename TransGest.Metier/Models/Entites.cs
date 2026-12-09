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
    /// <summary>Distance en km (sert au kilométrage des cars). 0 = pas renseignée : on l'estime d'après la durée.</summary>
    public int DistanceKm { get; set; }
    public int DistanceOuEstimation => DistanceKm > 0 ? DistanceKm : DureeMinutes * 70 / 60;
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

    // >>> FONCTIONNALITE : PAPIERS ET ENTRETIEN DU CAR
    public DateTime? FinVisite { get; set; }       // fin de validité de la visite technique
    public DateTime? FinAssurance { get; set; }
    public int Kilometrage { get; set; }            // augmente tout seul à chaque arrivée (distance de la ligne)
    public int KmDerniereVidange { get; set; }
    public int KmDepuisVidange => Math.Max(0, Kilometrage - KmDerniereVidange);
    public string FinVisiteTexte => FinVisite?.ToString("dd/MM/yyyy") ?? "—";
    public string FinAssuranceTexte => FinAssurance?.ToString("dd/MM/yyyy") ?? "—";
    /// <summary>« En règle », « Visite expirée », « Assurance expirée » (affiché dans les listes).</summary>
    public string EtatPapiers =>
        FinVisite is DateTime v && v.Date < DateTime.Today ? "Visite expirée"
        : FinAssurance is DateTime a && a.Date < DateTime.Today ? "Assurance expirée"
        : FinVisite == null || FinAssurance == null ? "À renseigner" : "En règle";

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
    /// <summary>Date d'expiration du permis de conduire (catégorie D obligatoire pour un car).</summary>
    public DateTime? FinPermis { get; set; }
    public string FinPermisTexte => FinPermis?.ToString("dd/MM/yyyy") ?? "—";
    public string EtatPermis => FinPermis is DateTime p && p.Date < DateTime.Today ? "Permis expiré" : FinPermis == null ? "À renseigner" : "En règle";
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
    public DateTime? ParLe { get; set; }              // heure du GO (le car a quitté la gare)
    public DateTime? ArriveLe { get; set; }           // heure où le chef a confirmé l'arrivée
    public bool EnRoute => Statut == StatutDepart.Parti;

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

    // >>> FONCTIONNALITE : FIDÉLITÉ (réglée par l'administrateur)
    public int FidelitePointsParVoyage { get; set; } = 5;
    public int FidelitePalierReduction { get; set; } = 20;   // points pour avoir la réduction
    public int FidelitePourcentReduction { get; set; } = 50;
    public int FidelitePalierGratuit { get; set; } = 40;     // points pour le voyage gratuit (puis on repart à 0)

    // >>> FONCTIONNALITE : COLIS (tarif)
    public int ColisForfait { get; set; } = 1500;            // jusqu'à 5 kg
    public int ColisPrixKg { get; set; } = 200;              // par kg au-delà de 5 kg
}

/// <summary>Un colis envoyé par la gare : il voyage dans la soute d'un car.</summary>
public class Colis : EntiteBase
{
    public string Code { get; set; } = "";                // ex. COL-4821 (sur l'étiquette et dans les e-mails)
    public int DepartId { get; set; }
    public string ExpediteurNom { get; set; } = "";
    public string ExpediteurTelephone { get; set; } = "";
    public string ExpediteurEmail { get; set; } = "";
    public string ExpediteurCni { get; set; } = "";
    public string DestinataireNom { get; set; } = "";
    public string DestinataireTelephone { get; set; } = "";
    public string DestinataireEmail { get; set; } = "";
    public string Contenu { get; set; } = "";
    public double Poids { get; set; }
    public int Valeur { get; set; }
    public bool Fragile { get; set; }
    public int Prix { get; set; }
    public MoyenPaiement Moyen { get; set; }
    public StatutColis Statut { get; set; }
    public bool Charge { get; set; }                      // coché par le contrôleur : il est dans la soute
    public DateTime CreeLe { get; set; }
    public DateTime? ArriveLe { get; set; }
    public DateTime? RetireLe { get; set; }
    // Rempli par jointure (affichage)
    public string Trajet { get; set; } = "";
    public DateTime DateDepart { get; set; }
    public string Destination { get; set; } = "";
}
