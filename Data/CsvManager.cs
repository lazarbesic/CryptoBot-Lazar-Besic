using CryptoBot_Lazar_Besic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CryptoBot_Lazar_Besic.Data
{
    public class CsvManager
    {
        // Metoda za učitavanje Simbola iz CSV-a
        public static List<Symbol> LoadSymbols(string path)
        {
            var symbols = new List<Symbol>();

            // Provera da li fajl postoji pre nego što pokušamo da ga čitamo
            if (!File.Exists(path))
            {
                return symbols; // Vraća praznu listu ako fajla nema
            }

            var lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++) // i=1 jer preskačemo header (zaglavlje)
            {
                var parts = lines[i].Split(',');

                // Ako je red prazan, preskoči ga
                if (parts.Length < 4) continue;

                symbols.Add(new Symbol
                {
                    SymbolId = int.Parse(parts[0]),
                    SymbolName = parts[1],
                    BaseAsset = parts[2],
                    QuoteAsset = parts[3]
                });
            }
            return symbols;
        }

        // Metoda za čuvanje Simbola u CSV
        public static void SaveSymbols(string path, List<Symbol> symbols)
        {
            var lines = new List<string>
            {
                "SymbolId,SymbolName,BaseAsset,QuoteAsset" // Zaglavlje mora biti u prvom redu
            };

            foreach (var s in symbols)
            {
                lines.Add($"{s.SymbolId},{s.SymbolName},{s.BaseAsset},{s.QuoteAsset}");
            }

            File.WriteAllLines(path, lines);
        }
    }
}
