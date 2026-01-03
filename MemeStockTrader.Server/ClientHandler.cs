using System.Net.Sockets;
using MemeStockTrader.Shared;

#pragma warning disable CS8618
namespace MemeStockTrader.Server
{
  /// <summary>
  /// Bağlı olan her client'ı ayrı bir thread'de yönetir
  /// </summary>
  public class ClientHandler
  {
    private TcpClient _tcpClient;
    private string _clientId;
    private string? _username;
    private Portfolio? _portfolio;
    private ExchangeServer _server;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private bool _isConnected;
    private int _nextOrderId = 1;

    public ClientHandler(TcpClient tcpClient, string clientId, ExchangeServer server)
    {
      _tcpClient = tcpClient;
      _clientId = clientId;
      _server = server;
      _isConnected = true;
      _reader = new StreamReader(_tcpClient.GetStream());
      _writer = new StreamWriter(_tcpClient.GetStream());
      if (_writer != null) _writer.AutoFlush = true;
    }

    /// <summary>
    /// Client'ı işle (TCP üzerinden komut alıp cevap gönder)
    /// </summary>
    public void HandleClient()
    {
      try
      {
        SendMessage("=== MEME STOCK TRADER ===\nHoş geldiniz! LOGIN username ile başlayınız.");

        while (_isConnected)
        {
          string command = _reader.ReadLine();
          if (string.IsNullOrEmpty(command))
            break;

          ProcessCommand(command.Trim());
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[ERROR] Client hatası ({_clientId}): {ex.Message}");
      }
      finally
      {
        Disconnect();
      }
    }

    /// <summary>
    /// Komutu işle
    /// </summary>
    private void ProcessCommand(string command)
    {
      try
      {
        string[] parts = command.Split(' ');
        string cmd = parts[0].ToUpper();

        switch (cmd)
        {
          case Commands.LOGIN:
            HandleLogin(parts);
            break;
          case Commands.BUY:
            HandleBuy(parts);
            break;
          case Commands.SELL:
            HandleSell(parts);
            break;
          case Commands.PORTFOLIO:
            HandlePortfolio();
            break;
          case Commands.HELP:
            HandleHelp();
            break;
          case Commands.LOGOUT:
            Disconnect();
            break;
          default:
            SendMessage($"{ServerMessages.UNKNOWN_COMMAND}: '{cmd}'");
            break;
        }
      }
      catch (Exception ex)
      {
        SendMessage($"HATA: {ex.Message}");
      }
    }

    /// <summary>
    /// LOGIN komutu işle
    /// </summary>
    private void HandleLogin(string[] parts)
    {
      if (parts.Length < 2)
      {
        SendMessage("KULLANIM: LOGIN <username>");
        return;
      }

      _username = parts[1];
      _portfolio = new Portfolio(_clientId, _username, Constants.INITIAL_BALANCE);

      SendMessage($"{ServerMessages.LOGIN_SUCCESS}: {_username} olarak giriş yaptınız. Bakiye: ${_portfolio.Balance:F2}");
      SendMessage("Komutlar: BUY <SYMBOL> <ADET> | SELL <SYMBOL> <ADET> | PORTFOLIO | HELP | LOGOUT");
    }

    /// <summary>
    /// BUY komutu işle
    /// </summary>
    private void HandleBuy(string[] parts)
    {
      if (_portfolio == null)
      {
        SendMessage("Önce LOGIN yapmanız gerekir.");
        return;
      }

      if (parts.Length < 3 || !int.TryParse(parts[2], out int quantity))
      {
        SendMessage("KULLANIM: BUY <SYMBOL> <ADET>");
        return;
      }

      string symbol = parts[1].ToUpper();
      var marketData = _server.GetMarketData();

      if (!marketData.ContainsKey(symbol))
      {
        SendMessage($"{ServerMessages.ORDER_REJECTED}: Hisse '{symbol}' bulunamadı.");
        return;
      }

      decimal cost = marketData[symbol].CurrentPrice * quantity;
      if (!_portfolio.CanBuy(marketData[symbol].CurrentPrice, quantity))
      {
        SendMessage($"{ServerMessages.ORDER_REJECTED}: Yetersiz bakiye. Gerekli: ${cost:F2}, Mevcut: ${_portfolio.Balance:F2}");
        return;
      }

      // Order oluştur
      Order order = new Order
      {
        OrderId = _nextOrderId++,
        ClientId = _clientId,
        Symbol = symbol,
        Type = OrderType.BUY,
        Quantity = quantity
      };

      Order executed = _server.ProcessOrder(order);

      if (executed.Status == OrderStatus.EXECUTED)
      {
        _portfolio.Balance -= cost;
        _portfolio.AddHolding(symbol, quantity);
        SendMessage($"{ServerMessages.ORDER_EXECUTED}: {executed.Message}");
      }
      else
      {
        SendMessage($"{ServerMessages.ORDER_REJECTED}: {executed.Message}");
      }
    }

    /// <summary>
    /// SELL komutu işle
    /// </summary>
    private void HandleSell(string[] parts)
    {
      if (_portfolio == null)
      {
        SendMessage("Önce LOGIN yapmanız gerekir.");
        return;
      }

      if (parts.Length < 3 || !int.TryParse(parts[2], out int quantity))
      {
        SendMessage("KULLANIM: SELL <SYMBOL> <ADET>");
        return;
      }

      string symbol = parts[1].ToUpper();

      if (!_portfolio.CanSell(symbol, quantity))
      {
        SendMessage($"{ServerMessages.ORDER_REJECTED}: Bu sembolde {quantity} adet hisseye sahip değilsiniz.");
        return;
      }

      var marketData = _server.GetMarketData();
      decimal revenue = marketData[symbol].CurrentPrice * quantity;

      Order order = new Order
      {
        OrderId = _nextOrderId++,
        ClientId = _clientId,
        Symbol = symbol,
        Type = OrderType.SELL,
        Quantity = quantity
      };

      Order executed = _server.ProcessOrder(order);

      if (executed.Status == OrderStatus.EXECUTED)
      {
        _portfolio.Balance += revenue;
        _portfolio.RemoveHolding(symbol, quantity);
        SendMessage($"{ServerMessages.ORDER_EXECUTED}: {executed.Message}");
      }
      else
      {
        SendMessage($"{ServerMessages.ORDER_REJECTED}: {executed.Message}");
      }
    }

    /// <summary>
    /// PORTFOLIO komutu işle
    /// </summary>
    private void HandlePortfolio()
    {
      if (_portfolio == null)
      {
        SendMessage("Önce LOGIN yapmanız gerekir.");
        return;
      }

      SendMessage($"{ServerMessages.PORTFOLIO_UPDATE}:\n{_portfolio}");
    }

    /// <summary>
    /// HELP komutu işle
    /// </summary>
    private void HandleHelp()
    {
      SendMessage(@"
MEME STOCK TRADER - Komut Yardımı:
=====================================
LOGIN <username>        - Sisteme giriş yapın
BUY <SYMBOL> <ADET>     - Hisse satın alın
SELL <SYMBOL> <ADET>    - Hisse satın
PORTFOLIO               - Portföyünüzü görüntüleyin
HELP                    - Bu yardımı göster
LOGOUT                  - Çıkış yapın

Mevcut Hisse Sembolleri: DOGE, HODL, MOON, LAMBO, ROCKET, DIAMOND
");
    }

    /// <summary>
    /// Client'e mesaj gönder
    /// </summary>
    public void SendMessage(string message)
    {
      try
      {
        _writer.WriteLine(message);
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[ERROR] Mesaj gönderme hatası ({_clientId}): {ex.Message}");
      }
    }

    /// <summary>
    /// Bağlantıyı kes
    /// </summary>
    private void Disconnect()
    {
      _isConnected = false;
      try
      {
        _reader?.Close();
        _writer?.Close();
        _tcpClient?.Close();
      }
      catch { }
      _server.DisconnectClient(_clientId);
    }
  }
}
