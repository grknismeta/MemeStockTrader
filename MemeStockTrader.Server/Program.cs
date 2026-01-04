using System;
using MemeStockTrader.Server;

namespace MemeStockTrader.Server
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           MEME STOCK TRADER - BIST (MEME) SUNUCUSU         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");

            ExchangeServer server = new ExchangeServer();
            server.Start();
        }
    }
}
