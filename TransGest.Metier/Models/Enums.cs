namespace TransGest.Core.Models;

/// <summary>Les rôles des utilisateurs. Un utilisateur peut en avoir plusieurs (ex. chef d'agence + caissier).</summary>
public enum Role
{
    Caissier,
    ChefAgence,
    Controleur,
    Administrateur
}

/// <summary>Classe de voyage : Standard (car 2+2) ou VIP (bus 2+1, sièges larges).</summary>
public enum Classe
{
    Standard,
    Vip
}

/// <summary>État d'un départ.</summary>
public enum StatutDepart
{
    Ouvert,     // en vente
    Cloture,    // plus de vente : manifeste généré
    Parti,      // le contrôleur a appuyé sur GO : le car a quitté la gare (il apparaît sur la carte)
    Arrive      // le chef d'agence a confirmé l'arrivée (appel de la gare d'arrivée)
}

/// <summary>
/// État d'une place POUR UN DÉPART précis (le même siège peut être libre à 8 h et vendu à 10 h :
/// c'est pour ça que le statut est dans PlaceDepart et pas dans Siege).
/// </summary>
public enum StatutPlace
{
    Libre,
    Verrouille, // gardée 15 min pendant le paiement
    Vendu
}

/// <summary>Cycle de vie d'une réservation.</summary>
public enum StatutReservation
{
    EnAttente,  // siège verrouillé, paiement pas encore fait
    Payee,
    Annulee,
    Reportee,
    Expiree     // 15 min passées sans paiement
}

public enum StatutBillet
{
    Valide,
    Utilise,    // le passager est monté (scanné à l'embarquement)
    Annule,
    Reporte
}

public enum MoyenPaiement
{
    Especes,
    OrangeMoney,
    MtnMomo
}

/// <summary>Un paiement peut être un encaissement, un remboursement (annulation) ou une pénalité (report).</summary>
public enum TypePaiement
{
    Encaissement,
    Remboursement,
    Penalite
}

/// <summary>Position d'un siège dans le car.</summary>
public enum PositionSiege
{
    Fenetre,
    Couloir
}

/// <summary>Le parcours d'un colis : enregistré au guichet → en route (GO) → arrivé → retiré par le destinataire.</summary>
public enum StatutColis
{
    Enregistre,
    EnRoute,
    Arrive,
    Retire
}

/// <summary>Une inscription en liste d'attente (départ complet ou jour sans départ).</summary>
public enum StatutAttente
{
    EnAttente,
    PlaceProposee,  // une place est gardée 15 min pour le voyageur
    Servie,         // il a acheté
    Close           // le départ est passé ou la liste a été fermée
}
