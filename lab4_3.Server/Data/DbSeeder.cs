using System.Security.Cryptography;
using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var seedUsers = new List<User>
        {
            CreateUser("passenger", "Бакалець Єгор Андрійович", "Pass123!", now),
            CreateUser("oven", "Ярослав Овен Миколайович", "Pass123!", now),
            CreateUser("iryna_bondar", "Ірина Бондар", "Worktime_2025!", now),
            CreateUser("andrii_melnyk", "Андрій Мельник", "Worktime_2025!", now),
            CreateUser("olha_savchenko", "Ольга Савченко", "Worktime_2025!", now),
            CreateUser("volodymyr_kovalenko", "Володимир Коваленко", "Worktime_2025!", now),
            CreateUser("halyna_kravets", "Галина Кравець", "Worktime_2025!", now),
            CreateUser("natalia_shevchuk", "Наталія Шевчук", "Worktime_2025!", now),
            CreateUser("taras_tkachuk", "Тарас Ткачук", "Worktime_2025!", now),
            CreateUser("daryna_moroz", "Дарина Мороз", "Worktime_2025!", now),
            CreateUser("maksym_polischuk", "Максим Поліщук", "Worktime_2025!", now),
            CreateUser("sofiia_lysenko", "Софія Лисенко", "Worktime_2025!", now),
            CreateUser("bohdan_klymenko", "Богдан Клименко", "Worktime_2025!", now),
            CreateUser("kateryna_marchenko", "Катерина Марченко", "Worktime_2025!", now),
            CreateUser("roman_boyko", "Роман Бойко", "Worktime_2025!", now),
            CreateUser("anna_pavlenko", "Анна Павленко", "Worktime_2025!", now)
        };

        db.Users.AddRange(seedUsers);
        await db.SaveChangesAsync();

        // Активна сесія для швидких ручних перевірок по TCP (дійсна 30 днів)
        db.Sessions.Add(new Session
        {
            UserId = seedUsers[0].Id,
            Token = "demo_passenger_token_2026",
            CreatedAt = now,
            ExpiresAt = now.AddDays(30)
        });

        // 16 автобусних рейсів
        var routes = new List<BusRoute>
        {
            new() { RouteCode = "ЛВ-101", FromCity = "Львів", ToCity = "Київ", DepartureDate = "08.12.2026", DepartureTime = "08:00", ArrivalTime = "15:30", BasePrice = 650m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-104", FromCity = "Львів", ToCity = "Київ", DepartureDate = "08.12.2026", DepartureTime = "14:15", ArrivalTime = "21:45", BasePrice = 700m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-205", FromCity = "Львів", ToCity = "Івано-Франківськ", DepartureDate = "08.12.2026", DepartureTime = "10:00", ArrivalTime = "12:40", BasePrice = 260m, TotalSeats = 16 },
            new() { RouteCode = "КВ-301", FromCity = "Київ", ToCity = "Львів", DepartureDate = "08.12.2026", DepartureTime = "09:00", ArrivalTime = "16:30", BasePrice = 680m, TotalSeats = 20 },
            new() { RouteCode = "КВ-302", FromCity = "Київ", ToCity = "Львів", DepartureDate = "08.12.2026", DepartureTime = "17:30", ArrivalTime = "01:00", BasePrice = 650m, TotalSeats = 20 },
            new() { RouteCode = "ХМ-401", FromCity = "Хмельницький", ToCity = "Львів", DepartureDate = "09.12.2026", DepartureTime = "07:30", ArrivalTime = "11:45", BasePrice = 420m, TotalSeats = 20 },
            new() { RouteCode = "ХМ-402", FromCity = "Хмельницький", ToCity = "Київ", DepartureDate = "09.12.2026", DepartureTime = "11:00", ArrivalTime = "15:20", BasePrice = 450m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-501", FromCity = "Львів", ToCity = "Хмельницький", DepartureDate = "09.12.2026", DepartureTime = "13:00", ArrivalTime = "17:15", BasePrice = 420m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-601", FromCity = "Львів", ToCity = "Ужгород", DepartureDate = "09.12.2026", DepartureTime = "08:30", ArrivalTime = "13:30", BasePrice = 480m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-602", FromCity = "Львів", ToCity = "Чернівці", DepartureDate = "10.12.2026", DepartureTime = "12:00", ArrivalTime = "16:40", BasePrice = 460m, TotalSeats = 20 },
            new() { RouteCode = "КВ-701", FromCity = "Київ", ToCity = "Одеса", DepartureDate = "10.12.2026", DepartureTime = "07:45", ArrivalTime = "14:15", BasePrice = 750m, TotalSeats = 20 },
            new() { RouteCode = "КВ-702", FromCity = "Київ", ToCity = "Харків", DepartureDate = "10.12.2026", DepartureTime = "08:15", ArrivalTime = "15:00", BasePrice = 720m, TotalSeats = 20 },
            new() { RouteCode = "ІФ-801", FromCity = "Івано-Франківськ", ToCity = "Львів", DepartureDate = "10.12.2026", DepartureTime = "15:00", ArrivalTime = "17:40", BasePrice = 260m, TotalSeats = 16 },
            new() { RouteCode = "ЛВ-901", FromCity = "Львів", ToCity = "Варшава", DepartureDate = "11.12.2026", DepartureTime = "20:00", ArrivalTime = "05:30", BasePrice = 1450m, TotalSeats = 20 },
            new() { RouteCode = "ЛВ-902", FromCity = "Львів", ToCity = "Прага", DepartureDate = "11.12.2026", DepartureTime = "18:30", ArrivalTime = "09:15", BasePrice = 2100m, TotalSeats = 20 },
            new() { RouteCode = "КВ-905", FromCity = "Київ", ToCity = "Варшава", DepartureDate = "12.12.2026", DepartureTime = "16:00", ArrivalTime = "07:00", BasePrice = 1850m, TotalSeats = 20 }
        };

        db.Routes.AddRange(routes);
        await db.SaveChangesAsync();

        // Генеруємо місця для кожного рейсу (понад 250 записів у RouteSeats)
        var seatEntities = new List<RouteSeat>();
        foreach (var route in routes)
        {
            for (int seatNum = 1; seatNum <= route.TotalSeats; seatNum++)
            {
                bool occupied = (route.RouteCode == "ЛВ-101" && seatNum is 1 or 2 or 3) ||
                                (route.RouteCode == "ЛВ-104" && seatNum is 4 or 5);
                seatEntities.Add(new RouteSeat
                {
                    RouteId = route.Id,
                    SeatNumber = seatNum,
                    IsOccupied = occupied
                });
            }
        }
        db.RouteSeats.AddRange(seatEntities);

        // 16 початкових бронювань
        var bookings = new List<Booking>();
        for (int i = 0; i < 16; i++)
        {
            var user = seedUsers[i % seedUsers.Count];
            var route = routes[i % routes.Count];
            bool isDiscount = i % 3 == 0;
            decimal unitPrice = isDiscount ? route.BasePrice * 0.5m : route.BasePrice;
            bookings.Add(new Booking
            {
                UserId = user.Id,
                RouteId = route.Id,
                TicketType = isDiscount ? "discount" : "full",
                SeatsCsv = "10, 11",
                TotalPrice = unitPrice * 2,
                CreatedAt = now.AddDays(-i)
            });
        }
        db.Bookings.AddRange(bookings);

        await db.SaveChangesAsync();
    }

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split(':');
        if (parts.Length != 2)
            return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[1]);
        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static User CreateUser(string login, string fullName, string password, DateTime createdAt) =>
        new()
        {
            Login = login,
            FullName = fullName,
            PasswordHash = HashPassword(password),
            CreatedAt = createdAt
        };
}