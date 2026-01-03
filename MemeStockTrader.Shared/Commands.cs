namespace MemeStockTrader.Shared
{
    /// <summary>
    /// Client'tan Server'a gönderilen komutları tanımlar
    /// </summary>
    public static class Commands
    {
        public const string LOGIN = "LOGIN";           // LOGIN username
        public const string BUY = "BUY";               // BUY symbol quantity
        public const string SELL = "SELL";             // SELL symbol quantity
        public const string PORTFOLIO = "PORTFOLIO";   // PORTFOLIO
        public const string LOGOUT = "LOGOUT";         // LOGOUT
        public const string HELP = "HELP";             // HELP
    }

    /// <summary>
    /// Server'dan Client'e gönderilen cevap mesajları
    /// </summary>
    public static class ServerMessages
    {
        public const string LOGIN_SUCCESS = "LOGIN_SUCCESS";
        public const string LOGIN_FAILED = "LOGIN_FAILED";
        public const string ORDER_EXECUTED = "ORDER_EXECUTED";
        public const string ORDER_REJECTED = "ORDER_REJECTED";
        public const string PORTFOLIO_UPDATE = "PORTFOLIO_UPDATE";
        public const string MARKET_CRASH = "MARKET_CRASH";
        public const string MARKET_RALLY = "MARKET_RALLY";
        public const string UNKNOWN_COMMAND = "UNKNOWN_COMMAND";
    }
}
