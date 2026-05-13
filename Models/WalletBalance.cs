using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoBot_Lazar_Besic.Models
{
    public class WalletBalance
    {
        public int BalanceId { get; set; }
        public string Asset { get; set; } // npr. "USDT", "BTC"
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public long Timestamp { get; set; }
    }
}
