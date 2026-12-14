using lab4_3.Server.Data;
using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Services;

public sealed class BookingService
{
    private readonly AppDbContext _db;

    public BookingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServerResponse> BookTicketsAsync(
        User user,
        int? routeId,
        List<int>? seatNumbers,
        string? ticketType)
    {
        if (routeId is null or <= 0)
            return ServerResponse.Fail("VALIDATION", "Не вказано рейс для бронювання.");

        var selectedSeats = (seatNumbers ?? new List<int>())
            .Distinct()
            .OrderBy(n => n)
            .ToList();

        if (selectedSeats.Count == 0)
            return ServerResponse.Fail("VALIDATION", "Оберіть хоча б одне вільне місце перед бронюванням.");

        var normalizedType = (ticketType ?? "full").Trim().ToLowerInvariant();
        if (normalizedType is not ("full" or "discount"))
            return ServerResponse.Fail("VALIDATION", "Некоректний тип квитка. Допустимі значення: full або discount.");

        await using var tx = await _db.Database.BeginTransactionAsync();

        var route = await _db.Routes
            .Include(r => r.Seats)
            .FirstOrDefaultAsync(r => r.Id == routeId.Value);

        if (route is null)
            return ServerResponse.Fail("NOT_FOUND", "Рейс не знайдено.");

        var seatEntities = route.Seats
            .Where(s => selectedSeats.Contains(s.SeatNumber))
            .ToList();

        if (seatEntities.Count != selectedSeats.Count)
            return ServerResponse.Fail("VALIDATION", "Один або кілька вибраних номерів місць не існують у салоні.");

        if (seatEntities.Any(s => s.IsOccupied))
            return ServerResponse.Fail("SEAT_TAKEN", "Одне або кілька вибраних місць уже зайняті. Оновіть схему салону.");

        foreach (var seat in seatEntities)
        {
            seat.IsOccupied = true;
        }

        decimal unitPrice = normalizedType == "discount"
            ? Math.Round(route.BasePrice * 0.5m, 2)
            : Math.Round(route.BasePrice, 2);

        decimal totalPrice = unitPrice * selectedSeats.Count;

        var booking = new Booking
        {
            UserId = user.Id,
            RouteId = route.Id,
            TicketType = normalizedType,
            SeatsCsv = string.Join(", ", selectedSeats),
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        int remainingFree = route.Seats.Count(s => !s.IsOccupied);
        string typeLabel = normalizedType == "discount" ? "пільговий" : "повний";

        var dto = new BookingResultDto(
            booking.Id,
            user.Login,
            route.RouteCode,
            route.FromCity,
            route.ToCity,
            selectedSeats,
            normalizedType,
            unitPrice,
            totalPrice,
            remainingFree
        );

        string message = $"Заброньовано для {user.Login}: рейс {route.RouteCode}, місця [{string.Join(", ", selectedSeats)}], тип: {typeLabel}, сума: {totalPrice:0.00} грн.";
        return ServerResponse.Ok(dto, message);
    }
}