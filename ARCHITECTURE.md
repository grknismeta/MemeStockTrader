# MEME STOCK TRADER - Teknoloji Mimarisi

## 🏗️ Sistem Bileşenleri

### 1. SHARED LIBRARY (MemeStockTrader.Shared)
**Amaç:** Server ve Client arasında veri paylaşımı

```csharp
📦 Shared/
├─ Stock.cs              # Hisse senedi veri modeli
│  ├─ Symbol: string         (DOGE, HODL, MOON, ...)
│  ├─ CurrentPrice: decimal  (Anlık fiyat)
│  ├─ Change: decimal        (Son değişim)
│  └─ LastUpdate: DateTime   (Güncellenme zamanı)
│
├─ Order.cs              # Alım-satım emri
│  ├─ OrderId: int
│  ├─ ClientId: string
│  ├─ Symbol: string
│  ├─ Type: enum (BUY/SELL)
│  ├─ Quantity: int
│  ├─ ExecutionPrice: decimal
│  ├─ Status: enum (PENDING/EXECUTED/REJECTED)
│  └─ Message: string
│
├─ Portfolio.cs          # Trader portföyü
│  ├─ ClientId: string
│  ├─ Username: string
│  ├─ Balance: decimal    ($10,000 başlangıç)
│  ├─ Holdings: Dict<Symbol, Qty>
│  ├─ CanBuy(price, qty): bool
│  ├─ CanSell(symbol, qty): bool
│  └─ AddHolding(), RemoveHolding()
│
├─ Constants.cs          # Sabitler
│  ├─ SERVER_HOST = "127.0.0.1"
│  ├─ TCP_PORT = 5000
│  ├─ UDP_PORT = 5001
│  ├─ BROADCAST_INTERVAL_MS = 1000
│  └─ MEME_STOCKS[] = {DOGE, HODL, MOON, ...}
│
└─ Commands.cs           # Protokol mesajları
   ├─ Commands: LOGIN, BUY, SELL, PORTFOLIO, LOGOUT, HELP
   └─ ServerMessages: LOGIN_SUCCESS, ORDER_EXECUTED, ...
```

---

### 2. SERVER (MemeStockTrader.Server)
**Amaç:** Borsa merkezi - piyasa simülasyonu ve işlem yönetimi

```csharp
📦 Server/
├─ ExchangeServer.cs        # Ana sunucu sınıfı
│  │
│  ├─ 🔷 PROPERTIES
│  │  ├─ _tcpListener: TcpListener
│  │  ├─ _udpClient: UdpClient
│  │  ├─ _marketData: Dictionary<Symbol, Stock>
│  │  ├─ _connectedClients: Dictionary<ClientId, ClientHandler>
│  │  ├─ _random: Random
│  │  └─ _isRunning: bool
│  │
│  ├─ 🔧 METHODS
│  │  ├─ Start()                          # Sunucu başlat
│  │  │  ├─ InitializeMarketData()       # Hisse yükle
│  │  │  ├─ AcceptTcpConnections()       # TCP thread
│  │  │  ├─ UpdatePricesAndBroadcast()   # Price thread
│  │  │  └─ GenerateMarketEvents()       # Event thread
│  │  │
│  │  ├─ AcceptTcpConnections()           # TCP dinle (thread)
│  │  │  └─ ClientHandler oluştur
│  │  │
│  │  ├─ UpdatePricesAndBroadcast()       # Fiyat güncelle (thread)
│  │  │  ├─ Random Walk algoritması
│  │  │  └─ UDP broadcast (1 saniyede)
│  │  │
│  │  ├─ BroadcastPrices()                # UDP yayın
│  │  │  └─ Format: "DOGE:0.25:+0.01|..."
│  │  │
│  │  ├─ GenerateMarketEvents()           # Rastgele olaylar (thread)
│  │  │  └─ MARKET_CRASH / RALLY
│  │  │
│  │  ├─ ProcessOrder(order): Order      # Emri işle
│  │  │  ├─ Hisse ve fiyat kontrolü
│  │  │  ├─ ExecutionPrice ayarla
│  │  │  └─ Status EXECUTED/REJECTED
│  │  │
│  │  ├─ GetMarketData(): Dict            # Piyasa verisi ver
│  │  ├─ DisconnectClient(id)             # Client çıkar
│  │  └─ Shutdown()                       # Sunucu kapat
│  │
│  └─ 🔄 THREAD AKIŞI
│     ├─ Main:     Başlat → Döngü → 'Q' tuşu → Shutdown
│     ├─ TCP:      Sürekli yeni client kabul
│     ├─ Prices:   1 saniye aralığıyla fiyat güncelle + broadcast
│     └─ Events:   5 saniye aralığıyla rastgele olay üret
│
│
└─ ClientHandler.cs         # Per-Client işlemci (per thread)
   │
   ├─ 🔷 PROPERTIES
   │  ├─ _tcpClient: TcpClient
   │  ├─ _clientId: string (GUID-based)
   │  ├─ _username: string
   │  ├─ _portfolio: Portfolio
   │  ├─ _server: ExchangeServer (referans)
   │  ├─ _reader: StreamReader (TCP input)
   │  ├─ _writer: StreamWriter (TCP output)
   │  ├─ _isConnected: bool
   │  └─ _nextOrderId: int
   │
   ├─ 🔧 METHODS
   │  ├─ HandleClient()                   # Client döngüsü (thread)
   │  │  ├─ Hoş geldiniz mesajı
   │  │  └─ while(_isConnected): ReadLine()
   │  │
   │  ├─ ProcessCommand(command)          # Komut parse ve işle
   │  │  ├─ Command parse (BUY DOGE 10)
   │  │  └─ Switch statement
   │  │
   │  ├─ HandleLogin(parts)               # LOGIN username
   │  │  ├─ Portfolio oluştur ($10,000)
   │  │  └─ SendMessage: SUCCESS
   │  │
   │  ├─ HandleBuy(parts)                 # BUY SYMBOL QTY
   │  │  ├─ Hisse validasyonu
   │  │  ├─ Bakiye kontrolü
   │  │  ├─ Order oluştur
   │  │  ├─ Server.ProcessOrder()
   │  │  ├─ Portfolio.Balance güncelle
   │  │  └─ SendMessage: EXECUTED/REJECTED
   │  │
   │  ├─ HandleSell(parts)                # SELL SYMBOL QTY
   │  │  ├─ Holding kontrolü
   │  │  ├─ Order işle
   │  │  ├─ Balance güncelle
   │  │  └─ SendMessage
   │  │
   │  ├─ HandlePortfolio()                # PORTFOLIO
   │  │  └─ SendMessage: Portfolio göster
   │  │
   │  ├─ HandleHelp()                     # HELP
   │  │  └─ Komutlar listesi
   │  │
   │  ├─ SendMessage(msg)                 # TCP gönderi
   │  │  └─ _writer.WriteLine(msg)
   │  │
   │  └─ Disconnect()                     # Kapatma
   │     ├─ _isConnected = false
   │     └─ Close() streams ve socket
   │
   └─ 🔄 THREAD AKIŞI
      ├─ Per-client thread
      ├─ Blocking ReadLine() → Komut
      └─ SendMessage() → Cevap
```

---

### 3. CLIENT (MemeStockTrader.Client)
**Amaç:** Trader uygulaması - işlem yapma ve fiyat izleme

```csharp
📦 Client/
└─ TraderClient.cs          # Client mantığı

   ├─ 🔷 PROPERTIES
   │  ├─ _tcpClient: TcpClient          # Sunucuya TCP
   │  ├─ _udpClient: UdpClient          # UDP fiyat dinleme
   │  ├─ _tcpReader: StreamReader
   │  ├─ _tcpWriter: StreamWriter
   │  ├─ _stockPrices: Dict<Symbol, Stock>
   │  └─ _isConnected: bool
   │
   ├─ 🔧 METHODS
   │  ├─ Connect(): bool                 # Sunucuya TCP bağlan
   │  │  ├─ TcpClient.Connect()
   │  │  ├─ Stream oluştur
   │  │  └─ return true/false
   │  │
   │  ├─ StartListeningServer()          # Server dinle (thread)
   │  │  ├─ while(_isConnected):
   │  │  │  ├─ ReadLine() → Sunucu mesajı
   │  │  │  └─ Console.WriteLine()
   │  │  └─ Blocking işlem
   │  │
   │  ├─ StartListeningPrices()          # UDP dinle (thread)
   │  │  ├─ UdpClient.Receive()
   │  │  ├─ UpdatePrices() çağır
   │  │  └─ Blocking işlem
   │  │
   │  ├─ UpdatePrices(priceData)         # Fiyat parse
   │  │  ├─ "DOGE:0.25:+0.01|..." parse
   │  │  └─ _stockPrices dict güncelle
   │  │
   │  ├─ SendCommand(cmd)                # Sunucuya komut gönder
   │  │  └─ _tcpWriter.WriteLine(cmd)
   │  │
   │  ├─ DisplayPricePanel()             # Fiyat paneli göster
   │  │  ├─ Console.Clear()
   │  │  ├─ Başlık bas
   │  │  ├─ _stockPrices iterate
   │  │  │  ├─ Symbol, Price, Change
   │  │  │  └─ Renk (🟢 pozitif, 🔴 negatif)
   │  │  └─ Komut prompt
   │  │
   │  ├─ RunInteractive()                # Ana döngü
   │  │  ├─ StartListeningServer()       # Thread 1
   │  │  ├─ StartListeningPrices()       # Thread 2
   │  │  └─ while(_isConnected):
   │  │     ├─ DisplayPricePanel() (her 300ms)
   │  │     ├─ if(KeyAvailable):
   │  │     │  └─ ReadLine() → SendCommand()
   │  │     └─ Sleep(100ms)
   │  │
   │  └─ Disconnect()                    # Kapatma
   │     ├─ _isConnected = false
   │     └─ Close() streams ve sockets
   │
   └─ 🔄 THREAD AKIŞI
      ├─ Main:
      │  ├─ Connect()
      │  └─ RunInteractive() loop
      │     ├─ DisplayPricePanel() (UI)
      │     └─ if(Input) → SendCommand()
      │
      ├─ ServerListener (TCP):
      │  ├─ Blocking ReadLine()
      │  └─ ServerMessages işle
      │
      └─ PriceListener (UDP):
         ├─ Blocking Receive()
         └─ UpdatePrices() → _stockPrices
```

---

## 🌐 Network Flow

### TCP Flow (Güvenilir İşlemler)

```
CLIENT                          SERVER
  │                               │
  ├─ Connect (Port 5000)          │
  │─────────────────────────────>│
  │                               │ TcpListener.AcceptTcpClient()
  │                               │ ClientHandler thread oluştur
  │<─ Hoş geldiniz (connected)────┤
  │                               │
  ├─ "LOGIN alice"                │
  │─────────────────────────────>│ ClientHandler.HandleLogin()
  │                               ├─ Portfolio oluştur
  │                               ├─ Console.WriteLine()
  │<─ "LOGIN_SUCCESS: ..."─────────┤
  │                               │
  ├─ "BUY DOGE 10"                │
  │─────────────────────────────>│ ClientHandler.HandleBuy()
  │                               ├─ Hisse kontrol
  │                               ├─ Bakiye kontrol
  │                               ├─ Server.ProcessOrder()
  │                               │  ├─ Status = EXECUTED
  │                               │  └─ Console.WriteLine()
  │                               ├─ Portfolio.Balance güncelle
  │<─ "ORDER_EXECUTED: ..."────────┤
  │                               │
  ├─ "PORTFOLIO"                  │
  │─────────────────────────────>│ ClientHandler.HandlePortfolio()
  │<─ "PORTFOLIO_UPDATE: ..."──────┤
  │                               │
  ├─ "LOGOUT"                     │
  │─────────────────────────────>│ Disconnect()
  │                               ├─ _isConnected = false
  │                               └─ Client çıkar
  └────────────────────────────────┘
```

### UDP Flow (Broadcast Fiyatları)

```
SERVER                          ALL CLIENTS
  │
  ├─ 1. saniye
  │  UpdatePricesAndBroadcast()
  │  ├─ Random Walk: Fiyatlar güncelle
  │  └─ "DOGE:0.25:+0.01|HODL:15.50:..."
  │      │
  │      └─ Broadcast (255.255.255.255:5001)
  │          │
  │          ├────────────────────────────> C1 (UDP Receive)
  │          │                               │
  │          │                               └─> UpdatePrices()
  │          │                                   └─> _stockPrices güncelle
  │          │
  │          ├────────────────────────────> C2 (UDP Receive)
  │          │                               └─> UpdatePrices()
  │          │
  │          └────────────────────────────> C3 (UDP Receive)
  │                                          └─> UpdatePrices()
  │
  ├─ 2. saniye
  │  └─ (Aynı flow)
  │
  ├─ 5. saniye
  │  GenerateMarketEvents()
  │  └─ "MARKET_CRASH: ..." (tüm clientlere TCP)
  │      │
  │      ├─> C1 (TCP alır)
  │      ├─> C2 (TCP alır)
  │      └─> C3 (TCP alır)
  │
  └─ ...
```

---

## 🔀 Random Walk Algoritması (Fiyat Simülasyonu)

```csharp
// Her 1 saniyede bir:
foreach (var stock in _marketData.Values)
{
    // Önceki fiyatı kaydet
    stock.PreviousPrice = stock.CurrentPrice;
    
    // Rastgele yüzde hesapla (-5% ile +5%)
    decimal changePercent = 
        (decimal)((_random.NextDouble() - 0.5) * 2 * 0.05);
    
    // Yeni fiyatı hesapla
    stock.CurrentPrice *= (1 + changePercent);
    
    // Minimum fiyat kontrolü
    stock.CurrentPrice = Math.Max(stock.CurrentPrice, 0.01m);
    
    // Değişim hesapla
    stock.Change = stock.CurrentPrice - stock.PreviousPrice;
}

// Örnek:
// Eski: 0.25
// Random: -0.03 (-3%)
// Yeni: 0.25 * (1 - 0.03) = 0.2425
// Change: 0.2425 - 0.25 = -0.0075
```

---

## 📊 Order Processing Algoritması

```
Input: "BUY DOGE 10"

├─ Parse: symbol="DOGE", qty=10
├─ Validate: Hisse mevcut mi?
├─ Price: DOGE Fiyatı = $0.25
├─ Cost: 0.25 × 10 = $2.50
├─ Check: Balance >= Cost?
│  ├─ YES: Order oluştur
│  │  ├─ OrderId = ++_nextOrderId
│  │  ├─ Type = BUY
│  │  ├─ Status = PENDING → EXECUTED
│  │  └─ Server.ProcessOrder() döndür
│  └─ NO: REJECTED
├─ Update Portfolio:
│  ├─ Balance: 10000 - 2.50 = 9997.50
│  └─ Holdings[DOGE]: 0 + 10 = 10
└─ Send Response: "ORDER_EXECUTED: ..."
```

---

## 🧵 Thread Scheduling

```
Server Threads (Concurrent):
┌───────────────────────────────────────┐
│ Main Thread                           │
│  └─ Start() → Başlat & Kontrol       │
│      ├─ while(_isRunning): if(key==Q)│
│      └─ Shutdown()                   │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ TCP Accept Thread (ExchangeServer)    │
│  while(_isRunning):                   │
│   ├─ TcpListener.AcceptTcpClient()   │
│   └─ new ClientHandler thread        │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ Price Update Thread (ExchangeServer)  │
│  while(_isRunning):                   │
│   ├─ Sleep(1000ms)                   │
│   ├─ Random Walk: Fiyat güncelle     │
│   └─ BroadcastPrices(): UDP yayın    │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ Market Event Thread (ExchangeServer)  │
│  while(_isRunning):                   │
│   ├─ Sleep(5000ms)                   │
│   ├─ if(Random < 0.3):               │
│   └─ TCP: Tüm clientlere uyarı       │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ Per-Client Thread (ClientHandler)     │
│  while(_isConnected):                 │
│   ├─ ReadLine() → Komut (blocking)    │
│   ├─ ProcessCommand()                 │
│   └─ SendMessage()                    │
│                                       │
│  (Aynı anda 10 tane olabilir)         │
└───────────────────────────────────────┘


Client Threads:
┌───────────────────────────────────────┐
│ Main Thread                           │
│  ├─ Connect()                         │
│  └─ RunInteractive(): while loop      │
│      ├─ DisplayPricePanel()           │
│      ├─ if(KeyAvailable): ReadLine()  │
│      └─ SendCommand()                 │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ Server Listener Thread (TCP)          │
│  while(_isConnected):                 │
│   ├─ ReadLine() (blocking)            │
│   └─ Console.WriteLine()              │
└───────────────────────────────────────┘

┌───────────────────────────────────────┐
│ Price Listener Thread (UDP)           │
│  while(_isConnected):                 │
│   ├─ UdpClient.Receive() (blocking)   │
│   └─ UpdatePrices()                   │
└───────────────────────────────────────┘
```

---

## 🔐 Concurrency & Thread Safety

### Shared Resources:

1. **ExchangeServer._marketData** (Dictionary<string, Stock>)
   - Read: UpdatePricesAndBroadcast thread
   - Read: ClientHandler threads (ProcessOrder)
   - Write: UpdatePricesAndBroadcast thread
   - **NOT synchronized** (ReadOnly operasyon üst ağırlıklı)

2. **ExchangeServer._connectedClients** (Dictionary<string, ClientHandler>)
   - Read: GenerateMarketEvents thread
   - Write: AcceptTcpConnections thread
   - Delete: ClientHandler disconnect
   - **NOT synchronized** (Demo amaç, production'da lock gerekir)

3. **ClientHandler._portfolio** (Portfolio)
   - Write: HandleBuy, HandleSell methods
   - Read: HandlePortfolio method
   - **Single-threaded per client** (safe)

### Production Uyarısı:
```csharp
// Production'da:
private readonly object _marketLock = new object();

lock(_marketLock) {
    _marketData[symbol].CurrentPrice = newPrice;
}
```

---

## 📈 Scalability Notes

### Şu anda:
- Max ~10 concurrent client (TCP backlog)
- Single server process
- In-memory portfolio storage

### Scaling için:
- **Database:** SQL Server, PostgreSQL
- **Message Queue:** RabbitMQ, Kafka
- **Load Balancer:** Nginx, HAProxy
- **Microservices:** Separate Price Service, Order Service
- **Caching:** Redis (Market data)

---

## 🎯 Summary

Bu iskelet mimari:
- ✅ **TCP**: Güvenilir, ordered, connection-oriented
- ✅ **UDP**: Broadcast, fast, connectionless
- ✅ **Multi-threading**: Concurrent clients
- ✅ **Portfolio Management**: Balance tracking
- ✅ **Order Processing**: BUY/SELL validation
- ✅ **Market Simulation**: Random Walk
- ✅ **Event System**: Broadcast alerts

**Tamamen öğrenme ve Production-ready demo için tasarlanmıştır!** 🚀
