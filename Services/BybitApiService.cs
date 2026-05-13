using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CryptoTradingPlatform.Services
{
    public class BybitApiService
    {
        // HttpClient pravimo samo jednom i koristimo ga za sve zahteve (najbolja praksa)
        private static readonly HttpClient client = new HttpClient();

        // Osnovni URL za Bybit V5 API
        private const string BaseUrl = "https://api.bybit.com/v5/market";

        /// <summary>
        /// Metoda za preuzimanje trenutnih cena (Tickers) za određeni valutni par (npr. BTCUSDT)
        /// </summary>
        public async Task<string> GetTickerPriceAsync(string symbol)
        {
            // Gradimo pun URL, npr: https://api.bybit.com/v5/market/tickers?category=spot&symbol=BTCUSDT
            string url = $"{BaseUrl}/tickers?category=spot&symbol={symbol}";

            try
            {
                // Šaljemo GET zahtev asinhrono
                HttpResponseMessage response = await client.GetAsync(url);

                // Proveravamo da li je status 200 OK
                response.EnsureSuccessStatusCode();

                // Čitamo odgovor kao string (ovo će biti JSON format)
                string jsonResponse = await response.Content.ReadAsStringAsync();

                // Vraćamo sirov JSON string nazad
                return jsonResponse;
            }
            catch (Exception ex)
            {
                // U slučaju greške (nema interneta, API pao), ispisujemo grešku
                return $"Greška prilikom preuzimanja cene: {ex.Message}";
            }
        }

        /// <summary>
        /// Metoda za preuzimanje istorijskih podataka (sveća) za grafikon.
        /// Interval može biti npr. "60" (za 1 sat), "15" (za 15 minuta), "D" (za 1 dan).
        /// </summary>
        public async Task<string> GetKlinesAsync(string symbol, string interval)
        {
            // Gradimo URL za kline endpoint (istorija)
            string url = $"{BaseUrl}/kline?category=spot&symbol={symbol}&interval={interval}";

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string jsonResponse = await response.Content.ReadAsStringAsync();
                return jsonResponse;
            }
            catch (Exception ex)
            {
                return $"Greška prilikom preuzimanja istorije: {ex.Message}";
            }
        }
    }
}