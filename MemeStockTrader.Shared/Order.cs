namespace MemeStockTrader.Shared
{
    /// <summary>
    /// Alım-satım emrini temsil eder
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public string ClientId { get; set; }
        public string Symbol { get; set; }
        public OrderType Type { get; set; }         // BUY veya SELL
        public int Quantity { get; set; }
        public decimal ExecutionPrice { get; set; }
        public OrderStatus Status { get; set; }     // PENDING, EXECUTED, REJECTED
        public DateTime CreatedAt { get; set; }
        public string Message { get; set; }         // Başarı/hata mesajı

        public Order()
        {
            ClientId = string.Empty;
            Symbol = string.Empty;
            Message = string.Empty;
            CreatedAt = DateTime.Now;
            Status = OrderStatus.PENDING;
        }

        public override string ToString()
        {
            return $"[{OrderId}] {Type} {Quantity} {Symbol} @ ${ExecutionPrice:F2} - {Status}";
        }
    }

    public enum OrderType
    {
        BUY,
        SELL
    }

    public enum OrderStatus
    {
        PENDING,
        EXECUTED,
        REJECTED
    }
}
