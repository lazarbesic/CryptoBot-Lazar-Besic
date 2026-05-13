using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CryptoTradingPlatform.Services;
using Newtonsoft.Json;

namespace CryptoBot_Lazar_Besic
{
    public partial class Form1 : Form
    {
        private BybitApiService apiService = new BybitApiService();
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // Obaveštavamo korisnika da je proces počeo
            richTextBox1.Text = "Učitavam podatke sa Bybit platforme, molim sačekajte...";

            // Pozivamo metodu koju smo napravili u Koraku 6 i prosleđujemo "BTCUSDT"
            string jsonResult = await apiService.GetTickerPriceAsync("BTCUSDT");

            // Pretvaramo sirov JSON string u C# dinamički objekat
            dynamic data = JsonConvert.DeserializeObject(jsonResult);

            // Bybit pakuje podatke u strukturu: result -> list -> prvi element -> lastPrice
            string lastPrice = data.result.list[0].lastPrice;

            // Ispisujemo lepo formatiranu poruku
            richTextBox1.Text = $"Trenutna cena Bitcoina je: {lastPrice} USDT";
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "Učitavam istorijske podatke (Klines), molim sačekajte...";

            // Preuzimamo podatke za BTCUSDT, interval "60" znači sveće od 60 minuta (1 sat)
            string jsonResult = await apiService.GetKlinesAsync("BTCUSDT", "60");

            try
            {
                // Pretvaramo JSON u dinamički objekat
                dynamic data = JsonConvert.DeserializeObject(jsonResult);

                // data.result.list sadrži sve istorijske sveće. 
                // Indeks [0] je najnovija (trenutna) sveća, indeks [1] je prethodna itd.
                var latestCandle = data.result.list[0];

                // Prema Bybit dokumentaciji, redosled u nizu je: 
                // [0]=timestamp, [1]=open, [2]=high, [3]=low, [4]=close, [5]=volume
                string open = latestCandle[1];
                string high = latestCandle[2];
                string low = latestCandle[3];
                string close = latestCandle[4];

                // Formatiramo lep ispis
                richTextBox1.Text = "NAJNOVIJA SVEĆA (Interval: 1 sat)\n";
                richTextBox1.Text += "-----------------------------------\n";
                richTextBox1.Text += $"Početna cena (Open):  {open}\n";
                richTextBox1.Text += $"Najviša cena (High):  {high}\n";
                richTextBox1.Text += $"Najniža cena (Low):   {low}\n";
                richTextBox1.Text += $"Zatvorena cena (Close): {close}\n";
            }
            catch (Exception ex)
            {
                // Ako dođe do greške (npr. pogrešan JSON), ispisaće se ovde
                richTextBox1.Text = "Došlo je do greške u parsiranju: \n" + ex.Message;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Proveravamo da li je tajmer već upaljen
            if (timer1.Enabled)
            {
                timer1.Stop(); // Gasimo bota
                button3.Text = "Pokreni Bota"; // Menjamo tekst na dugmetu
                richTextBox1.Text = "Bot je zaustavljen.\n" + richTextBox1.Text;
            }
            else
            {
                timer1.Start(); // Palimo bota
                button3.Text = "Zaustavi Bota";
                richTextBox1.Text = "Bot je POKRENUT! Pratim cene na svakih 5 sekundi...\n\n";
            }
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                // Bot traži trenutnu cenu
                string jsonResult = await apiService.GetTickerPriceAsync("BTCUSDT");
                dynamic data = JsonConvert.DeserializeObject(jsonResult);
                string lastPrice = data.result.list[0].lastPrice;

                // Uzimamo trenutno vreme sa tvog računara (Sati:Minuti:Sekunde)
                string vreme = DateTime.Now.ToString("HH:mm:ss");

                // Ispisujemo novo očitavanje na VRH tekstualnog polja, a staro ostaje ispod
                richTextBox1.Text = $"[{vreme}] BTCUSDT: {lastPrice} USDT\n" + richTextBox1.Text;
            }
            catch (Exception ex)
            {
                // U slučaju da internet pukne na sekundu, ne želimo da program padne
                richTextBox1.Text = $"[{DateTime.Now.ToString("HH:mm:ss")}] Greška u komunikaciji...\n" + richTextBox1.Text;
            }
        }
    }
}
