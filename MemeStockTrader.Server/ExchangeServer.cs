using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using MemeStockTrader.Shared;

namespace MemeStockTrader.Server
{
    public class ExchangeServer
    {
        private TcpListener? _tcpListener;
        private UdpClient? _udpClient;
        private Dictionary<string, Stock> _marketData;
        private Dictionary<string, ClientHandler> _connectedClients;
        private Random _random;
        private bool _isRunning;
        private Dictionary<string, decimal> _initialPrices;

        public Dictionary<string, Stock> MarketData => _marketData;

        public ExchangeServer()
        {
            _marketData = new Dictionary<string, Stock>();
            _connectedClients = new Dictionary<string, ClientHandler>();
            _random = new Random();
            _initialPrices = new Dictionary<string, decimal>
            {
                { "DOGE", 0.25m },
                { "HODL", 15.50m },
                { "MOON", 100.00m },
                { "LAMBO", 250000.00m },
                { "ROCKET", 50.00m },
                { "DIAMOND", 1000.00m }
            };

            foreach (var symbol in Constants.MEME_STOCKS)
            {
                decimal price = _initialPrices.ContainsKey(symbol) ? _initialPrices[symbol] : 10.00m;
                _marketData[symbol] = new Stock(symbol, price);
            }
        }

        public void Start()
        {
            _tcpListener = new TcpListener(IPAddress.Any, Constants.TCP_PORT);
            _udpClient = new UdpClient();
            _udpClient.EnableBroadcast = true;
            _isRunning = true;

            _tcpListener.Start();
            Console.WriteLine($"[SERVER] TCP Listening on port {Constants.TCP_PORT}...");
            Console.WriteLine($"[SERVER] UDP Broadcast on port {Constants.UDP_PORT}...");

            Thread tcpThread = new Thread(AcceptTcpConnections);
            tcpThread.IsBackground = true;
            tcpThread.Start();

            Thread marketThread = new Thread(UpdatePricesAndBroadcast);
            marketThread.IsBackground = true;
            marketThread.Start();
            
            Console.WriteLine("[SERVER] Market is OPEN. Press 'Q' to quit.");

            while (_isRunning)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.Q)
                    {
                        Shutdown();
                    }
                }
                Thread.Sleep(100);
            }
        }

        private void AcceptTcpConnections()
        {
            try
            {
                while (_isRunning && _tcpListener != null)
                {
                    TcpClient client = _tcpListener.AcceptTcpClient();
                    Console.WriteLine("[SERVER] New client connected.");
                    
                    ClientHandler handler = new ClientHandler(client, this);
                    
                    // Note: We'll add to _connectedClients after successful login in a real app,
                    // but for simplicity here we assume handling starts immediately.
                    Thread clientThread = new Thread(handler.HandleClient);
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                if (_isRunning) Console.WriteLine($"[ERROR] AcceptTcpConnections: {ex.Message}");
            }
        }

        private void UpdatePricesAndBroadcast()
        {
            IPEndPoint broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, Constants.UDP_PORT);

            try
            {
                while (_isRunning)
                {
                    StringBuilder broadcastMsg = new StringBuilder();

                    lock (_marketData) // Simple lock for thread safety
                    {
                        foreach (var stock in _marketData.Values)
                        {
                            // Random Walk
                            stock.PreviousPrice = stock.CurrentPrice;
                            decimal changePercent = (decimal)((_random.NextDouble() - 0.5) * 2 * (double)Constants.PRICE_VOLATILITY);
                            changePercent *= 0.2m; // Reduce base volatility

                            // Market Events (1% chance per tick)
                            if (_random.NextDouble() < 0.01)
                            {
                                bool isRally = _random.NextDouble() > 0.5;
                                decimal eventMagnitude = (decimal)(_random.NextDouble() * 0.2) + 0.1m; // 10-30% move

                                if (isRally)
                                {
                                    changePercent += eventMagnitude;
                                    Console.WriteLine($"[MARKET] {stock.Symbol} TO THE MOON! 🚀 (+{eventMagnitude:P0})");
                                }
                                else
                                {
                                    changePercent -= eventMagnitude;
                                    Console.WriteLine($"[MARKET] {stock.Symbol} CRASHING! 📉 (-{eventMagnitude:P0})");
                                }
                            }

                            stock.CurrentPrice *= (1 + changePercent);
                            stock.CurrentPrice = Math.Max(stock.CurrentPrice, 0.01m);
                            stock.Change = stock.CurrentPrice - stock.PreviousPrice;
                            stock.LastUpdate = DateTime.Now;
                            
                            // Update Trend
                            if (stock.Change > 0) stock.Trend = stock.Change > stock.PreviousPrice * 0.1m ? "🚀" : Constants.TREND_UP; // Super up
                            else if (stock.Change < 0) stock.Trend = stock.Change < -stock.PreviousPrice * 0.1m ? "💀" : Constants.TREND_DOWN; // Super down
                            else stock.Trend = Constants.TREND_STABLE;

                            // Format: SYMBOL:PRICE:CHANGE:TREND
                            broadcastMsg.Append($"{stock.Symbol}:{stock.CurrentPrice:F2}:{stock.Change:F2}:{stock.Trend}|");
                        }
                    }

                    // Remove last pipe
                    if (broadcastMsg.Length > 0) broadcastMsg.Length--;

                    byte[] data = Encoding.UTF8.GetBytes(broadcastMsg.ToString());
                    if (_udpClient != null)
                        _udpClient.Send(data, data.Length, broadcastEndPoint);

                    Thread.Sleep(Constants.BROADCAST_INTERVAL_MS);
                }
            }
            catch (Exception ex)
            {
                if (_isRunning) Console.WriteLine($"[ERROR] UpdatePricesAndBroadcast: {ex.Message}");
            }
        }

        public void Shutdown()
        {
            _isRunning = false;
            _tcpListener.Stop();
            _udpClient.Close();
            Console.WriteLine("[SERVER] Server shutting down...");
        }

        // ProcessOrder could be added here for centralized order logic
        // For this iteration, we might let ClientHandler handle simple logic or callback here
        public void BroadcastToAll(string message)
        {
            // TODO: Implement broadcasting to all connected TCP clients if needed
        }
    }
}
