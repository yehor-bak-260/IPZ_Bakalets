using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using lab4_3.Entity;
using lab4_3.Infrastructure;

namespace lab4_3.Request
{
    public sealed class NetworkClient
    {
        private readonly string _host;
        private readonly int _port;
        private readonly int _timeoutMs;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public string? Token { get; private set; }
        public string? CurrentLogin { get; private set; }
        public string? CurrentFullName { get; private set; }

        public NetworkClient(string host = "127.0.0.1", int port = 5055, int timeoutMs = 5000)
        {
            _host = host;
            _port = port;
            _timeoutMs = timeoutMs;
        }

        public void ClearSession()
        {
            Token = null;
            CurrentLogin = null;
            CurrentFullName = null;
        }

        public List<string> GetCities()
        {
            return new List<string>
            {
                "Варшава",
                "Івано-Франківськ",
                "Київ",
                "Львів",
                "Одеса",
                "Прага",
                "Ужгород",
                "Харків",
                "Хмельницький",
                "Чернівці"
            };
        }

        private async Task<JsonElement?> SendCommandAsync(object payload)
        {
            string jsonToSend = JsonSerializer.Serialize(payload, JsonOptions) + "\n";
            string rawResponse;

            try
            {
                using var cts = new CancellationTokenSource(_timeoutMs);
                using var client = new TcpClient();

                await client.ConnectAsync(_host, _port, cts.Token);

                client.SendTimeout = _timeoutMs;
                client.ReceiveTimeout = _timeoutMs;

                await using NetworkStream stream = client.GetStream();
                byte[] bytes = Encoding.UTF8.GetBytes(jsonToSend);
                await stream.WriteAsync(bytes, cts.Token);
                await stream.FlushAsync(cts.Token);

                using var reader = new StreamReader(stream, Encoding.UTF8);
                rawResponse = await reader.ReadToEndAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                throw new ApiException("TIMEOUT", "Сервер не відповів вчасно. Перевірте з'єднання.");
            }
            catch (SocketException)
            {
                throw new ApiException("NETWORK_ERROR", "Не вдалося підключитися до TCP-сервера (127.0.0.1:5055).");
            }
            catch (IOException)
            {
                throw new ApiException("NETWORK_ERROR", "З'єднання із сервером було перервано.");
            }

            if (string.IsNullOrWhiteSpace(rawResponse))
            {
                throw new ApiException("INVALID_RESPONSE", "Сервер повернув порожню відповідь.");
            }

            ServerEnvelope envelope;
            try
            {
                envelope = JsonSerializer.Deserialize<ServerEnvelope>(rawResponse, JsonOptions)
                           ?? throw new ApiException("INVALID_RESPONSE", "Некоректний формат відповіді сервера.");
            }
            catch (JsonException)
            {
                throw new ApiException("INVALID_RESPONSE", "Помилка розбору JSON-відповіді сервера.");
            }

            if (!envelope.Success)
            {
                string code = string.IsNullOrWhiteSpace(envelope.Code) ? "SERVER_ERROR" : envelope.Code;
                string message = string.IsNullOrWhiteSpace(envelope.Message)
                    ? "Сервер повернув помилку виконання запиту."
                    : envelope.Message;

                if (string.Equals(code, "UNAUTHORIZED", StringComparison.OrdinalIgnoreCase))
                {
                    ClearSession();
                }

                throw new ApiException(code, message);
            }

            return envelope.Data;
        }

        public async Task<bool> LoginAsync(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new ApiException("VALIDATION_ERROR", "Введіть логін та пароль.");

            var request = new
            {
                command = "login",
                login = login.Trim(),
                password
            };

            JsonElement? dataEl = await SendCommandAsync(request);
            if (dataEl is { ValueKind: not JsonValueKind.Null and not JsonValueKind.Undefined })
            {
                var dto = JsonSerializer.Deserialize<ClientLoginResultDto>(dataEl.Value.GetRawText(), JsonOptions);
                if (dto != null)
                {
                    Token = dto.Token;
                    CurrentLogin = dto.Login;
                    CurrentFullName = dto.FullName;
                }
            }

            return true;
        }

        public async Task<bool> RegisterAsync(string login, string password, string confirmPassword, string fullName)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
                throw new ApiException("VALIDATION_ERROR", "Заповніть логін, ПІБ та пароль.");

            if (login.Trim().Length < 3)
                throw new ApiException("VALIDATION_ERROR", "Логін має містити щонайменше 3 символи.");

            if (password.Length < 6)
                throw new ApiException("VALIDATION_ERROR", "Пароль має містити щонайменше 6 символів.");

            if (password != confirmPassword)
                throw new ApiException("PASSWORD_MISMATCH", "Паролі не збігаються.");

            var request = new
            {
                command = "register",
                login = login.Trim(),
                fullName = fullName.Trim(),
                password
            };

            await SendCommandAsync(request);
            return true;
        }

        public async Task LogoutAsync()
        {
            if (!string.IsNullOrWhiteSpace(Token))
            {
                try
                {
                    await SendCommandAsync(new
                    {
                        command = "logout",
                        token = Token
                    });
                }
                catch (ApiException ex) when (ex.Code == "UNAUTHORIZED")
                {
                    // Сесія вже недійсна
                }
            }

            ClearSession();
        }

        public async Task<List<BusRouteEntity>> SearchRoutesAsync(string fromCity, string toCity, DateTime? date)
        {
            if (fromCity == toCity)
                throw new ApiException("ROUTE_ERROR", "Місце відправлення та прибуття не можуть збігатися.");

            string? formattedDate = date?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

            var request = new
            {
                command = "searchroutes",
                token = Token,
                fromCity,
                toCity,
                date = formattedDate
            };

            JsonElement? dataEl = await SendCommandAsync(request);
            if (dataEl is not { ValueKind: JsonValueKind.Array })
                return new List<BusRouteEntity>();

            var dtos = JsonSerializer.Deserialize<List<ClientRouteInfoDto>>(dataEl.Value.GetRawText(), JsonOptions)
                       ?? new List<ClientRouteInfoDto>();

            return dtos.Select(MapToEntity).ToList();
        }

        public async Task<List<SeatItemEntity>> GetSeatsForRouteAsync(BusRouteEntity route)
        {
            var request = new
            {
                command = "getseats",
                token = Token,
                routeId = route.RouteId
            };

            JsonElement? dataEl = await SendCommandAsync(request);
            if (dataEl is not { ValueKind: JsonValueKind.Object and not JsonValueKind.Null })
                return new List<SeatItemEntity>();

            var dto = JsonSerializer.Deserialize<ClientSeatsResponseDto>(dataEl.Value.GetRawText(), JsonOptions);
            if (dto == null)
                return new List<SeatItemEntity>();

            if (dto.Route != null)
            {
                route.FreeSeats = dto.Route.FreeSeatsCount;
            }

            return dto.Seats.Select(s => new SeatItemEntity
            {
                SeatNumber = s.SeatNumber,
                IsOccupied = s.IsOccupied,
                IsSelected = false
            }).ToList();
        }

        public async Task<decimal> BookTicketsAsync(BusRouteEntity route, List<int> seatNumbers, bool isDiscount)
        {
            if (seatNumbers.Count == 0)
                throw new ApiException("BOOKING_ERROR", "Оберіть хоча б одне вільне місце.");

            var request = new
            {
                command = "booktickets",
                token = Token,
                routeId = route.RouteId,
                seatNumbers,
                ticketType = isDiscount ? "discount" : "full"
            };

            JsonElement? dataEl = await SendCommandAsync(request);
            if (dataEl is { ValueKind: JsonValueKind.Object and not JsonValueKind.Null })
            {
                var bookingDto = JsonSerializer.Deserialize<ClientBookingResultDto>(dataEl.Value.GetRawText(), JsonOptions);
                if (bookingDto != null)
                {
                    route.FreeSeats = bookingDto.RemainingFreeSeats;
                    return bookingDto.TotalPrice;
                }
            }

            decimal unitPrice = isDiscount ? Math.Round(route.BasePrice * 0.5m, 2) : route.BasePrice;
            return Math.Round(unitPrice * seatNumbers.Count, 2);
        }

        private static BusRouteEntity MapToEntity(ClientRouteInfoDto dto)
        {
            DateTime parsedDate = DateTime.TryParseExact(
                dto.DepartureDate,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dt)
                ? dt
                : DateTime.Today;

            return new BusRouteEntity
            {
                RouteId = dto.Id,
                RouteNumber = dto.RouteCode,
                FromCity = dto.FromCity,
                ToCity = dto.ToCity,
                DepartureDate = parsedDate,
                DepartureTime = dto.DepartureTime,
                ArrivalTime = dto.ArrivalTime,
                BasePrice = dto.BasePrice,
                TotalSeats = Math.Max(dto.FreeSeatsCount, 20),
                FreeSeats = dto.FreeSeatsCount
            };
        }

        private sealed class ServerEnvelope
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("code")]
            public string Code { get; set; } = string.Empty;

            [JsonPropertyName("message")]
            public string Message { get; set; } = string.Empty;

            [JsonPropertyName("data")]
            public JsonElement? Data { get; set; }
        }

        private sealed record ClientLoginResultDto(int UserId, string Login, string FullName, string Token, string ExpiresAt);

        private sealed record ClientRouteInfoDto(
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

        private sealed record ClientSeatInfoDto(int SeatNumber, bool IsOccupied);

        private sealed record ClientSeatsResponseDto(ClientRouteInfoDto? Route, List<ClientSeatInfoDto> Seats);

        private sealed record ClientBookingResultDto(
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
    }
}