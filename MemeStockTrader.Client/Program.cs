using MemeStockTrader.Client;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
Console.WriteLine("║           MEME STOCK TRADER - TRADER UYGULAMASI            ║");
Console.WriteLine("║                                                            ║");
Console.WriteLine("║  İşlem Yap: BUY DOGE 10                                   ║");
Console.WriteLine("║  Portföy Gör: PORTFOLIO                                   ║");
Console.WriteLine("║  Çıkış: LOGOUT                                            ║");
Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

TraderClient client = new TraderClient();

if (client.Connect())
{
    client.RunInteractive();
}
else
{
    Console.WriteLine("Sunucuya bağlanılamadı. Lütfen sunucunun çalışıyor olduğundan emin olun.");
}
