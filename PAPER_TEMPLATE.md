# MEME STOCK TRADER - Bilimsel Bildiri (Paper) Template

> **Not:** Bu şablon, hazırladığımız iskelet kodunun "Giriş" ve "Yöntem" bölümlerine temel oluşturmak için tasarlanmıştır.

---

## 1. GİRİŞ (INTRODUCTION)

### 1.1 Finansal Piyasalar ve Simülasyon

Finansal piyasalar, binlerce katılımcının eşzamanlı olarak işlem yaptığı karmaşık ve dinamik sistemlerdir. Bu çalışmada, **dağıtık ağ programlama (distributed network programming)** prensiplerini kullanarak finansal bir hisse senedi ticaret piyasasını simüle eden bir sistem sunmaktayız.

### 1.2 Problematik (Motivation)

Gerçek finansal piyasaların özelikleri:
- **Eş zamanlılık (Concurrency)**: Binlerce yatırımcı aynı anda işlem yapar
- **Güvenilirlik (Reliability)**: İşlem verilerinin kaybolmaması şarttır
- **Hız (Speed)**: Fiyat bilgilerinin gerçek zamanlı iletilmesi gerekir
- **Ölçeklenebilirlik (Scalability)**: Sistemin yüksek load'ı karşılayabilmesi kritiktir

Bu projenin amacı, yukarıdaki özellikleri **C# ve .NET** ile simüle ederek ağ programlama konseptlerini öğretmektir.

### 1.3 Çalışmanın Katkıları

1. **Client-Server mimarisi** ile çoklu eş zamanlı kullanıcı desteği
2. **TCP ve UDP protokolleri**'nin paralel kullanımı:
   - TCP: Güvenilir alım-satım işlemleri
   - UDP: Hızlı broadcast fiyat bilgisi
3. **Multi-threading** ile eş zamanlı işlem yönetimi
4. **Piyasa simülasyonu** (Random Walk algoritması)

### 1.4 Önceki Çalışmalar (Related Work)

- Finansal piyasa simülasyonları (Agent-Based Modeling)
- Dağıtık sistemler ve ağ protokolleri (Kurose & Ross, 2016)
- C# Socket programming ve Multi-threading (Microsoft Docs)

---

## 2. YÖNTEM (METHODOLOGY)

### 2.1 Sistem Mimarisi

#### 2.1.1 Genel Yapı

Sistem, **Client-Server** mimarisine dayalı olup üç ana modülden oluşmaktadır:

```
┌─────────────────────────────────────┐
│  MemeStockTrader.Shared             │
│  (Stock, Order, Portfolio, ...)     │
└──────────────┬──────────────────────┘
               │
        ┌──────┴──────┐
        │             │
    ┌───▼────┐    ┌──▼────┐
    │ Server │    │ Client │
    └────────┘    └────────┘
```

**Tablo 1: Sistem Modülleri**

| Modül | Tür | Sorumuluk |
|-------|-----|-----------|
| Shared | DLL | Veri yapıları ve sabitler |
| Server | EXE | Piyasa simülasyonu, işlem işleme |
| Client | EXE | Trader arayüzü, işlem girişi |

#### 2.1.2 Ağ Mimarisi

Sistem, iki farklı protokolü paralel olarak kullanmaktadır:

**TCP (Transmission Control Protocol)**
- **Port**: 5000
- **Amaç**: Güvenilir, sıralı veri iletişimi
- **Kullanım**: Alım-satım emirleri (BUY, SELL), portföy sorgulaması
- **Özellikler**:
  - Paket sırası garantili (ordered delivery)
  - Hata kontrolü (error checking)
  - Bağlantı tabanlı (connection-oriented)

**UDP (User Datagram Protocol)**
- **Port**: 5001
- **Amaç**: Hızlı broadcast iletişimi
- **Kullanım**: Canlı fiyat bilgisi yayını (Price Ticker)
- **Özellikler**:
  - Bağlantısız (connectionless)
  - Düşük latency
  - Paket kaybı tolere edilebilir

**Seçim Nedeni:**
- TCP: "BUY 10 DOGE" emri kaybolursa ya da sırası değişirse, portföy yanlış olur
- UDP: 1. saniye fiyatı kaçırırsan, 2. saniyede yeni fiyat gelir; tolere edilir

### 2.2 Piyasa Simülasyonu

#### 2.2.1 Hisse Senetleri

Altı farklı meme hisse senedi tanımlanmıştır:

**Tablo 2: Başlangıç Hisse Fiyatları**

| Sembol | Başlangıç Fiyatı | Volatilite |
|--------|------------------|-----------|
| DOGE | $0.25 | Yüksek |
| HODL | $15.50 | Orta |
| MOON | $8.75 | Yüksek |
| LAMBO | $120.00 | Düşük |
| ROCKET | $45.30 | Orta |
| DIAMOND | $99.99 | Yüksek |

#### 2.2.2 Random Walk Algoritması

Fiyat simülasyonu, **rastgele yürüyüş (random walk)** modelini kullanmaktadır:

$$P_{t+1} = P_t \times (1 + \Delta)$$

Burada:
- $P_t$: $t$ zamanındaki fiyat
- $\Delta$: Rastgele değişim yüzdesi, $\Delta \in [-5\%, +5\%]$

$$\Delta = \text{Random}(-0.5, 0.5) \times 2 \times 0.05$$

**Implementasyon (C#):**
```csharp
decimal changePercent = (decimal)((_random.NextDouble() - 0.5) * 2 * 0.05);
stock.CurrentPrice *= (1 + changePercent);
stock.CurrentPrice = Math.Max(stock.CurrentPrice, 0.01m); // Minimum fiyat
```

**Güncelleme Frekansı**: Her 1 saniye (1000 ms)

#### 2.2.3 Piyasa Olayları

Rastgele aralıklarla (5 saniye) sistem iki tip piyasa olayı üretmektedir:

- **MARKET_CRASH**: Piyasa çöküşü uyarısı
- **MARKET_RALLY**: Piyasa yükselişi uyarısı

Olasılık: %30

### 2.3 İşlem Yönetimi (Order Processing)

#### 2.3.1 İşlem Akışı

BUY emri için algoritma:

```
1. INPUT: BUY <SYMBOL> <QUANTITY>
2. PARSE: symbol, quantity alanlarını çıkart
3. VALIDATE: 
   - Hisse mevcut mu?
   - Miktarı geçerli mi?
4. GET_PRICE: Anlık fiyatı al
5. CALCULATE_COST: maliyet = fiyat × miktar
6. CHECK_BALANCE: Bakiye >= maliyet?
7. IF evet:
   - Order.Status = EXECUTED
   - Portfolio.Balance -= maliyet
   - Portfolio.Holdings[symbol] += miktarı
8. ELSE:
   - Order.Status = REJECTED
   - Hata mesajı gönder
9. RESPONSE: İşlem sonucu geri bildir
```

#### 2.3.2 Portföy Yönetimi

Her trader'ın portföyü (Portfolio) aşağıdaki bilgileri içermektedir:

- **ClientId**: Benzersiz istemci kimliği (GUID-based)
- **Username**: Trader adı
- **Balance**: Nakit bakiye (başlangıç: $10,000)
- **Holdings**: Sahip olunan hisseler (Dictionary<Symbol, Quantity>)

**İşlem Validasyonları:**

Satın alma için:
$$\text{Balance} \geq \text{Price} \times \text{Quantity}$$

Satış için:
$$\text{Holdings}[\text{Symbol}] \geq \text{Quantity}$$

### 2.4 Multi-Threading Mimarisi

#### 2.4.1 Sunucu (Server) Thread'leri

**Tablo 3: Sunucu Thread'leri**

| Thread Adı | Görev | Frekans | Tür |
|------------|-------|---------|-----|
| Main | Başlat, kontrol, 'Q' tuşu | - | Main |
| TCP Accept | Yeni client kabul | Sürekli | Background |
| Price Update | Fiyat güncelle, broadcast | 1 sec | Background |
| Market Event | Rastgele olay üret | 5 sec | Background |
| Per-Client | Her client işi yönet | - | Background |

```
Main Thread
├─ Start()
├─ InitializeMarketData()
└─ while(Q not pressed):
   ├─ AcceptTcpConnections() [THREAD 1]
   ├─ UpdatePricesAndBroadcast() [THREAD 2]
   ├─ GenerateMarketEvents() [THREAD 3]
   └─ Per-Client Threads [THREAD 4, 5, 6, ...]
```

#### 2.4.2 Client Thread'leri

**Tabel 4: Client Thread'leri**

| Thread Adı | Görev | Tür |
|------------|-------|-----|
| Main | UI loop, komut giriş | Main |
| Server Listener | TCP mesajlarını dinle | Background |
| Price Listener | UDP fiyatlarını dinle | Background |

```
Main UI Loop (300ms aralığı)
├─ DisplayPricePanel() [UDP verisi]
└─ if(KeyAvailable):
   └─ SendCommand() [TCP]

Server Listener Thread
└─ while(connected):
   ├─ TcpClient.ReadLine() [Blocking]
   └─ Console.WriteLine()

Price Listener Thread
└─ while(connected):
   ├─ UdpClient.Receive() [Blocking]
   └─ UpdatePrices()
```

#### 2.4.3 Concurrency Kontrol

**Not**: İlk versiyonda explicit synchronization (lock) kullanılmamıştır. Production için aşağıdakiler önerilmektedir:

```csharp
private readonly object _marketLock = new object();
private readonly object _clientsLock = new object();

// Fiyat güncellemede:
lock(_marketLock) {
    _marketData[symbol].CurrentPrice = newPrice;
}

// Client ekleme/çıkarmada:
lock(_clientsLock) {
    _connectedClients[clientId] = handler;
}
```

### 2.5 Komut Protokolü

#### 2.5.1 Client → Server Komutları (TCP)

**Tabel 5: Sunucuya Gönderilen Komutlar**

| Komut | Format | Örnek | Açıklama |
|-------|--------|-------|----------|
| LOGIN | `LOGIN <username>` | `LOGIN alice` | Sisteme giriş |
| BUY | `BUY <SYMBOL> <QTY>` | `BUY DOGE 10` | Hisse satın al |
| SELL | `SELL <SYMBOL> <QTY>` | `SELL HODL 5` | Hisse sat |
| PORTFOLIO | `PORTFOLIO` | `PORTFOLIO` | Portföy göster |
| HELP | `HELP` | `HELP` | Yardım |
| LOGOUT | `LOGOUT` | `LOGOUT` | Çıkış |

#### 2.5.2 Server → Client Cevapları (TCP)

```
LOGIN_SUCCESS: alice olarak giriş yaptınız. Bakiye: $10000.00

ORDER_EXECUTED: Alım başarılı: 10 x DOGE @ $0.25

ORDER_REJECTED: Yetersiz bakiye. Gerekli: $2.50, Mevcut: $100.00

PORTFOLIO_UPDATE: [alice] Bakiye: $9975.00 | Portföy: DOGE:100

MARKET_CRASH: Piyasa çöküşü! ⚠️
```

#### 2.5.3 UDP Broadcast Formatı

```
SYMBOL:PRICE:CHANGE|SYMBOL:PRICE:CHANGE|...

Örnek:
DOGE:0.25:+0.01|HODL:15.50:-0.25|MOON:8.75:+0.05
```

Frekans: Her 1 saniye

### 2.6 Veri Yapıları

#### 2.6.1 Stock (Hisse Sınıfı)

```csharp
public class Stock {
    public string Symbol { get; set; }           // DOGE, HODL, ...
    public decimal CurrentPrice { get; set; }    // Anlık fiyat
    public decimal PreviousPrice { get; set; }   // Önceki fiyat
    public decimal Change { get; set; }          // Fiyat değişimi
    public DateTime LastUpdate { get; set; }     // Güncellenme zamanı
}
```

#### 2.6.2 Order (İşlem Sınıfı)

```csharp
public class Order {
    public int OrderId { get; set; }             // İşlem ID
    public string ClientId { get; set; }         // Trader ID
    public string Symbol { get; set; }           // DOGE, HODL, ...
    public OrderType Type { get; set; }          // BUY/SELL
    public int Quantity { get; set; }            // Miktar
    public decimal ExecutionPrice { get; set; }  // İşlem fiyatı
    public OrderStatus Status { get; set; }      // PENDING/EXECUTED/REJECTED
    public DateTime CreatedAt { get; set; }      // Oluşturulma zamanı
    public string Message { get; set; }          // Başarı/hata mesajı
}
```

#### 2.6.3 Portfolio (Portföy Sınıfı)

```csharp
public class Portfolio {
    public string ClientId { get; set; }                    // Trader ID
    public string Username { get; set; }                    // İsim
    public decimal Balance { get; set; }                    // Nakit bakiye
    public Dictionary<string, int> Holdings { get; set; }   // Hisseler
    
    public bool CanBuy(decimal price, int qty) { ... }
    public bool CanSell(string symbol, int qty) { ... }
    public void AddHolding(string symbol, int qty) { ... }
    public void RemoveHolding(string symbol, int qty) { ... }
}
```

### 2.7 Test Senaryoları

#### 2.7.1 Senario 1: Basit Alım-Satım

```
1. Trader "alice" sisteme girer
2. 100 adet DOGE satın alır (~$25 maliyeti)
3. Portföyü kontrol eder (Bakiye: $9975, Holdings: DOGE:100)
4. 50 adet DOGE satar (~$12.50 gelir)
5. Portföyü tekrar kontrol eder (Bakiye: ~$9987.50, Holdings: DOGE:50)
6. Sistemden çıkar
```

#### 2.7.2 Senario 2: Eşzamanlı İşlemler

```
Aynı anda 2-3 trader:
- Aynı hisseyi satın almaya çalışırlar
- Fiyatlar gerçek zamanlı güncellenir
- Her trader ayrı portföy yönetilir
```

#### 2.7.3 Senaryao 3: Piyasa Olayları

```
Client açık tutup beklerken:
- 5 saniye sonra "MARKET_CRASH" veya "MARKET_RALLY" uyarısı
- Fiyatlar aynı anda tüm clientlere yayınlanıyor
```

---

## 3. SONUÇ (CONCLUSION)

**(İsteğe bağlı - sonrası için)**

Bu çalışmada, **C# .NET** kullanarak:

1. ✅ Client-Server mimarisi
2. ✅ TCP (güvenilir) ve UDP (broadcast) protokolleri
3. ✅ Multi-threading ile eş zamanlılık
4. ✅ Piyasa simülasyonu (Random Walk)
5. ✅ Tam portföy yönetimi

...başarıyla implemente edilmiştir.

**Gelecek çalışmalar:**
- Gerçek finansal veri entegrasyonu
- GUI (WPF/MAUI)
- Veri tabanı desteği
- Load balancing

---

## 4. KAYNAKLAR (REFERENCES)

1. Kurose, J. F., & Ross, K. W. (2016). *Computer Networking* (7th ed.). Pearson.
2. Microsoft Docs. (2024). *System.Net.Sockets Namespace*. Retrieved from https://docs.microsoft.com/
3. Microsoft Docs. (2024). *Threading in C#*. Retrieved from https://docs.microsoft.com/
4. Stallings, W. (2013). *Cryptography and Network Security* (5th ed.). Pearson.
5. Gaddis, T. (2021). *Starting Out with C#* (3rd ed.). Pearson.

---

## EKLERİ (APPENDIX)

### A. Kod Örneği: Random Walk Algoritması

```csharp
private void UpdatePricesAndBroadcast() {
    while (_isRunning) {
        try {
            // Random Walk: Fiyatları güncelle
            foreach (var stock in _marketData.Values) {
                stock.PreviousPrice = stock.CurrentPrice;
                
                // Rastgele değişim (-5% ile +5%)
                decimal changePercent = 
                    (decimal)((_random.NextDouble() - 0.5) * 2 * 0.05);
                
                stock.CurrentPrice *= (1 + changePercent);
                stock.CurrentPrice = Math.Max(stock.CurrentPrice, 0.01m);
                stock.Change = stock.CurrentPrice - stock.PreviousPrice;
                stock.LastUpdate = DateTime.Now;
            }
            
            // UDP Broadcast
            BroadcastPrices();
            
            Thread.Sleep(Constants.BROADCAST_INTERVAL_MS);
        }
        catch (Exception ex) {
            Console.WriteLine($"[ERROR] {ex.Message}");
        }
    }
}
```

### B. Kod Örneği: Order Processing

```csharp
public Order ProcessOrder(Order order) {
    try {
        if (!_marketData.ContainsKey(order.Symbol)) {
            order.Status = OrderStatus.REJECTED;
            order.Message = $"Hisse '{order.Symbol}' bulunamadı.";
            return order;
        }
        
        Stock stock = _marketData[order.Symbol];
        order.ExecutionPrice = stock.CurrentPrice;
        
        if (order.Type == OrderType.BUY) {
            if (order.ExecutionPrice * order.Quantity <= 0.01m) {
                order.Status = OrderStatus.REJECTED;
                order.Message = "Yetersiz bakiye.";
            } else {
                order.Status = OrderStatus.EXECUTED;
                order.Message = $"Alım başarılı: {order.Quantity} x {order.Symbol}";
            }
        }
        
        return order;
    }
    catch (Exception ex) {
        order.Status = OrderStatus.REJECTED;
        order.Message = $"İşlem hatası: {ex.Message}";
        return order;
    }
}
```

---

**Bilgiler Bölümü Tamamlandı** ✓

*Bu şablon, Paper yazımında "Giriş" ve "Yöntem" bölümlerine temel oluşturmaktadır.*
