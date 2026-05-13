using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoBot_Lazar_Besic.Models
{
    public class MarketPrice
    {
        public int PriceId { get; set; }
        public int SymbolId { get; set; }
        public long Timestamp { get; set; }
        public decimal LastPrice { get; set; }
        public decimal BidPrice { get; set; }
        public decimal AskPrice { get; set; }
        public decimal Volume { get; set; }
    }
}
