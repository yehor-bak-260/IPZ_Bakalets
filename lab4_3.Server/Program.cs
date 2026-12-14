using System.Text;
using lab4_3.Server.Data;
using lab4_3.Server.Network;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const int port = 5055;
var dbPath = Path.Combine(AppContext.BaseDirectory, "app.db");
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite($"Data Source={dbPath}")
    .Options;

await using (var initDb = new AppDbContext(options))
{
    await DbSeeder.SeedAsync(initDb);
}

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var server = new TcpServer(port, options);
await server.RunAsync(cts.Token);