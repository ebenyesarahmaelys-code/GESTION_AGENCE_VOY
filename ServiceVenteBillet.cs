using System;
using TransGest.Depots.Billets;
using TransGest.Depots.Departs;
using TransGest.Depots.Paiements;
using TransGest.Depots.Reservations;
using TransGest.Modeles.Billets;
using TransGest.Modeles.Departs;
using TransGest.Modeles.Paiements;
using TransGest.Modeles.Reservations;
using TransGest.Services.Paiements;

namespace TransGest.Services.Billets
{
    /// <summary>
    /// Vente d'un billet : réservation ACTIVE, puis paiement Mobile Money, puis émission du billet.
    /// Si le billet ne peut pas être émis alors que le client a payé, il est remboursé automatiquement.
    /// </summary>
    public class ServiceVenteBillet
    {
        /// <summary>Délai laissé au client pour valider le paiement sur son téléphone.</summary>
        public static readonly TimeSpan DelaiPaiement = TimeSpan.FromMinutes(5);

        private readonly DepotReservationsPlaces _reservations;
        private readonly DepotDeparts _departs;
        private readonly DepotPaiementsMobiles _paiements;
        private readonly DepotBillets _billets;
        private readonly DepotRemboursementsMobiles _remboursements;
        private readonly IPasserelleMobileMoney _passerelle;
        private readonly ServiceRemboursementMobile _serviceRemboursement;

        public ServiceVenteBillet(DepotReservationsPlaces reservations, DepotDeparts departs, DepotPaiementsMobiles paiements,
            DepotBillets billets, DepotRemboursementsMobiles remboursements, IPasserelleMobileMoney passerelle,
            ServiceRemboursementMobile serviceRemboursement)
        {
            _reservations = reservations;
            _departs = departs;
            _paiements = paiements;
            _billets = billets;
            _remboursements = remboursements;
            _passerelle = passerelle;
            _serviceRemboursement = serviceRemboursement;
        }

        /// <summary>Paie la place réservée et émet le billet. Ne lève pas d'exception pour un échec métier.</summary>
        public ResultatVenteBillet VendreBillet(int reservationId, string telephoneMobileMoney, string codeOperateur)
        {
            DateTime maintenant = DateTime.Now;

            ReservationPlace reservation = _reservations.GetById(reservationId);
            if (reservation == null) return ResultatVenteBillet.Echec("Réservation introuvable.");
            if (!reservation.EstValideA(maintenant))
                return ResultatVenteBillet.Echec("La réservation a expiré : veuillez réserver la place à nouveau.");

            Depart depart = _departs.GetById(reservation.DepartId);
            if (depart == null) return ResultatVenteBillet.Echec("Départ introuvable.");
            if (depart.DateHeureDepart <= maintenant) return ResultatVenteBillet.Echec("Ce départ est déjà passé.");

            PaiementMobile paiement = FabriquePaiementMobile.Creer(codeOperateur);
            if (paiement == null) return ResultatVenteBillet.Echec("Opérateur Mobile Money inconnu.");
            paiement.ClientId = reservation.ClientId;
            paiement.NumeroTelephone = ValidateurOperateurMobile.NormaliserTelephone(telephoneMobileMoney);
            paiement.Montant = depart.Prix;
            paiement.ReferenceTransaction = GenerateurReferencePaiement.Generer(maintenant);
            paiement.DatePaiement = maintenant;

            string erreur;
            if (!ValidateurOperateurMobile.ValiderPaiement(paiement, out erreur))
                return ResultatVenteBillet.Echec(erreur);

            // La place reste bloquée le temps que le client valide le paiement sur son téléphone.
            if (!_reservations.Prolonger(reservation.Id, maintenant + DelaiPaiement, maintenant))
                return ResultatVenteBillet.Echec("La réservation a expiré : veuillez réserver la place à nouveau.");

            _paiements.Add(paiement);

            ResultatTransactionMobile transaction;
            try
            {
                transaction = _passerelle.DemanderPaiement(paiement);
            }
            catch (Exception ex)
            {
                // TODO (passerelle réelle) : si le résultat est incertain (délai dépassé), vérifier le statut chez l'opérateur
                // avant de conclure à l'échec, pour ne pas ignorer un débit effectif.
                transaction = ResultatTransactionMobile.Echec("Passerelle indisponible : " + ex.Message);
            }

            if (!transaction.Reussi)
            {
                _paiements.MarquerPaiementEnEchec(paiement.Id);
                return ResultatVenteBillet.Echec("Paiement refusé : " + transaction.Message);
            }

            try
            {
                _paiements.ConfirmerPaiement(paiement.Id, transaction.ReferenceOperateur);
            }
            catch (Exception ex)
            {
                // Le client a été débité mais la base n'a pas enregistré la confirmation : aucune action automatique possible.
                return ResultatVenteBillet.Echec("Paiement reçu mais non enregistré (" + ex.Message + "). Contactez l'agence avec la référence " +
                    paiement.ReferenceTransaction + ".");
            }

            try
            {
                var billet = new Billet
                {
                    PaiementId = paiement.Id,
                    ReservationId = reservation.Id,
                    ClientId = reservation.ClientId
                };
                _billets.CreerBilletApresPaiement(billet);
                return ResultatVenteBillet.Succes(billet);
            }
            catch (Exception ex)
            {
                return RembourserApresEchecEmission(paiement, reservation.Id, ex.Message);
            }
        }

        /// <summary>Le client a payé mais le billet n'a pas pu être émis : libère la place et rembourse tout ce qui a été débité.</summary>
        private ResultatVenteBillet RembourserApresEchecEmission(PaiementMobile paiement, int reservationId, string cause)
        {
            try { _reservations.Liberer(reservationId); } catch { }

            try
            {
                string motif = "Billet non émis : " + cause;
                var remboursement = new RemboursementMobile
                {
                    PaiementId = paiement.Id,
                    BilletId = null,
                    Montant = paiement.MontantTotalDebite,
                    Motif = motif.Length > 200 ? motif.Substring(0, 200) : motif
                };
                _remboursements.Add(remboursement);

                if (_serviceRemboursement.Executer(remboursement))
                    return ResultatVenteBillet.Echec("Le billet n'a pas pu être émis (" + cause + "). Votre paiement a été remboursé.");

                return ResultatVenteBillet.Echec("Le billet n'a pas pu être émis (" + cause +
                    "). Le remboursement sera effectué dès que possible (remboursement en attente).");
            }
            catch (Exception ex)
            {
                return ResultatVenteBillet.Echec("Le billet n'a pas pu être émis (" + cause +
                    ") et le remboursement automatique a échoué (" + ex.Message + "). Contactez l'agence avec la référence " +
                    paiement.ReferenceTransaction + ".");
            }
        }
    }
}
