namespace TransGest.Core.Modeles.Personnes;

/// <summary>
/// HÉRITAGE : classe abstraite, mère de Caissier, ChefAgence, Controleur et Administrateur.
/// POLYMORPHISME : chaque rôle redéfinit Role, EcranAccueil et PeutFaire().
/// </summary>
public abstract class Employe : Personne
{
    public string Login { get; set; } = "";
    public string MotDePasseHash { get; set; } = "";
    public int AgenceId { get; set; }
    public bool Actif { get; set; } = true;

    /// <summary>Le rôle de l'employé (défini par chaque sous-classe).</summary>
    public abstract Role Role { get; }

    /// <summary>Nom de l'écran ouvert après la connexion (défini par chaque sous-classe).</summary>
    public abstract string EcranAccueil { get; }

    /// <summary>Ce que l'employé a le droit de faire. Par défaut : rien. Chaque rôle redéfinit.</summary>
    public virtual bool PeutFaire(string action) => false;

    /// <summary>
    /// Crée le bon objet selon le rôle lu en base (méthode « fabrique »).
    /// On récupère un Employe, mais c'est en réalité un Caissier, un Administrateur...
    /// </summary>
    public static Employe Creer(Role role) => role switch
    {
        Role.Caissier => new Caissier(),
        Role.ChefAgence => new ChefAgence(),
        Role.Controleur => new Controleur(),
        Role.Administrateur => new Administrateur(),
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };

    public override string Libelle => $"{Nom} ({Role})";
}

public class Caissier : Employe
{
    public override Role Role => Role.Caissier;
    public override string EcranAccueil => "Guichet";
    public override bool PeutFaire(string action) => action is "vendre" or "reserver" or "annuler";
}

public class ChefAgence : Employe
{
    public override Role Role => Role.ChefAgence;
    public override string EcranAccueil => "Tableau de bord";
    public override bool PeutFaire(string action) => action is "vendre" or "reserver" or "annuler" or "planifier" or "statistiques";
}

public class Controleur : Employe
{
    public override Role Role => Role.Controleur;
    public override string EcranAccueil => "Embarquement";
    public override bool PeutFaire(string action) => action is "embarquer";
}

public class Administrateur : Employe
{
    public override Role Role => Role.Administrateur;
    public override string EcranAccueil => "Gestion";
    public override bool PeutFaire(string action) => true; // l'administrateur peut tout faire
}
