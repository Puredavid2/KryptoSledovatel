using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using KryptoSledovatel.Data;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using KryptoSledovatel.Models;

namespace KryptoSledovatel
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger; //logging
        private readonly IServiceProvider _serviceProvider; //the service
        private readonly IHttpClientFactory _httpClientFactory; //factory for clien
        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _httpClientFactory = httpClientFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Kryptoslefovatel Motor Starts: {time}", DateTimeOffset.Now);
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("NewTurnStarts..");
                using (var scope = _serviceProvider.CreateScope())
                { //scope for datas to work in
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var activeCoins = dbContext.TrackedCoins.Where(c => c.IsActive).ToList();

                    if (activeCoins.Count > 0)
                    {
                        var httpClient = _httpClientFactory.CreateClient();
                        httpClient.DefaultRequestHeaders.Add("User-Agent", "KryptoSledovatel_Bot_v1");
                        _logger.LogWarning("No new krypto in the db");
                        foreach (var coin in activeCoins)
                        {
                            try
                            {
                                string url = $"https://api.coingecko.com/api/v3/simple/price?ids={coin.CoinId}&vs_currencies=usd";

                                var response = await httpClient.GetAsync(url, stoppingToken);
                                response.EnsureSuccessStatusCode();
                                string jsonString = await response.Content.ReadAsStringAsync(stoppingToken);

                                using var document = JsonDocument.Parse(jsonString);
                                decimal currentPrice = document.RootElement.GetProperty(coin.CoinId).GetProperty("usd").GetDecimal();

                                _logger.LogInformation($">>> Done {coin.Symbol} price now: {currentPrice} USD");
                                var log = new CoinPriceLog
                                {
                                    TrackedCoinId = coin.Id,
                                    Price = currentPrice,
                                    IsSuccess = true
                                };
                                dbContext.CoinPriceLogs.Add(log);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"Error a {coin.Symbol} call errormessage : {ex.Message}");
                                dbContext.CoinPriceLogs.Add(new CoinPriceLog { TrackedCoinId = coin.Id, IsSuccess = false, ErrorMessage = ex.Message });
                            }
                            await dbContext.SaveChangesAsync(stoppingToken);

                        }
                    }
                    
                }
                await Task.Delay(15000, stoppingToken); //10sec
            }
        }

    }
}
