using KryptoSledovatel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using KryptoSledovatel.Data;
using System.Linq;
using KryptoSledovatel.Models;
using System;

IHost host = Host.CreateDefaultBuilder(args) //Host Create
    .ConfigureServices(services =>
    {
        services.AddDbContext<AppDbContext>(); //register db

        services.AddHttpClient(); //register http

        services.AddHostedService<Worker>(); //register motor
    })
    .Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Ha teljesen üres a TrackedCoins tábla, adunk hozzá egyet
    if (!db.TrackedCoins.Any())
    {
        db.TrackedCoins.Add(new TrackedCoin
        {
            CoinId = "bitcoin",
            Symbol = "BTC",
            IsActive = true
        });

        db.SaveChanges(); // Elmentjük az SQL-be!
        Console.WriteLine("\n---> [RENDSZER] Bitcoin sikeresen hozzáadva az adatbázishoz! <---\n");
    }
}
// --- ÚJ RÉSZ VÉGE ---

await host.RunAsync(); // Ez már megvan neked