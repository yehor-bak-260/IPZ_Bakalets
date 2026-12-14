namespace lab4_3.Server.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<Session> Sessions { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();
}

public class Session
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public User User { get; set; } = null!;
}

public class BusRoute
{
    public int Id { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string FromCity { get; set; } = string.Empty;
    public string ToCity { get; set; } = string.Empty;
    public string DepartureDate { get; set; } = string.Empty; // ДД.ММ.РРРР
    public string DepartureTime { get; set; } = string.Empty; // ГГ:ХХ
    public string ArrivalTime { get; set; } = string.Empty;   // ГГ:ХХ
    public decimal BasePrice { get; set; }
    public int TotalSeats { get; set; } = 20;

    public List<RouteSeat> Seats { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();
}

public class RouteSeat
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int SeatNumber { get; set; }
    public bool IsOccupied { get; set; }

    public BusRoute Route { get; set; } = null!;
}

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RouteId { get; set; }
    public string TicketType { get; set; } = "full"; // "full" | "discount"
    public string SeatsCsv { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public BusRoute Route { get; set; } = null!;
}