using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoBot_Lazar_Besic.Models
{
    public class Symbol
    {
        public int SymbolId { get; set; }
        public string SymbolName { get; set; }
        public string BaseAsset { get; set; }
        public string QuoteAsset { get; set; }
    }
}
