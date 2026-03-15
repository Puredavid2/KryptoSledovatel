using Microsoft.EntityFrameworkCore;
using KryptoSledovatel.Models;

namespace KryptoSledovatel.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TrackedCoin> TrackedCoins { get; set; } //ermek

        public DbSet<CoinPriceLog> CoinPriceLogs { get; set; } //naplo

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=krypto.db"); //db file use
        }


    }
}
