using Gostinica.DataAccess.DAO;
using Gostinica.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace BlazorOner.DataAccess.Data
{
    public class Mutation
    {
        public async Task<Room> CreateRoom(
            [Service] HotelRepository hotelRepository,
            [Service] ITopicEventSender eventSender,
            string number,
            string type,
            decimal pricePerDay,
            int capacity)
        {
            var room = new Room
            {
                Number = number,
                Type = type,
                PricePerDay = pricePerDay,
                Capacity = capacity
            };
            var created = await hotelRepository.CreateRoom(room);
            await eventSender.SendAsync(nameof(CreateRoom), created);
            return created;
        }
        public async Task<Guest> CreateGuest(
            [Service] HotelRepository hotelRepository,
            [Service] ITopicEventSender eventSender,
            string fullName,
            string passportData,
            string phone,
            string? email)
        {
            var guest = new Guest
            {
                FullName = fullName,
                PassportData = passportData,
                Phone = phone,
                Email = email
            };
            var created = await hotelRepository.CreateGuest(guest);
            await eventSender.SendAsync(nameof(CreateGuest), created);
            return created;
        }

        public async Task<Employee> CreateEmployee(
            [Service] HotelRepository hotelRepository,
            string fullName,
            string position,
            string email)
        {
            var emp = new Employee
            {
                FullName = fullName,
                Position = position,
                Email = email
            };
            return await hotelRepository.CreateEmployee(emp);
        }

 
        public async Task<HotelService> CreateService(
            [Service] HotelRepository hotelRepository,
            [Service] ITopicEventSender eventSender,
            string name,
            decimal price)
        {
            var service = new HotelService
            {
                Name = name,
                Price = price
            };
            var created = await hotelRepository.CreateService(service);
            await eventSender.SendAsync(nameof(CreateService), created);
            return created;
        }

        public async Task<Booking> CreateBooking(
            [Service] HotelRepository hotelRepository,
            [Service] ITopicEventSender eventSender,
            int roomId,
            int guestId,
            DateTime checkInDate,
            DateTime checkOutDate,
            string status, 
            decimal paidAmount)
        {
            var booking = new Booking
            {
                RoomId = roomId,
                GuestId = guestId,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                Status = status,
                PaidAmount = paidAmount
            };
            var created = await hotelRepository.CreateBooking(booking);
            await eventSender.SendAsync(nameof(CreateBooking), created);
            return created;
        }
    }
}
