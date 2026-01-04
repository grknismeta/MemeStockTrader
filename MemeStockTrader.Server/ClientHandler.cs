using System;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using MemeStockTrader.Shared;

namespace MemeStockTrader.Server
{
    public class ClientHandler
    {
        private TcpClient _tcpClient;
        private ExchangeServer _server;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private bool _isConnected;
        private Portfolio? _portfolio;
        private string? _username;

        public ClientHandler(TcpClient client, ExchangeServer server)
        {
            _tcpClient = client;
            _server = server;
            _isConnected = true;
        }

        public void HandleClient()
        {
            try
            {
                NetworkStream stream = _tcpClient.GetStream();
                _reader = new StreamReader(stream);
                _writer = new StreamWriter(stream);
                _writer.AutoFlush = true;

                SendMessage("WELCOME to MemeStockTrader! Please LOGIN <username>.");

                while (_isConnected)
                {
                    string? command = _reader.ReadLine();
                    if (command == null) break;

                    ProcessCommand(command);
                }
            }
            catch (IOException)
            {
                // Client disconnected
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ClientHandler: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private void ProcessCommand(string commandLine)
        {
            string[] parts = commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;

            string command = parts[0].ToUpper();

            switch (command)
            {
                case "LOGIN":
                    HandleLogin(parts);
                    break;
                case "BUY":
                    HandleBuy(parts);
                    break;
                case "SELL":
                    HandleSell(parts);
                    break;
                case "PORTFOLIO":
                    HandlePortfolio();
                    break;
                case "LOGOUT":
                    SendMessage("GOODBYE!");
                    Disconnect();
                    break;
                case "HELP":
                     SendMessage("COMMANDS: LOGIN <user>, BUY <symbol> <qty>, SELL <symbol> <qty>, PORTFOLIO, LOGOUT");
                     break;
                default:
                    SendMessage($"UNKNOWN COMMAND: {command}");
                    break;
            }
        }

        private void HandleLogin(string[] parts)
        {
            if (parts.Length < 2)
            {
                SendMessage("ERROR: Usage: LOGIN <username>");
                return;
            }

            _username = parts[1];
            // Use username as clientId for simplicity in this demo
            _portfolio = new Portfolio(Guid.NewGuid().ToString(), _username, Constants.INITIAL_BALANCE);
            
            SendMessage($"LOGIN_SUCCESS: Welcome {_username}. Balance: ${_portfolio.Balance}");
            Console.WriteLine($"[SERVER] User logged in: {_username}");
        }

        private void HandleBuy(string[] parts)
        {
            if (_portfolio == null)
            {
                SendMessage("ERROR: Please LOGIN first.");
                return;
            }

            if (parts.Length < 3)
            {
                SendMessage("ERROR: Usage: BUY <symbol> <qty>");
                return;
            }

            string symbol = parts[1].ToUpper();
            if (!int.TryParse(parts[2], out int qty) || qty <= 0)
            {
                SendMessage("ERROR: Invalid quantity.");
                return;
            }

            if (!_server.MarketData.ContainsKey(symbol))
            {
                SendMessage($"ERROR: Symbol {symbol} not found.");
                return;
            }

            decimal price = _server.MarketData[symbol].CurrentPrice;
            decimal cost = price * qty;

            if (_portfolio.Balance >= cost)
            {
                _portfolio.Balance -= cost;
                _portfolio.AddHolding(symbol, qty);
                SendMessage($"ORDER_EXECUTED: BOUGHT {qty} {symbol} @ ${price:F2}. Remaining: ${_portfolio.Balance:F2}");
                Console.WriteLine($"[TRADE] {_username} BOUGHT {qty} {symbol}");
            }
            else
            {
                SendMessage($"REJECTED: Insufficient funds. Cost: ${cost:F2}, Balance: ${_portfolio.Balance:F2}");
            }
        }

        private void HandleSell(string[] parts)
        {
             if (_portfolio == null)
            {
                SendMessage("ERROR: Please LOGIN first.");
                return;
            }

            if (parts.Length < 3)
            {
                SendMessage("ERROR: Usage: SELL <symbol> <qty>");
                return;
            }

            string symbol = parts[1].ToUpper();
            if (!int.TryParse(parts[2], out int qty) || qty <= 0)
            {
                SendMessage("ERROR: Invalid quantity.");
                return;
            }

            if (!_server.MarketData.ContainsKey(symbol))
            {
                SendMessage($"ERROR: Symbol {symbol} not found.");
                return;
            }

            int currentQty = _portfolio.Holdings.ContainsKey(symbol) ? _portfolio.Holdings[symbol] : 0;
            if (currentQty >= qty)
            {
                decimal price = _server.MarketData[symbol].CurrentPrice;
                decimal revenue = price * qty;
                
                _portfolio.RemoveHolding(symbol, qty);
                _portfolio.Balance += revenue;
                
                SendMessage($"ORDER_EXECUTED: SOLD {qty} {symbol} @ ${price:F2}. Start spending! Balance: ${_portfolio.Balance:F2}");
                Console.WriteLine($"[TRADE] {_username} SOLD {qty} {symbol}");
            }
            else
            {
                SendMessage($"REJECTED: Insufficient holdings. You have {currentQty} {symbol}.");
            }
        }

         private void HandlePortfolio()
        {
            if (_portfolio == null)
            {
                SendMessage("ERROR: Please LOGIN first.");
                return;
            }

            SendMessage($"PORTFOLIO: ${_portfolio.Balance:F2} Cash");
            foreach(var holding in _portfolio.Holdings)
            {
                if(holding.Value > 0)
                {
                    // Calculate current value if we want, but for now just qty
                    SendMessage($" - {holding.Key}: {holding.Value}");
                }
            }
        }

        private void SendMessage(string message)
        {
            try
            {
                if (_isConnected) _writer.WriteLine(message);
            }
            catch
            {
                Disconnect();
            }
        }

        private void Disconnect()
        {
            _isConnected = false;
            try { _tcpClient.Close(); } catch { }
            // Console.WriteLine("[SERVER] Client disconnected.");
        }
    }
}
