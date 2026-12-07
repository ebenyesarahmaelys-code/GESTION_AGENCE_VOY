namespace TransGest.Core.Modeles;

/// <summary>Les rôles des employés. Un employé a un seul rôle.</summary>
public enum Role { Caissier, ChefAgence, Controleur, Administrateur }

/// <summary>Classe de voyage : Standard (car 2+2) ou VIP (bus 2+1).</summary>
public enum Classe { Standard, Vip }

/// <summary>Cycle de vie d'un départ.</summary>
public enum StatutDepart { Ouvert, Cloture, Parti }

/// <summary>Cycle de vie d'une réservation.</summary>
public enum StatutReservation { EnAttente, Payee, Annulee, Reportee }

/// <summary>État d'un billet.</summary>
public enum StatutBillet { Valide, Utilise, Annule }
