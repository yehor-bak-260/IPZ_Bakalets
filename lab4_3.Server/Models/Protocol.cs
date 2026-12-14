using System.Text.Json;
using System.Text.Json.Serialization;

namespace lab4_3.Server.Models;

public sealed class ClientRequest
{
    [JsonPropertyName("command")]
    public string Command { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("login")]
    public string? Login { get; set; }

    [JsonPropertyName("fullName")]
    public string? FullName { get; set; }

    [JsonPropertyName("password")]
    public string? Password { get; set; }

    [JsonPropertyName("fromCity")]
    public string? FromCity { get; set; }

    [JsonPropertyName("toCity")]
    public string? ToCity { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("routeId")]
    public int? RouteId { get; set; }

    [JsonPropertyName("seatNumbers")]
    public List<int>? SeatNumbers { get; set; }

    [JsonPropertyName("ticketType")]
    public string? TicketType { get; set; }
}

public sealed class ServerResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("code")]
    public string Code { get; set; } = "OK";

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public object? Data { get; set; }

    public static ServerResponse Ok(object? data = null, string message = "") =>
        new() { Success = true, Code = "OK", Message = message, Data = data };

    public static ServerResponse Fail(string code, string message, object? data = null) =>
        new() { Success = false, Code = code, Message = message, Data = data };

    public string ToJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions
    {
        WriteIndented = true
    });
}