using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoBot_Lazar_Besic.Models
{
    public class Trade
    {
        public int TradeId { get; set; }
        public int SymbolId { get; set; }
        public string Side { get; set; } // "Buy" ili "Sell"
        public decimal Quantity { get; set; }
        public decimal EntryPrice { get; set; }
        public decimal ExitPrice { get; set; }
        public long OpenTime { get; set; }
        public long CloseTime { get; set; }
        public decimal Profit { get; set; }
    }
}
