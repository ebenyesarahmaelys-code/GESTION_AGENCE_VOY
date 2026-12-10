using System;
using System.Collections.Generic;
using TransGest.Depots.Reservations;
using TransGest.Modeles.Departs;
using TransGest.Modeles.Reservations;

namespace TransGest.Services.Reservations
{
    /// <summary>Réservation temporaire d'une place avant paiement (évite de vendre deux fois la même place).</summary>
    public class ServiceReservationPlace
    {
        /// <summary>Durée pendant laquelle la place est bloquée en attendant le paiement.</summary>
        public static readonly TimeSpan DureeReservation = TimeSpan.FromMinutes(10); // TODO : valeur à valider avec l'agence

        private readonly DepotReservationsPlaces _reservations;

        public ServiceReservationPlace(DepotReservationsPlaces reservations)
        {
            _reservations = reservations;
        }

        /// <summary>Réserve la place pour le client. Lève InvalidOperationException si elle n'est pas disponible.</summary>
        public ReservationPlace ReserverPlace(int departId, int numeroPlace, int clientId)
        {
            var reservation = new ReservationPlace
            {
                DepartId = departId,
                NumeroPlace = numeroPlace,
                ClientId = clientId,
                DateExpiration = DateTime.Now + DureeReservation
            };
            _reservations.Add(reservation);
            return reservation;
        }

        /// <summary>Annule une réservation active (le client renonce avant de payer).</summary>
        public bool AnnulerReservation(int reservationId)
        {
            return _reservations.Liberer(reservationId);
        }

        /// <summary>Numéros de places encore disponibles pour ce départ.</summary>
        public List<int> ListerPlacesLibres(Depart depart)
        {
            if (depart == null) throw new ArgumentNullException("depart");
            var occupees = new HashSet<int>(_reservations.ListerPlacesOccupees(depart.Id, DateTime.Now));
            var libres = new List<int>();
            for (int place = 1; place <= depart.NombrePlaces; place++)
                if (!occupees.Contains(place)) libres.Add(place);
            return libres;
        }
    }
}
