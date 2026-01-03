namespace MemeStockTrader.Shared
{
  /// <summary>
  /// Trader'ın portföyünü temsil eder
  /// </summary>
  public class Portfolio
  {
    public string ClientId { get; set; }
    public string Username { get; set; }
    public decimal Balance { get; set; }        // Nakit bakiye
    public Dictionary<string, int> Holdings { get; set; }  // Symbol -> Adet

    public Portfolio(string clientId, string username, decimal initialBalance = 10000)
    {
      ClientId = clientId;
      Username = username;
      Balance = initialBalance;
      Holdings = new Dictionary<string, int>();
    }

    public bool CanBuy(decimal pricePerShare, int quantity)
    {
      return Balance >= (pricePerShare * quantity);
    }

    public bool CanSell(string symbol, int quantity)
    {
      return Holdings.ContainsKey(symbol) && Holdings[symbol] >= quantity;
    }

    public void AddHolding(string symbol, int quantity)
    {
      if (!Holdings.ContainsKey(symbol))
        Holdings[symbol] = 0;
      Holdings[symbol] += quantity;
    }

    public void RemoveHolding(string symbol, int quantity)
    {
      if (Holdings.ContainsKey(symbol))
      {
        Holdings[symbol] -= quantity;
        if (Holdings[symbol] <= 0)
          Holdings.Remove(symbol);
      }
    }

    public override string ToString()
    {
      string holdingsStr = Holdings.Count > 0
          ? string.Join(", ", Holdings.Select(h => $"{h.Key}:{h.Value}"))
          : "Boş";
      return $"[{Username}] Bakiye: ${Balance:F2} | Portföy: {holdingsStr}";
    }
  }
}
