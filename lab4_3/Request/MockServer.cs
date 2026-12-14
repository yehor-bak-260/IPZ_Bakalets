using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using lab4_3.Entity;
using lab4_3.Infrastructure;

namespace lab4_3.Request
{
    public class MockServer
    {
        private readonly Dictionary<string, string> _users = new(StringComparer.OrdinalIgnoreCase)
        {
            ["passenger"] = "Pass123!",
            ["user1"] = "User123!"
        };

        private readonly List<BusRouteEntity> _routes;
        private readonly Dictionary<int, HashSet<int>> _occupiedSeatsByRoute;

        public MockServer()
        {
            DateTime today = DateTime.Today;

            _routes = new List<BusRouteEntity>
            {
                new()
                {
                    RouteId = 1,
                    RouteNumber = "ЛВ-101",
                    FromCity = "Львів",
                    ToCity = "Київ",
                    DepartureDate = today,
                    DepartureTime = "08:00",
                    ArrivalTime = "15:30",
                    BasePrice = 650m,
                    TotalSeats = 20,
                    FreeSeats = 17
                },
                new()
                {
                    RouteId = 2,
                    RouteNumber = "ЛВ-104",
                    FromCity = "Львів",
                    ToCity = "Київ",
                    DepartureDate = today,
                    DepartureTime = "14:15",
                    ArrivalTime = "21:45",
                    BasePrice = 700m,
                    TotalSeats = 20,
                    FreeSeats = 18
                },
                new()
                {
                    RouteId = 3,
                    RouteNumber = "ЛВ-205",
                    FromCity = "Львів",
                    ToCity = "Івано-Франківськ",
                    DepartureDate = today,
                    DepartureTime = "10:00",
                    ArrivalTime = "12:40",
                    BasePrice = 260m,
                    TotalSeats = 16,
                    FreeSeats = 14
                },
                new()
                {
                    RouteId = 4,
                    RouteNumber = "КВ-302",
                    FromCity = "Київ",
                    ToCity = "Львів",
                    DepartureDate = today.AddDays(1),
                    DepartureTime = "09:30",
                    ArrivalTime = "17:00",
                    BasePrice = 680m,
                    TotalSeats = 20,
                    FreeSeats = 19
                }
            };

            _occupiedSeatsByRoute = new Dictionary<int, HashSet<int>>
            {
                [1] = new() { 2, 7, 12 },
                [2] = new() { 1, 5 },
                [3] = new() { 3, 8 },
                [4] = new() { 4 }
            };
        }

        private static async Task SimulateNetworkAsync()
        {
            await Task.Delay(150);

            if (Environment.GetEnvironmentVariable("LIB_MOCK_DOWN") == "1")
            {
                throw new ApiException("NETWORK_ERROR", "Відсутнє з'єднання із сервером.");
            }
        }

        public List<string> GetCities()
        {
            return _routes
                .SelectMany(r => new[] { r.FromCity, r.ToCity })
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public async Task<bool> LoginAsync(string login, string password)
        {
            await SimulateNetworkAsync();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new ApiException("VALIDATION_ERROR", "Введіть логін та пароль.");

            if (!_users.TryGetValue(login.Trim(), out string? savedPassword))
                throw new ApiException("AUTH_FAILED", "Користувача з таким логіном не знайдено.");

            if (savedPassword != password)
                throw new ApiException("AUTH_FAILED", "Невірний пароль.");

            return true;
        }

        public async Task<bool> RegisterAsync(string login, string password, string confirmPassword, string fullName)
        {
            await SimulateNetworkAsync();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
                throw new ApiException("VALIDATION_ERROR", "Заповніть логін, ПІБ та пароль.");

            if (login.Trim().Length < 3)
                throw new ApiException("VALIDATION_ERROR", "Логін має містити щонайменше 3 символи.");

            if (password.Length < 6)
                throw new ApiException("VALIDATION_ERROR", "Пароль має містити щонайменше 6 символів.");

            if (password != confirmPassword)
                throw new ApiException("PASSWORD_MISMATCH", "Паролі не збігаються.");

            if (_users.ContainsKey(login.Trim()))
                throw new ApiException("USER_EXISTS", "Користувач із таким логіном уже існує.");

            _users[login.Trim()] = password;
            return true;
        }

        public async Task<List<BusRouteEntity>> SearchRoutesAsync(string fromCity, string toCity, DateTime? date)
        {
            await SimulateNetworkAsync();

            if (fromCity == toCity)
                throw new ApiException("ROUTE_ERROR", "Місце відправлення та прибуття не можуть збігатися.");

            var query = _routes.Where(r => r.FromCity == fromCity && r.ToCity == toCity);

            if (date.HasValue)
            {
                query = query.Where(r => r.DepartureDate.Date == date.Value.Date);
            }

            return query
                .Select(r => new BusRouteEntity
                {
                    RouteId = r.RouteId,
                    RouteNumber = r.RouteNumber,
                    FromCity = r.FromCity,
                    ToCity = r.ToCity,
                    DepartureDate = r.DepartureDate,
                    DepartureTime = r.DepartureTime,
                    ArrivalTime = r.ArrivalTime,
                    BasePrice = r.BasePrice,
                    TotalSeats = r.TotalSeats,
                    FreeSeats = r.FreeSeats
                })
                .ToList();
        }

        public async Task<List<SeatItemEntity>> GetSeatsForRouteAsync(BusRouteEntity route)
        {
            await SimulateNetworkAsync();

            var occupied = _occupiedSeatsByRoute.TryGetValue(route.RouteId, out var set)
                ? set
                : new HashSet<int>();

            var result = new List<SeatItemEntity>();
            for (int i = 1; i <= route.TotalSeats; i++)
            {
                result.Add(new SeatItemEntity
                {
                    SeatNumber = i,
                    IsOccupied = occupied.Contains(i),
                    IsSelected = false
                });
            }

            return result;
        }

        public async Task<decimal> BookTicketsAsync(BusRouteEntity route, List<int> seatNumbers, bool isDiscount)
        {
            await SimulateNetworkAsync();

            if (seatNumbers.Count == 0)
                throw new ApiException("BOOKING_ERROR", "Оберіть хоча б одне вільне місце.");

            if (!_occupiedSeatsByRoute.TryGetValue(route.RouteId, out var occupied))
            {
                occupied = new HashSet<int>();
                _occupiedSeatsByRoute[route.RouteId] = occupied;
            }

            foreach (int seat in seatNumbers)
            {
                if (occupied.Contains(seat))
                    throw new ApiException("SEAT_TAKEN", $"Місце №{seat} уже зайняте.");
            }

            foreach (int seat in seatNumbers)
            {
                occupied.Add(seat);
            }

            var targetRoute = _routes.FirstOrDefault(r => r.RouteId == route.RouteId);
            if (targetRoute != null)
            {
                targetRoute.FreeSeats = Math.Max(0, targetRoute.TotalSeats - occupied.Count);
                route.FreeSeats = targetRoute.FreeSeats;
            }

            decimal unitPrice = isDiscount ? Math.Round(route.BasePrice * 0.5m, 2) : route.BasePrice;
            return Math.Round(unitPrice * seatNumbers.Count, 2);
        }
    }
}