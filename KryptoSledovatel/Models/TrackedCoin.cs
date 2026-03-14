using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace KryptoSledovatel.Models
{
    public class TrackedCoin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CoinId { get; set; } //type

        public string Symbol { get; set; } // Btc, else

        public bool IsActive { get; set; } = true;

        public List<CoinPriceLog> PriceLogs { get; set; } = new List<CoinPriceLog>();
    }
}