namespace MemeStockTrader.Shared
{
    /// <summary>
    /// Proje genelinde kullanılan sabitler
    /// </summary>
    public static class Constants
    {
        // Network
        public const string SERVER_HOST = "127.0.0.1";
        public const int TCP_PORT = 5000;
        public const int UDP_PORT = 5001;
        public const int BROADCAST_INTERVAL_MS = 1000;  // 1 saniye
        public const int MAX_CLIENTS = 10;

        // Piyasa
        public const decimal INITIAL_BALANCE = 10000;
        public const decimal PRICE_VOLATILITY = 0.05m;  // %5 değişkenlik
        public const int RANDOM_EVENT_INTERVAL_MS = 5000; // 5 saniye

        // Hisse sembolleri
        public static readonly string[] MEME_STOCKS = { "DOGE", "HODL", "MOON", "LAMBO", "ROCKET", "DIAMOND" };

        // Trends
        public const string TREND_UP = "↑";
        public const string TREND_DOWN = "↓";
        public const string TREND_STABLE = "→";
    }
}
