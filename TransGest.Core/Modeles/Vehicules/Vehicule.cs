namespace TransGest.Core.Modeles.Vehicules;

/// <summary>
/// HÉRITAGE : classe abstraite, mère de BusStandard et BusVip.
/// POLYMORPHISME : chaque type de bus redéfinit sa classe, ses sièges par rangée et son coefficient de prix.
/// </summary>
public abstract class Vehicule : EntiteBase
{
    private int _capacite;

    public string Immatriculation { get; set; } = "";
    public string Modele { get; set; } = "";
    public int AgenceId { get; set; }

    /// <summary>ENCAPSULATION : un bus de ligne a entre 30 et 90 places.</summary>
    public int Capacite
    {
        get => _capacite;
        set
        {
            if (value < 30 || value > 90) throw new ArgumentException("Un bus a entre 30 et 90 places.");
            _capacite = value;
        }
    }

    public abstract Classe Classe { get; }

    /// <summary>Nombre de sièges par rangée : 4 en Standard (2+2), 3 en VIP (2+1).</summary>
    public abstract int SiegesParRangee { get; }

    /// <summary>Le prix du billet est multiplié par ce coefficient. Par défaut 1.</summary>
    public virtual decimal CoefficientPrix => 1m;

    public int NombreDeRangees => (int)Math.Ceiling(Capacite / (double)SiegesParRangee);

    public static Vehicule Creer(Classe classe) => classe == Classe.Vip ? new BusVip() : new BusStandard();

    public override string Libelle => $"{Modele} {Immatriculation} · {Capacite} places · {Classe}";
}

public class BusStandard : Vehicule
{
    public override Classe Classe => Classe.Standard;
    public override int SiegesParRangee => 4;
}

public class BusVip : Vehicule
{
    public override Classe Classe => Classe.Vip;
    public override int SiegesParRangee => 3;
    public override decimal CoefficientPrix => 1.5m; // sièges plus larges : plus cher
}
