using System.Net;
using System.Net.Sockets;
using MemeStockTrader.Shared;

#pragma warning disable CS8618
namespace MemeStockTrader.Server
{
  /// <summary>
  /// Borsa Sunucusu - Tüm ticari işlemleri ve piyasa simulasyonunu yönetir
  /// TCP: Alım-satım emirleri
  /// UDP: Canlı fiyat yayını
  /// </summary>
  public class ExchangeServer
  {
    private TcpListener? _tcpListener;
    private UdpClient? _udpClient;
    private Dictionary<string, Stock> _marketData;
    private Dictionary<string, ClientHandler> _connectedClients;
    private Random _random;
    private bool _isRunning;

    public ExchangeServer()
    {
      _marketData = new Dictionary<string, Stock>();
      _connectedClients = new Dictionary<string, ClientHandler>();
      _random = new Random();
      _isRunning = false;

      InitializeMarketData();
    }

    /// <summary>
    /// Hisse senetlerini başlangıç fiyatlarıyla yükler
    /// </summary>
    private void InitializeMarketData()
    {
      _marketData["DOGE"] = new Stock("DOGE", 0.25m);
      _marketData["HODL"] = new Stock("HODL", 15.50m);
      _marketData["MOON"] = new Stock("MOON", 8.75m);
      _marketData["LAMBO"] = new Stock("LAMBO", 120.00m);
      _marketData["ROCKET"] = new Stock("ROCKET", 45.30m);
      _marketData["DIAMOND"] = new Stock("DIAMOND", 99.99m);

      Console.WriteLine("[EXCHANGE] Hisse senetleri yüklendi.");
    }

    /// <summary>
    /// Sunucuyu başlatır
    /// </summary>
    public void Start()
    {
      _isRunning = true;

      // TCP Listener başlat
      _tcpListener = new TcpListener(IPAddress.Parse(Constants.SERVER_HOST), Constants.TCP_PORT);
      _tcpListener.Start(Constants.MAX_CLIENTS);
      Console.WriteLine($"[EXCHANGE] TCP Sunucu başladı: {Constants.SERVER_HOST}:{Constants.TCP_PORT}");

      // UDP Client başlat (Broadcast için)
      _udpClient = new UdpClient();
      Console.WriteLine($"[EXCHANGE] UDP Broadcast hazır: {Constants.SERVER_HOST}:{Constants.UDP_PORT}");

      // TCP kabul thread'i başlat
      Thread tcpAcceptThread = new Thread(AcceptTcpConnections);
      tcpAcceptThread.IsBackground = true;
      tcpAcceptThread.Start();

      // Piyasa fiyat güncelleme thread'i başlat
      Thread priceUpdateThread = new Thread(UpdatePricesAndBroadcast);
      priceUpdateThread.IsBackground = true;
      priceUpdateThread.Start();

      // Rastgele piyasa olayları thread'i başlat
      Thread eventThread = new Thread(GenerateMarketEvents);
      eventThread.IsBackground = true;
      eventThread.Start();

      // Ana loop
      Console.WriteLine("\n[EXCHANGE] Sunucu çalışıyor. Çıkmak için 'Q' tuşuna basınız.\n");
      while (_isRunning)
      {
        if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
        {
          Shutdown();
        }
        Thread.Sleep(100);
      }
    }

    /// <summary>
    /// Gelen TCP bağlantılarını kabul eder
    /// </summary>
    private void AcceptTcpConnections()
    {
      while (_isRunning)
      {
        try
        {
          TcpClient client = _tcpListener.AcceptTcpClient();
          string clientId = Guid.NewGuid().ToString().Substring(0, 8);

          ClientHandler handler = new ClientHandler(client, clientId, this);
          _connectedClients[clientId] = handler;

          Thread clientThread = new Thread(() => handler.HandleClient());
          clientThread.IsBackground = true;
          clientThread.Start();

          Console.WriteLine($"[EXCHANGE] Yeni bağlantı: {clientId}");
        }
        catch (Exception ex)
        {
          if (_isRunning)
            Console.WriteLine($"[ERROR] TCP kabul hatası: {ex.Message}");
        }
      }
    }

    /// <summary>
    /// Fiyatları güncelleyip UDP üzerinden yayınlar (1 saniyede bir)
    /// </summary>
    private void UpdatePricesAndBroadcast()
    {
      while (_isRunning)
      {
        try
        {
          // Random Walk algoritması: Fiyatları rastgele değiştir
          foreach (var stock in _marketData.Values)
          {
            stock.PreviousPrice = stock.CurrentPrice;
            decimal changePercent = (decimal)((_random.NextDouble() - 0.5) * 2 * 0.05);
            stock.CurrentPrice *= (1 + changePercent);
            stock.CurrentPrice = Math.Max(stock.CurrentPrice, 0.01m);
            stock.Change = stock.CurrentPrice - stock.PreviousPrice;
            stock.LastUpdate = DateTime.Now;
          }

          // UDP Broadcast: Canlı fiyatları tüm ağa yayın
          BroadcastPrices();

          Thread.Sleep(Constants.BROADCAST_INTERVAL_MS);
        }
        catch (Exception ex)
        {
          Console.WriteLine($"[ERROR] Fiyat güncelleme hatası: {ex.Message}");
        }
      }
    }

    /// <summary>
    /// UDP üzerinden fiyatları yayınlar
    /// </summary>
    private void BroadcastPrices()
    {
      try
      {
        string priceData = string.Join("|", _marketData.Values.Select(s => $"{s.Symbol}:{s.CurrentPrice:F2}:{(s.Change >= 0 ? "+" : "")}{s.Change:F2}"));
        byte[] data = System.Text.Encoding.UTF8.GetBytes(priceData);

        IPEndPoint broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, Constants.UDP_PORT);
        _udpClient.Send(data, data.Length, broadcastEndPoint);
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[ERROR] Broadcast hatası: {ex.Message}");
      }
    }

    /// <summary>
    /// Rastgele piyasa olayları oluştur (Market Crash, Rally vb.)
    /// </summary>
    private void GenerateMarketEvents()
    {
      while (_isRunning)
      {
        try
        {
          Thread.Sleep(Constants.RANDOM_EVENT_INTERVAL_MS);

          if (_random.NextDouble() < 0.3) // %30 olasılıkla olay oluş
          {
            string[] events = { "MARKET_CRASH: Piyasa çöküşü! ⚠️", "MARKET_RALLY: Piyasa yükselişi! 🚀" };
            string eventMessage = events[_random.Next(events.Length)];

            Console.WriteLine($"[MARKET EVENT] {eventMessage}");

            // Tüm clientlere bildir
            foreach (var client in _connectedClients.Values)
            {
              try
              {
                client.SendMessage(eventMessage);
              }
              catch { }
            }
          }
        }
        catch (Exception ex)
        {
          Console.WriteLine($"[ERROR] Event üretme hatası: {ex.Message}");
        }
      }
    }

    /// <summary>
    /// Bir işlem emrini işle
    /// </summary>
    public Order ProcessOrder(Order order)
    {
      try
      {
        if (!_marketData.ContainsKey(order.Symbol))
        {
          order.Status = OrderStatus.REJECTED;
          order.Message = $"Hisse '{order.Symbol}' bulunamadı.";
          return order;
        }

        Stock stock = _marketData[order.Symbol];
        order.ExecutionPrice = stock.CurrentPrice;

        if (order.Type == OrderType.BUY)
        {
          if (order.ExecutionPrice * order.Quantity <= 0.01m) // Bakiye kontrolü gerçek client'ta yapılacak
          {
            order.Status = OrderStatus.REJECTED;
            order.Message = "Yetersiz bakiye.";
          }
          else
          {
            order.Status = OrderStatus.EXECUTED;
            order.Message = $"Alım başarılı: {order.Quantity} x {order.Symbol} @ ${order.ExecutionPrice:F2}";
          }
        }
        else if (order.Type == OrderType.SELL)
        {
          order.Status = OrderStatus.EXECUTED;
          order.Message = $"Satış başarılı: {order.Quantity} x {order.Symbol} @ ${order.ExecutionPrice:F2}";
        }

        Console.WriteLine($"[ORDER] {order}");
        return order;
      }
      catch (Exception ex)
      {
        order.Status = OrderStatus.REJECTED;
        order.Message = $"İşlem hatası: {ex.Message}";
        return order;
      }
    }

    /// <summary>
    /// Piyasa verilerini döndür
    /// </summary>
    public Dictionary<string, Stock> GetMarketData()
    {
      return _marketData;
    }

    /// <summary>
    /// Client'ı bağlantıdan çıkar
    /// </summary>
    public void DisconnectClient(string clientId)
    {
      _connectedClients.Remove(clientId);
      Console.WriteLine($"[EXCHANGE] Bağlantı sonlandırıldı: {clientId}");
    }

    /// <summary>
    /// Sunucuyu kapat
    /// </summary>
    public void Shutdown()
    {
      _isRunning = false;
      _tcpListener?.Stop();
      _udpClient?.Close();
      Console.WriteLine("\n[EXCHANGE] Sunucu kapatılıyor...");
      System.Environment.Exit(0);
    }
  }
}
