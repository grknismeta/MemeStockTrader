using System.Net;
using System.Net.Sockets;
using MemeStockTrader.Shared;

namespace MemeStockTrader.Client
{
    /// <summary>
    /// Trader Uygulaması - Gerçek zamanlı fiyat takibi ve işlem yapma
    /// TCP: Komut gönderi ve cevap alma
    /// UDP: Canlı fiyat bilgisi alma
    /// </summary>
    public class TraderClient
    {
        private TcpClient _tcpClient;
        private UdpClient _udpClient;
        private StreamReader _tcpReader;
        private StreamWriter _tcpWriter;
        private bool _isConnected;
        private Dictionary<string, Stock> _stockPrices;

        public TraderClient()
        {
            _tcpClient = new TcpClient();
            _udpClient = new UdpClient();
            _isConnected = false;
            _stockPrices = new Dictionary<string, Stock>();
        }

        /// <summary>
        /// Sunucuya bağlan
        /// </summary>
        public bool Connect()
        {
            try
            {
                _tcpClient.Connect(Constants.SERVER_HOST, Constants.TCP_PORT);
                _tcpReader = new StreamReader(_tcpClient.GetStream());
                _tcpWriter = new StreamWriter(_tcpClient.GetStream());
                _tcpWriter.AutoFlush = true;
                _isConnected = true;

                Console.WriteLine($"[CLIENT] Sunucuya bağlandı: {Constants.SERVER_HOST}:{Constants.TCP_PORT}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Bağlantı hatası: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// UDP üzerinden fiyat güncellemelerini dinle
        /// </summary>
        public void StartListeningPrices()
        {
            Thread priceListenerThread = new Thread(() =>
            {
                try
                {
                    IPEndPoint broadcastEndPoint = new IPEndPoint(IPAddress.Any, Constants.UDP_PORT);
                    _udpClient.Client.Bind(broadcastEndPoint);

                    while (_isConnected)
                    {
                        byte[] data = _udpClient.Receive(ref broadcastEndPoint);
                        string priceData = System.Text.Encoding.UTF8.GetString(data);
                        UpdatePrices(priceData);
                    }
                }
                catch (Exception ex)
                {
                    if (_isConnected)
                        Console.WriteLine($"[ERROR] Fiyat alma hatası: {ex.Message}");
                }
            });

            priceListenerThread.IsBackground = true;
            priceListenerThread.Start();
        }

        /// <summary>
        /// Gelen fiyat verisini işle
        /// </summary>
        private void UpdatePrices(string priceData)
        {
            try
            {
                // Format: DOGE:0.25:+0.01|HODL:15.50:-0.25
                string[] stocks = priceData.Split('|');

                foreach (string stockData in stocks)
                {
                    string[] parts = stockData.Split(':');
                    if (parts.Length >= 3)
                    {
                        string symbol = parts[0];
                        if (decimal.TryParse(parts[1], out decimal price) &&
                            decimal.TryParse(parts[2], out decimal change))
                        {
                            if (!_stockPrices.ContainsKey(symbol))
                                _stockPrices[symbol] = new Stock(symbol, price);

                            _stockPrices[symbol].CurrentPrice = price;
                            _stockPrices[symbol].Change = change;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Fiyat işleme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// TCP üzerinden sunucudan cevap oku
        /// </summary>
        public void StartListeningServer()
        {
            Thread serverListenerThread = new Thread(() =>
            {
                try
                {
                    while (_isConnected)
                    {
                        string response = _tcpReader.ReadLine();
                        if (string.IsNullOrEmpty(response))
                            break;

                        // Sunucu mesajlarını göster
                        Console.WriteLine($"\n[SERVER] {response}");
                        Console.Write(">> ");
                    }
                }
                catch (Exception ex)
                {
                    if (_isConnected)
                        Console.WriteLine($"[ERROR] Sunucu dinleme hatası: {ex.Message}");
                }
            });

            serverListenerThread.IsBackground = true;
            serverListenerThread.Start();
        }

        /// <summary>
        /// Komutu sunucuya gönder
        /// </summary>
        public void SendCommand(string command)
        {
            try
            {
                if (_isConnected)
                {
                    _tcpWriter.WriteLine(command);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Komut gönderme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Fiyat paneli göster
        /// </summary>
        public void DisplayPricePanel()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║         MEME STOCK TRADER - CİVEL FİYAT BANDI         ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("SİMBOL    │ FİYAT      │ DEĞİŞİM");
            Console.WriteLine("──────────┼────────────┼──────────");

            foreach (var stock in _stockPrices.Values.OrderBy(s => s.Symbol))
            {
                string changeStr = stock.Change >= 0 ? "+" : "";
                changeStr += stock.Change.ToString("F2");

                string color = stock.Change >= 0 ? "🟢" : "🔴";
                Console.WriteLine($"{stock.Symbol,-10}│ ${stock.CurrentPrice,9:F2} │ {changeStr,6} {color}");
            }

            Console.WriteLine();
            Console.WriteLine("─────────────────────────────────────────────────────────");
            Console.Write(">> ");
        }

        /// <summary>
        /// İnteraktif komut döngüsü
        /// </summary>
        public void RunInteractive()
        {
            StartListeningServer();
            StartListeningPrices();

            Console.WriteLine("\n[CLIENT] Sunucu mesajlarını bekleyiniz...\n");
            Thread.Sleep(500);

            while (_isConnected)
            {
                try
                {
                    // Fiyat panelini periyodik olarak güncelle
                    DisplayPricePanel();

                    if (Console.KeyAvailable)
                    {
                        string input = Console.ReadLine();
                        if (string.IsNullOrEmpty(input))
                            continue;

                        if (input.ToUpper() == "LOGOUT")
                        {
                            SendCommand(input);
                            Disconnect();
                            break;
                        }

                        SendCommand(input);
                        Thread.Sleep(300);
                    }
                    else
                    {
                        Thread.Sleep(100);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Bağlantıyı kes
        /// </summary>
        public void Disconnect()
        {
            _isConnected = false;
            try
            {
                _tcpReader?.Close();
                _tcpWriter?.Close();
                _tcpClient?.Close();
                _udpClient?.Close();
            }
            catch { }
            Console.WriteLine("[CLIENT] Sunucudan ayrıldınız.");
        }
    }
}
