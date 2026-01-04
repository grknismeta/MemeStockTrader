namespace MemeStockTrader.Shared
{
    /// <summary>
    /// Hisse senedinin temel özelliklerini tanımlar
    /// </summary>
    public class Stock
    {
        public string Symbol { get; set; }          // DOGE, HODL, vb.
        public decimal CurrentPrice { get; set; }   // Anlık fiyat
        public decimal PreviousPrice { get; set; }  // Önceki fiyat (değişim hesabı için)
        public decimal Change { get; set; }         // Fiyat değişimi
        public string Trend { get; set; }           // Trend (AI Addition: Visual indicator)
        public DateTime LastUpdate { get; set; }    // Son güncelleme zamanı

        public Stock(string symbol, decimal initialPrice)
        {
            Symbol = symbol;
            CurrentPrice = initialPrice;
            PreviousPrice = initialPrice;
            Change = 0;
            Trend = Constants.TREND_STABLE;
            LastUpdate = DateTime.Now;
        }

        public override string ToString()
        {
            string changeStr = Change >= 0 ? $"+{Change:F2}" : $"{Change:F2}";
            return $"{Symbol,-6} | ${CurrentPrice:F2,-10} | {changeStr,-8} | {Trend}";
        }
    }
}
