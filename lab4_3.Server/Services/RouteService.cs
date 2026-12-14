using lab4_3.Server.Data;
using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Services;

public sealed class RouteService
{
    private readonly AppDbContext _db;

    public RouteService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServerResponse> SearchRoutesAsync(string? fromCity, string? toCity, string? date)
    {
        var from = (fromCity ?? string.Empty).Trim();
        var to = (toCity ?? string.Empty).Trim();
        var targetDate = (date ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            return ServerResponse.Fail("VALIDATION", "Оберіть місце відправлення та місце прибуття.");

        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
            return ServerResponse.Fail("VALIDATION", "Місце відправлення та прибуття не можуть збігатися.");

        if (string.IsNullOrEmpty(targetDate))
            return ServerResponse.Fail("VALIDATION", "Вкажіть дату відправлення.");

        var candidateRoutes = await _db.Routes
            .Include(r => r.Seats)
            .Where(r => r.DepartureDate == targetDate)
            .OrderBy(r => r.DepartureTime)
            .ToListAsync();

        var routes = candidateRoutes
            .Where(r => string.Equals(r.FromCity.Trim(), from, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(r.ToCity.Trim(), to, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (routes.Count == 0)
            return ServerResponse.Fail("NOT_FOUND", "Рейсів за обраною датою та напрямком не знайдено.");

        var result = routes.Select(r => new RouteInfoDto(
            r.Id,
            r.RouteCode,
            r.FromCity,
            r.ToCity,
            r.DepartureDate,
            r.DepartureTime,
            r.ArrivalTime,
            r.BasePrice,
            r.Seats.Count(s => !s.IsOccupied)
        )).ToList();

        return ServerResponse.Ok(result);
    }

    public async Task<ServerResponse> GetSeatsAsync(int? routeId)
    {
        if (routeId is null or <= 0)
            return ServerResponse.Fail("VALIDATION", "Некоректний ідентифікатор рейсу.");

        var route = await _db.Routes
            .Include(r => r.Seats)
            .FirstOrDefaultAsync(r => r.Id == routeId.Value);

        if (route is null)
            return ServerResponse.Fail("NOT_FOUND", "Обраний рейс не знайдено.");

        var routeDto = new RouteInfoDto(
            route.Id,
            route.RouteCode,
            route.FromCity,
            route.ToCity,
            route.DepartureDate,
            route.DepartureTime,
            route.ArrivalTime,
            route.BasePrice,
            route.Seats.Count(s => !s.IsOccupied)
        );

        var seatsDto = route.Seats
            .OrderBy(s => s.SeatNumber)
            .Select(s => new SeatInfoDto(s.SeatNumber, s.IsOccupied))
            .ToList();

        return ServerResponse.Ok(new SeatsResponseDto(routeDto, seatsDto));
    }
}