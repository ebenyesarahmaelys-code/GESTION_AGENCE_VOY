using TransGest.Depots.Billets;
using TransGest.Depots.Clients;
using TransGest.Depots.Departs;
using TransGest.Depots.Paiements;
using TransGest.Depots.Reservations;
using TransGest.Services.Billets;
using TransGest.Services.Paiements;
using TransGest.Services.Reservations;

namespace TransGest.Interface
{
    /// <summary>
    /// Point unique où l'application assemble ses dépôts et services (les formulaires s'y servent).
    /// L'ordre des déclarations compte : chaque élément utilise ceux qui le précèdent.
    /// </summary>
    public static class ConteneurServicesApplication
    {
        public static readonly DepotClients Clients = new DepotClients();
        public static readonly DepotDeparts Departs = new DepotDeparts();
        public static readonly DepotReservationsPlaces Reservations = new DepotReservationsPlaces();
        public static readonly DepotPaiementsMobiles Paiements = new DepotPaiementsMobiles();
        public static readonly DepotRemboursementsMobiles Remboursements = new DepotRemboursementsMobiles();
        public static readonly DepotBillets Billets = new DepotBillets();
        public static readonly DepotAnnulationsBillets Annulations = new DepotAnnulationsBillets();
        public static readonly DepotHistoriqueVentes Historique = new DepotHistoriqueVentes();

        // TODO : remplacer par la passerelle réelle Orange Money / MTN MoMo (IPasserelleMobileMoney) en production.
        // La passerelle simulée ne débite personne.
        public static readonly IPasserelleMobileMoney Passerelle = new PasserelleMobileMoneySimulee();

        public static readonly ServiceRemboursementMobile ServiceRemboursements =
            new ServiceRemboursementMobile(Paiements, Remboursements, Passerelle);

        public static readonly ServiceReservationPlace ServiceReservations =
            new ServiceReservationPlace(Reservations);

        public static readonly ServiceVenteBillet ServiceVente =
            new ServiceVenteBillet(Reservations, Departs, Paiements, Billets, Remboursements, Passerelle, ServiceRemboursements);

        public static readonly ServiceAnnulationBillet ServiceAnnulation =
            new ServiceAnnulationBillet(Billets, Departs, Annulations, ServiceRemboursements);
    }
}
