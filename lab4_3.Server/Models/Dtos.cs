namespace lab4_3.Server.Models;

public record LoginResultDto(int UserId, string Login, string FullName, string Token, string ExpiresAt);

public record RouteInfoDto(
    int Id,
    string RouteCode,
    string FromCity,
    string ToCity,
    string DepartureDate,
    string DepartureTime,
    string ArrivalTime,
    decimal BasePrice,
    int FreeSeatsCount
);

public record SeatInfoDto(int SeatNumber, bool IsOccupied);

public record SeatsResponseDto(
    RouteInfoDto Route,
    List<SeatInfoDto> Seats
);

public record BookingResultDto(
    int BookingId,
    string Login,
    string RouteCode,
    string FromCity,
    string ToCity,
    List<int> SeatNumbers,
    string TicketType,
    decimal TicketPrice,
    decimal TotalPrice,
    int RemainingFreeSeats
);