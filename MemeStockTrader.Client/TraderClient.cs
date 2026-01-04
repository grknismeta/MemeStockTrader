using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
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
        private Queue<string> _recentMessages = new Queue<string>();
        private const int MAX_MESSAGES = 10;
        private object _lock = new object();

        private TcpClient _tcpClient;
        private UdpClient _udpClient;
        private StreamReader? _tcpReader;
        private StreamWriter? _tcpWriter;
        private bool _isConnected;
        private Dictionary<string, Stock> _stockPrices;



        public bool Connect()
        {
            try
            {
                _tcpClient.Connect(Constants.SERVER_HOST, Constants.TCP_PORT);
                _tcpReader = new StreamReader(_tcpClient.GetStream());
                _tcpWriter = new StreamWriter(_tcpClient.GetStream());
                _tcpWriter.AutoFlush = true;
                _isConnected = true;

                AddLog($"[CLIENT] Connected to {Constants.SERVER_HOST}:{Constants.TCP_PORT}");
                return true;
            }
            catch (Exception ex)
            {
                AddLog($"[ERROR] Connection failed: {ex.Message}");
                return false;
            }
        }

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
                    AddLog($"[ERROR] Price Listener: {ex.Message}");
                }
            });

            priceListenerThread.IsBackground = true;
            priceListenerThread.Start();
        }

        private void UpdatePrices(string priceData)
        {
            try
            {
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
                            
                            if (parts.Length >= 4)
                            {
                                _stockPrices[symbol].Trend = parts[3];
                            }
                        }
                    }
                }
            }
            catch { }
        }

        public void StartListeningServer()
        {
            Thread serverListenerThread = new Thread(() =>
            {
                try
                {
                    while (_isConnected && _tcpReader != null)
                    {
                        string? response = _tcpReader.ReadLine();
                        if (string.IsNullOrEmpty(response))
                            break;

                        AddLog($"[SERVER] {response}");
                    }
                }
                catch (Exception ex)
                {
                    AddLog($"[ERROR] Server listener error: {ex.Message}");
                }
            });

            serverListenerThread.IsBackground = true;
            serverListenerThread.Start();
        }

        public void SendCommand(string command)
        {
            try
            {
                if (_isConnected && _tcpWriter != null)
                {
                    _tcpWriter.WriteLine(command);
                    AddLog($"[ME] {command}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"[ERROR] Send failed: {ex.Message}");
            }
        }



        // Compact Layout Constants
        private int _tableStartRow = 3;
        private int _logStartRow = 10;
        private int _inputRow = 17;

        // Dynamic Width Layout Constants
        private const int CONSOLE_WIDTH = 60; 
        private const int RIGHT_BORDER_COL = CONSOLE_WIDTH - 1; 

        public TraderClient()
        {
            _tcpClient = new TcpClient();
            _udpClient = new UdpClient();
            _isConnected = false;
            _stockPrices = new Dictionary<string, Stock>();
            
            try 
            {
                if (OperatingSystem.IsWindows() && Console.WindowWidth < CONSOLE_WIDTH + 2)
                {
                    Console.WindowWidth = CONSOLE_WIDTH + 5;
                    Console.BufferWidth = Math.Max(Console.BufferWidth, CONSOLE_WIDTH + 5);
                }
            } catch { }
        }

        public void DrawStaticLayout()
        {
            Console.Clear();
            
            // Header
            string topBorder = "╔" + new string('═', CONSOLE_WIDTH - 2) + "╗";
            string bottomBorder = "\n╚" + new string('═', CONSOLE_WIDTH - 2) + "╝";
            
            string title = " MEME STOCK TRADER - MEME'S ";
            // Center or Left align title? User showed:
            // ╔══════ MEME STOCK TRADER - MEME'S ════════════════════════════╗
            // "╔══════ " (7 chars) -> Title -> Fill
            // 7 + Title(26) = 33.
            // Fill = 60 - 33 - 1(╗) = 26
            
            string topTitle = "╔══════" + title + new string('═', CONSOLE_WIDTH - 7 - title.Length - 1) + "╗";

            Console.WriteLine(topTitle);
            
            // Columns: Symbol(10) | Price(10) | Change(9) | Trend(25)
            // Total: 2(Left) + 10 + 1(Sep) + 10 + 1(Sep) + 9 + 1(Sep) + 25 + 1(Right) = 60
            
            // Header Content
            // SYMBOL     (10)
            //  PRICE     (10)
            //  CHANGE    (9)
            //  TREND...  (25)
            
            string h1 = "SYMBOL    "; // 10
            string h2 = " PRICE    "; // 10
            string h3 = " CHANGE  ";  // 9
            string h4 = " TREND                   "; // 25
            
            string tableHeader = "║ " + h1 + "│" + h2 + "│" + h3 + "│" + h4 + "║";
            // Check length: 2 + 10 + 1 + 10 + 1 + 9 + 1 + 25 + 1 = 60. Correct.

            // Separator
            string separator = "║ " + new string('─', 10) + "┼" + new string('─', 10) + "┼" + new string('─', 9) + "┼" + new string('─', 25) + "║";

            Console.WriteLine(tableHeader);
            Console.WriteLine(separator);
            
            for(int i=0; i<6; i++) DrawRow(string.Empty, _tableStartRow + i);

            // Event Log Header
            string logTitle = " [ EVENT LOG ] ";
            // ║ ───────────────── [ EVENT LOG ] ─────────────────────────║
            // "║ " (2)
            // "─────────────────" (17)
            // Title (15)
            // Remaining = 60 - 2 - 17 - 15 - 1 = 25
            
            string eventLogLine = "\n║ " + new string('─', 17) + logTitle + new string('─', CONSOLE_WIDTH - 19 - logTitle.Length - 1) + "║";

            Console.WriteLine(eventLogLine); 
            
            for (int i = 0; i < 6; i++) DrawRow(string.Empty, _logStartRow + i);
            
            Console.WriteLine(bottomBorder);
            
            SafeSetCursorPosition(0, _inputRow);
            Console.Write("COMMAND >> ");
        }

        private void DrawRow(string content, int row)
        {
            SafeSetCursorPosition(0, row);
            
            if (string.IsNullOrEmpty(content))
            {
                // Draw empty row with borders
                Console.Write("║" + new string(' ', CONSOLE_WIDTH - 2) + "║");
            }
            else
            {
                // Content line
                // "║ " + content + " ║" logic?
                // No, caller provides formatted line usually.
                // But UpdateMarketDisplay provides specific logic. 
                // Let's assume content INCLUDES the borders or we build it here?
                // Existing UpdateMarketDisplay builds: $"{stock.Symbol,-10}│..." 
                // which is just the inner part.
                // Wait, existing DrawRow added "║ " at start and "║" at end.
                
                string lineStart = "║ "; // 2 chars
                // We need to print `lineStart + content`.
                // Then pad until 59, then print ║
                
                Console.Write(lineStart + content);
                
                // Calculate current position length
                // content length might vary with emojis.
                // Safest is to calculate characters and assume simple width for padding
                // OR Write ║ at hardcoded position.
                
                int charsWritten = 2 + content.Length; 
                // Note: Emojis = 2 chars in string, 2 cols on screen.
                // So charsWritten ~ matches cols.
                
                int padding = RIGHT_BORDER_COL - charsWritten;
                if (padding > 0) Console.Write(new string(' ', padding));
                
                SafeSetCursorPosition(RIGHT_BORDER_COL, row);
                Console.Write("║");
            }
        }

        private void SafeSetCursorPosition(int left, int top)
        {
            try
            {
                if (top < Console.BufferHeight && left < Console.BufferWidth)
                    Console.SetCursorPosition(left, top);
            }
            catch { }
        }

        public void UpdateMarketDisplay()
        {
            if (_stockPrices.Count == 0)
            {
                DrawRow("   WAITING FOR MARKET DATA...", _tableStartRow);
                return;
            }

            lock (_lock)
            {
                int row = _tableStartRow;
                var stocks = _stockPrices.Values.OrderBy(s => s.Symbol).ToList();
                
                foreach (var stock in stocks)
                {
                    if (row >= _tableStartRow + 6) break; // Limit rows
                    
                    string changeStr = stock.Change >= 0 ? "+" : "";
                    changeStr += stock.Change.ToString("F2");

                    string color = stock.Change >= 0 ? "🟢" : "🔴";
                    string trendIcon = stock.Trend == Constants.TREND_UP ? "🚀" : 
                                       stock.Trend == Constants.TREND_DOWN ? "📉" : 
                                       stock.Trend == "🚀" ? "🚀" : 
                                       stock.Trend == "💀" ? "💀" : "➖";

                    // Columns: 10 | 10 | 9 | 25
                    // Symbol: -10
                    // Price: " $ " + Price(7) ?
                    // Let's match User: " $ 1146,77 " -> 10 chars?
                    // "$ 1146,77" is 9 chars. Space padding.
                    // Let's format price to maximize space or strict align.
                    // stock.CurrentPrice.ToString("F2") -> "1146.77" (7)
                    // "$ " + "1146.77" -> 9. 
                    
                    // Col 1: Symbol (10)
                    string col1 = stock.Symbol.Length > 10 ? stock.Symbol.Substring(0,10) : stock.Symbol.PadRight(10);
                    
                    // Col 2: Price (10)
                    // Try to align nicely. "$ 123.45"
                    string pStr = $"$ {stock.CurrentPrice:F2}"; 
                    string col2 = pStr.Length > 10 ? pStr.Substring(0,10) : pStr.PadLeft(10);
                    
                    // Col 3: Change (9)
                    // "-12.34 🔴"
                    // "-12.34" + " " + "🔴"
                    // "🔴" is 2 chars.
                    // So we have 9 - 2 - 1 = 6 chars for number.
                    string cVal = changeStr; // "+2.71"
                    if (cVal.Length > 6) cVal = cVal.Substring(0,6);
                    string col3 = $"{cVal,6} {color}"; // 6+1+2 = 9
                    
                    // Col 4: Trend (25)
                    // " 🚀"
                    string col4 = $" {trendIcon}";
                    
                    // Construct line
                    string line = $"{col1}│{col2}│{col3}│{col4}";
                    DrawRow(line, row);
                    row++;
                }
                // Clear remaining rows
                 for (int i = row; i < _tableStartRow + 6; i++)
                    DrawRow("", i);
            }
        }

        public void UpdateLogDisplay()
        {
            lock (_lock)
            {
                // Clear area first? No, DrawRow overwrites.
                int row = _logStartRow;
                var msgs = _recentMessages.ToArray();
                
                // We show 6 lines.
                // msgs might have more, limited by MAX_MESSAGES=10.
                // We show last 6.
                
                // If we want detailed wrapping, we should support a viewing window or just show last N lines.
                // Assuming simple static list: show last 6 lines of generated content.
                // But _recentMessages contains full strings.
                
                // Let's just draw them.
                for(int i=0; i<6; i++)
                {
                   int idx = i + Math.Max(0, msgs.Length - 6);
                   if (idx < msgs.Length)
                       DrawRow(msgs[idx], _logStartRow + i);
                   else
                       DrawRow("", _logStartRow + i); // Clear empty lines
                }
            }
        }

        public void RunInteractive()
        {
            StartListeningServer();
            StartListeningPrices();

            AddLog("Waiting for server...");
            Thread.Sleep(500);

            DrawStaticLayout();

            string currentInput = "";

            while (_isConnected)
            {
                try
                {
                    // 1. Refresh Data Zones
                    bool cursorVisible = true;
                    if (OperatingSystem.IsWindows()) cursorVisible = Console.CursorVisible;
                    
                    try { Console.CursorVisible = false; } catch { }
                    
                    UpdateMarketDisplay();
                    UpdateLogDisplay();
                    
                    // 2. Restore Cursor to Input Position
                    SafeSetCursorPosition(11 + currentInput.Length, _inputRow);
                    try { Console.CursorVisible = true; } catch { }

                    // 3. Handle Input
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        
                        if (key.Key == ConsoleKey.Enter)
                        {
                            if (!string.IsNullOrWhiteSpace(currentInput))
                            {
                                if (currentInput.ToUpper() == "LOGOUT")
                                {
                                    SendCommand(currentInput);
                                    Disconnect();
                                    break;
                                }
                                SendCommand(currentInput);
                            }
                            currentInput = "";
                            // Clear input line
                            SafeSetCursorPosition(11, _inputRow);
                            Console.Write(new string(' ', CONSOLE_WIDTH - 15));
                            SafeSetCursorPosition(11, _inputRow);
                        }
                        else if (key.Key == ConsoleKey.Backspace)
                        {
                            if (currentInput.Length > 0)
                            {
                                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                                // visual backspace
                                Console.Write("\b \b");
                            }
                        }
                        else if (key.Key != ConsoleKey.Tab) // Ignore some keys
                        {
                            currentInput += key.KeyChar;
                            Console.Write(key.KeyChar);
                        }
                    }
                    else
                    {
                        Thread.Sleep(50); // Faster loop for responsive typing
                    }
                }
                catch
                {
                    // Silent catch
                }
            }
        }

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
            Console.WriteLine("\n[CLIENT] Disconnected.");
        }
    
        private void AddLog(string message)
        {
            lock (_lock)
            {
                // Format: [HH:mm:ss] message
                string timePrefix = $"[{DateTime.Now:HH:mm:ss}] ";
                string fullMsg = timePrefix + message;
                
                // Wrap logic
                // Max content width = CONSOLE_WIDTH - 4 (borders + spaces) = 56
                const int MAX_WIDTH = CONSOLE_WIDTH - 4;
                
                if (fullMsg.Length <= MAX_WIDTH)
                {
                    _recentMessages.Enqueue(fullMsg);
                }
                else
                {
                    // Split
                    int parsed = 0;
                    while (parsed < fullMsg.Length)
                    {
                        int len = Math.Min(MAX_WIDTH, fullMsg.Length - parsed);
                        string chunk = fullMsg.Substring(parsed, len);
                        _recentMessages.Enqueue(chunk);
                        parsed += len;
                    }
                }

                while (_recentMessages.Count > MAX_MESSAGES)
                    _recentMessages.Dequeue();
            }
        }
    }
}
