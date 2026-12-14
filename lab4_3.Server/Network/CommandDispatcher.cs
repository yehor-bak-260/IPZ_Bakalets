using lab4_3.Server.Data;
using lab4_3.Server.Models;
using lab4_3.Server.Services;

namespace lab4_3.Server.Network;

public sealed class CommandDispatcher
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;
    private readonly RouteService _routes;
    private readonly BookingService _bookings;

    public CommandDispatcher(AppDbContext db)
    {
        _db = db;
        _auth = new AuthService(db);
        _routes = new RouteService(db);
        _bookings = new BookingService(db);
    }

    public async Task<ServerResponse> DispatchAsync(ClientRequest request)
    {
        var cmd = (request.Command ?? string.Empty).Trim().ToLowerInvariant();

        return cmd switch
        {
            "register" => await _auth.RegisterAsync(request.Login, request.FullName, request.Password),
            "login" => await _auth.LoginAsync(request.Login, request.Password),
            _ => await DispatchAuthenticatedAsync(cmd, request)
        };
    }

    private async Task<ServerResponse> DispatchAuthenticatedAsync(string cmd, ClientRequest request)
    {
        var (ok, session, error) = await _auth.RequireSessionAsync(request.Token);
        if (!ok || session is null)
            return error!;

        return cmd switch
        {
            "logout" => await _auth.LogoutAsync(request.Token),
            "searchroutes" => await _routes.SearchRoutesAsync(request.FromCity, request.ToCity, request.Date),
            "getseats" => await _routes.GetSeatsAsync(request.RouteId),
            "booktickets" => await _bookings.BookTicketsAsync(session.User, request.RouteId, request.SeatNumbers, request.TicketType),
            _ => ServerResponse.Fail("UNKNOWN_COMMAND", $"Невідома команда '{cmd}'.")
        };
    }
}