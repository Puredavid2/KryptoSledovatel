using System;
using System.ComponentModel.DataAnnotations;

namespace KryptoSledovatel.Models
{
    public class CoinPriceLog
    {
        [Key]
        public int Id { get; set; }

        public int TrackedCoinId { get; set; }

        public TrackedCoin TrackedCoin { get; set; }

        public decimal Price { get; set; }

        public DateTime CheckedAt { get; set; }

        public bool IsSuccess { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
