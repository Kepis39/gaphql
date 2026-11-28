using Faker;
using Gostinica.DataAccess.Entity;

namespace BlazorOner.DataAccess.Data
{
    public static class DataSead
    {
        public static void SeedData(AppDbContext db)
        {
            if (!db.Room.Any())
            {
                var rnd = new Random();
                var service = new HotelService
                {
                    Name = Lorem.Words(2).First(),
                    Price = rnd.Next(500, 3000)
                };
                db.HotelService.Add(service);

                var emp = new Employee
                {
                    FullName = Name.FullName(),
                    Position = "Администратор",
                    Email = Internet.Email()
                };
                db.Employee.Add(emp);

                for (int i = 0; i < 5; i++)
                {
                    var room = new Room
                    {
                        Number = (101 + i).ToString(),
                        Type = "Стандарт",
                        PricePerDay = rnd.Next(2500, 7000),
                        Capacity = rnd.Next(1, 4)
                    };
                    db.Room.Add(room);

                    var guest = new Guest
                    {
                        FullName = Name.FullName(),
                        PassportData = $"{rnd.Next(1000, 9999)} {rnd.Next(100000, 999999)}",
                        Phone = Phone.Number(),
                        Email = Internet.Email()
                    };
                    db.Guest.Add(guest);

                    var booking = new Booking
                    {
                        Room = room,
                        Guest = guest,
                        Employee = emp,
                        CheckInDate = DateTime.UtcNow.AddDays(-1),
                        CheckOutDate = DateTime.UtcNow.AddDays(3),
                        Status = "CheckedIn",
                        PaidAmount = rnd.Next(1000, 15000),
                        UsedServices = new List<HotelService> { service }
                    };
                    db.Booking.Add(booking);
                }

                db.SaveChanges();
            }
        }
    }
}
