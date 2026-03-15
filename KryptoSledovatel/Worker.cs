using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using KryptoSledovatel.Data;
using System.Linq;

namespace KryptoSledovatel
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProvider _serviceProvider;

        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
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

                    if (activeCoins.Count == 0)
                    {
                        _logger.LogWarning("No new krypto in the db");
                    }
                    else
                    {
                        _logger.LogInformation($"Find {activeCoins.Count}  db coins.");
                    }
                }
                await Task.Delay(10000, stoppingToken); //10sec
            }
        }

    }
}
