namespace TransGest.Core.Models;

// ============================================================================
// PROGRAMMATION ORIENTÉE OBJET : classes abstraites, héritage, polymorphisme, interface.
// ============================================================================

/// <summary>
/// CLASSE ABSTRAITE : tout ce qui est enregistré en base a un identifiant.
/// Agence, Ligne, Vehicule, Depart, Reservation, Billet, Bagage, Paiement… en HÉRITENT.
/// </summary>
public abstract class EntiteBase
{
    public int Id { get; set; }
}

/// <summary>
/// HÉRITAGE : une personne (nom, téléphone). Client, Chauffeur et Utilisateur (employé) en héritent.
/// POLYMORPHISME : chacun redéfinit Qualite.
/// </summary>
public abstract class Personne : EntiteBase
{
    public string Nom { get; set; } = "";
    public string Telephone { get; set; } = "";

    /// <summary>Ce qu'est la personne dans l'agence (redéfini par chaque sous-classe).</summary>
    public abstract string Qualite { get; }

    public string Fiche => $"{Nom} · {Qualite}";
}

public partial class Client { public override string Qualite => "Voyageur"; }
public partial class Chauffeur { public override string Qualite => "Chauffeur"; }
public partial class Utilisateur { public override string Qualite => Roles.Count == 0 ? "Employé" : ProfilRole.Pour(Roles[0]).Nom; }

/// <summary>
/// POLYMORPHISME : le type de car. Le plan des sièges du guichet (bus interactif) demande au type
/// combien de sièges il y a par rangée, sans savoir si c'est un car Standard ou un bus VIP.
/// </summary>
public abstract class TypeDeCar
{
    public abstract Classe Classe { get; }
    public abstract string Nom { get; }
    /// <summary>Sièges par rangée : 4 (2+2) en Standard, 3 (2+1) en VIP.</summary>
    public abstract int SiegesParRangee { get; }
    public virtual string Description => $"{Nom} · {SiegesParRangee / 2 + SiegesParRangee % 2}+{SiegesParRangee / 2} par rangée";

    private static readonly TypeDeCar Standard = new CarStandard();
    private static readonly TypeDeCar Vip = new CarVip();
    public static TypeDeCar Pour(Classe classe) => classe == Classe.Vip ? Vip : Standard;
}

public sealed class CarStandard : TypeDeCar
{
    public override Classe Classe => Classe.Standard;
    public override string Nom => "Car Standard";
    public override int SiegesParRangee => 4;
}

public sealed class CarVip : TypeDeCar
{
    public override Classe Classe => Classe.Vip;
    public override string Nom => "Bus VIP";
    public override int SiegesParRangee => 3;
    public override string Description => base.Description + ", sièges larges";
}

/// <summary>
/// POLYMORPHISME : le moyen de paiement. La vente demande au mode son libellé et la référence
/// à enregistrer, sans savoir si c'est des espèces, Orange Money ou MTN MoMo.
/// </summary>
public abstract class ModePaiement
{
    public abstract MoyenPaiement Moyen { get; }
    public abstract string Libelle { get; }
    public virtual bool EstMobile => false;
    /// <summary>Référence enregistrée avec le paiement (ex. OrangeMoney-00042).</summary>
    public virtual string Reference(int reservationId) => $"{Moyen}-{reservationId:00000}";

    public static ModePaiement Pour(MoyenPaiement moyen) => moyen switch
    {
        MoyenPaiement.OrangeMoney => new PaiementOrangeMoney(),
        MoyenPaiement.MtnMomo => new PaiementMtnMomo(),
        _ => new PaiementEspeces()
    };
}

public sealed class PaiementEspeces : ModePaiement
{
    public override MoyenPaiement Moyen => MoyenPaiement.Especes;
    public override string Libelle => "Espèces";
}

public abstract class PaiementMobile : ModePaiement
{
    public override bool EstMobile => true;
}

public sealed class PaiementOrangeMoney : PaiementMobile
{
    public override MoyenPaiement Moyen => MoyenPaiement.OrangeMoney;
    public override string Libelle => "Orange Money";
}

public sealed class PaiementMtnMomo : PaiementMobile
{
    public override MoyenPaiement Moyen => MoyenPaiement.MtnMomo;
    public override string Libelle => "MTN MoMo";
}

/// <summary>
/// POLYMORPHISME : le profil de chaque rôle (nom affiché, écran d'accueil).
/// </summary>
public abstract class ProfilRole
{
    public abstract Role Role { get; }
    public abstract string Nom { get; }
    public abstract string EcranAccueil { get; }

    public static ProfilRole Pour(Role role) => role switch
    {
        Role.Caissier => new ProfilCaissier(),
        Role.ChefAgence => new ProfilChefAgence(),
        Role.Controleur => new ProfilControleur(),
        _ => new ProfilAdministrateur()
    };
}

public sealed class ProfilCaissier : ProfilRole
{
    public override Role Role => Role.Caissier;
    public override string Nom => "Caissier";
    public override string EcranAccueil => "Guichet";
}

public sealed class ProfilChefAgence : ProfilRole
{
    public override Role Role => Role.ChefAgence;
    public override string Nom => "Chef d'agence";
    public override string EcranAccueil => "Pilotage · Voyages";
}

public sealed class ProfilControleur : ProfilRole
{
    public override Role Role => Role.Controleur;
    public override string Nom => "Contrôleur";
    public override string EcranAccueil => "Embarquement";
}

public sealed class ProfilAdministrateur : ProfilRole
{
    public override Role Role => Role.Administrateur;
    public override string Nom => "Administrateur";
    public override string EcranAccueil => "Gestion";
}

/// <summary>
/// INTERFACE : lecture commune à plusieurs dépôts (agences, cars, chauffeurs…).
/// </summary>
public interface IRepository<T> where T : EntiteBase
{
    List<T> Lister();
    T? Trouver(int id) => Lister().FirstOrDefault(e => e.Id == id);
}
