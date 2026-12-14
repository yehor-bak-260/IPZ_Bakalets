using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using lab4_3.Server.Data;
using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Network;

public sealed class TcpServer
{
    private const int MaxRequestBytes = 65536; // 64 КБ
    private readonly int _port;
    private readonly DbContextOptions<AppDbContext> _dbOptions;

    public TcpServer(int port, DbContextOptions<AppDbContext> dbOptions)
    {
        _port = port;
        _dbOptions = dbOptions;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        var listener = new TcpListener(IPAddress.Any, _port);
        listener.Start();
        Console.WriteLine($"[TCP] Сервер продажу автобусних квитків запущено на порту {_port}...");

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(ct);
                _ = Task.Run(() => HandleClientAsync(client, ct), ct);
            }
        }
        catch (OperationCanceledException)
        {
            // Коректне завершення роботи сервера
        }
        finally
        {
            listener.Stop();
            Console.WriteLine("[TCP] Сервер зупинено.");
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using var tcpClient = client;
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

        ServerResponse response;

        try
        {
            var stream = tcpClient.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 4096, leaveOpen: true);

            char[] buffer = new char[MaxRequestBytes + 1];
            int totalRead = 0;
            bool foundNewLine = false;

            while (totalRead < MaxRequestBytes)
            {
                int read = await reader.ReadAsync(buffer.AsMemory(totalRead, 1), timeoutCts.Token);
                if (read == 0)
                    break;

                if (buffer[totalRead] == '\n')
                {
                    foundNewLine = true;
                    break;
                }

                totalRead++;
            }

            if (totalRead >= MaxRequestBytes && !foundNewLine)
            {
                response = ServerResponse.Fail("PAYLOAD_TOO_LARGE", "Розмір запиту перевищує допустимий ліміт 64 КБ.");
            }
            else
            {
                var rawJson = new string(buffer, 0, totalRead).Trim('\r', '\n', ' ');
                if (string.IsNullOrEmpty(rawJson))
                {
                    response = ServerResponse.Fail("BAD_REQUEST", "Порожній запит.");
                }
                else
                {
                    var req = JsonSerializer.Deserialize<ClientRequest>(rawJson);
                    if (req is null || string.IsNullOrWhiteSpace(req.Command))
                    {
                        response = ServerResponse.Fail("BAD_REQUEST", "Некоректний JSON або відсутнє поле 'command'.");
                    }
                    else
                    {
                        await using var db = new AppDbContext(_dbOptions);
                        var dispatcher = new CommandDispatcher(db);
                        response = await dispatcher.DispatchAsync(req);
                        Console.WriteLine($"[CMD] '{req.Command}' -> {response.Code} ({response.Message})");
                    }
                }
            }
        }
        catch (JsonException)
        {
            response = ServerResponse.Fail("INVALID_JSON", "Помилка розбору JSON-запиту.");
        }
        catch (OperationCanceledException)
        {
            response = ServerResponse.Fail("TIMEOUT", "Перевищено час очікування запиту.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERR] Непередбачена помилка: {ex.Message}");
            response = ServerResponse.Fail("INTERNAL_ERROR", "Внутрішня помилка сервера під час обробки запиту.");
        }

        try
        {
            var payload = Encoding.UTF8.GetBytes(response.ToJson() + "\n");
            await tcpClient.GetStream().WriteAsync(payload, ct);
            await tcpClient.GetStream().FlushAsync(ct);
        }
        catch
        {
            // Клієнт міг закрити з'єднання раніше
        }
    }
}