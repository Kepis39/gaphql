using Gostinica.DataAccess.DAO;
using Gostinica.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace BlazorOner.DataAccess.Data
{
    public class Quers
    {
        public List<Room> AllRooms([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetAllRooms();

        public List<Guest> CurrentGuests([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetCurrentGuests();

        public Guest GuestById([Service] HotelRepository hotelRepository, int id) =>
            hotelRepository.GetGuestById(id);

        public decimal GuestStayCost([Service] HotelRepository hotelRepository, int guestId) =>
            hotelRepository.CalculateGuestStayCost(guestId);

        public decimal AllGuestsStayCostInPeriod(
            [Service] HotelRepository hotelRepository,
            DateTime startDate,
            DateTime endDate) =>
            hotelRepository.CalculateAllGuestsStayCostInPeriod(startDate, endDate);

        public List<HotelService> AllServices([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetAllServices();

        public List<Room> AvailableRoomsNow([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetAvailableRoomsNow();

        public List<Room> AvailableRoomsInPeriod(
            [Service] HotelRepository hotelRepository,
            DateTime startDate,
            DateTime endDate) =>
            hotelRepository.GetAvailableRoomsInPeriod(startDate, endDate);

        public List<Room> ReservedRooms([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetReservedRooms();

        public List<Guest> DebtorGuests([Service] HotelRepository hotelRepository) =>
            hotelRepository.GetDebtorGuests();
    }
}
