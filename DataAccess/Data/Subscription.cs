using Gostinica.DataAccess.DAO;
using HotChocolate.Types;
using Gostinica.DataAccess.Entity;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;

namespace BlazorOner.DataAccess.Data
{
    public class Subscription
    {
        [Subscribe]
        [Topic("RoomCreated")]
        public Room OnRoomCreate([EventMessage] Room room) => room;

        [Subscribe]
        [Topic("GuestCreated")]
        public Guest OnGuestCreate([EventMessage] Guest guest) => guest;

        [Subscribe]
        [Topic("BookingCreated")]
        public Booking OnBookingCreate([EventMessage] Booking booking) => booking;

        [Subscribe]
        [Topic("ServiceCreated")]
        public HotelService OnServiceCreate([EventMessage] HotelService service) => service;

    }
}

