# MEME STOCK TRADER - Proje Iskeletinin Tam Dokümantasyonu

## 📋 İçindekiler
1. [Proje Amacı](#proje-amacı)
2. [Sistem Mimarisi](#sistem-mimarisi)
3. [Proje Yapısı](#proje-yapısı)
4. [Nasıl Çalışacak](#nasıl-çalışacak)
5. [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
6. [Komutlar](#komutlar)
7. [Ağ Protokolleri](#ağ-protokolleri)

---

## 🎯 Proje Amacı

**Objective**: Finansal piyasaların kaotik yapısını ağ programlama prensipleriyle simüle etmek.

Bu proje, gerçek zamanlı değişen fiyatları izleyerek düşükten alıp yüksekten satmaya çalışan bir **hisse senedi ticaret simülatörü** oluşturur. Sunucu tüm bu ekosistemi hatasız bir şekilde yöneten bir **Borsa Merkezi (Exchange)** görevini görür.

### Temel Hedefler:
- ✅ Gerçek zamanlı (Real-time) fiyat yayını
- ✅ Güvenilir alım-satım işlem yönetimi
- ✅ Çoklu istemci (10+) eş zamanlı bağlantı desteği
- ✅ Rastgele piyasa olayları simülasyonu
- ✅ Tam portföy yönetimi

---

## 🏗️ Sistem Mimarisi

### Client-Server (İstemci-Sunucu)

```
┌──────────────────────────────────────────────────────────┐
│                    BORSA SUNUCUSU                        │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ Piyasa Verisi (Random Walk)                         │ │
│  │ DOGE: $0.25  │ HODL: $15.50  │ MOON: $8.75        │ │
│  └─────────────────────────────────────────────────────┘ │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ TCP Listener (Port 5000)                            │ │
│  │ → Alım-satım emirleri                              │ │
│  │ → Portföy sorgulamaları                            │ │
│  └─────────────────────────────────────────────────────┘ │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ UDP Broadcaster (Port 5001)                         │ │
│  │ → 1 saniyede bir canlı fiyatlar                    │ │
│  │ → Piyasa olayları (CRASH, RALLY)                  │ │
│  └─────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────┘
           ↑                        ↑
      TCP (Güvenilir)         UDP (Hızlı)
           ↑                        ↑
    ┌──────┴─────┬─────────┬──────┴──┐
    │            │         │         │
 ┌──▼──┐   ┌────▼─┐  ┌───▼──┐  ┌──▼───┐
 │C1:5│  │ C2:5 │  │C3:5 │  │ C4:5 │
 │Trader│  │Trader│ │Trader│  │Trader│
 └─────┘   └──────┘  └──────┘  └──────┘
```

### İki Ağ Protokolü:

#### 1. **TCP (Transmission Control Protocol)** - Güvenilir İletişim
- **Kullanım**: Alım-satım emirleri, portföy sorgulama, giriş yapma
- **Neden TCP?** 
  - Paketlerin tamamı ulaşması kritik
  - Sıralanmış iletişim gerekli
  - Hata denetimi önemli
- **Örnek**: `BUY DOGE 10` emri kaybolmaması gerekir

#### 2. **UDP (User Datagram Protocol)** - Hızlı Yayın
- **Kullanım**: Canlı fiyat bandı, piyasa olayları
- **Neden UDP?**
  - Hız kritik, az data
  - Küçük kayıplar tolere edilebilir
  - Broadcast (yayın) desteği
- **Örnek**: 1. saniye fiyatı kaçırırsan, 2. saniye yeni paket gelir

---

## 📁 Proje Yapısı

```
c:\cnpproject\
│
├── MemeStockTrader.sln               # Visual Studio Solution dosyası
│
├── MemeStockTrader.Shared/           # Paylaşılan Kütüphane
│   ├── Stock.cs                      # Hisse senedi sınıfı
│   ├── Order.cs                      # Alım-satım emri sınıfı
│   ├── Portfolio.cs                  # Trader portföyü sınıfı
│   ├── Constants.cs                  # Sabitler (port, host, vb.)
│   ├── Commands.cs                   # Komut ve mesaj tanımları
│   └── MemeStockTrader.Shared.csproj
│
├── MemeStockTrader.Server/           # Borsa Sunucusu
│   ├── ExchangeServer.cs             # Ana sunucu sınıfı
│   │   ├── TCP Listener              # İstemci bağlantılarını kabul
│   │   ├── UDP Broadcaster           # Fiyat yayını
│   │   ├── Random Walk               # Fiyat simülasyonu
│   │   └── Market Events             # Rastgele olaylar
│   ├── ClientHandler.cs              # Her client'ı ayrı thread'de yönet
│   │   ├── Komut işleme              # LOGIN, BUY, SELL, PORTFOLIO
│   │   └── TCP iletişim              # Cevap gönderme
│   ├── Program.cs                    # Sunucu entry point
│   └── MemeStockTrader.Server.csproj
│
├── MemeStockTrader.Client/           # Trader Uygulaması
│   ├── TraderClient.cs               # Client mantığı
│   │   ├── TCP Client                # Komut gönderme
│   │   ├── UDP Listener              # Fiyat alma
│   │   └── Display Logic             # Fiyat paneli gösterme
│   ├── Program.cs                    # Client entry point
│   └── MemeStockTrader.Client.csproj
│
└── README.md                         # Bu dosya
```

---

## 🔄 Nasıl Çalışacak

### Aşama 1: Sunucu Başlatılması
1. **ExchangeServer** başlatılır
2. Hisse senetleri yüklenir:
   - DOGE: $0.25
   - HODL: $15.50
   - MOON: $8.75
   - LAMBO: $120.00
   - ROCKET: $45.30
   - DIAMOND: $99.99
3. **Random Walk** algoritması fiyatları dalgalandırmaya başlar
4. **TCP Listener** port 5000'de istemci bağlantılarını bekler
5. **UDP Broadcaster** port 5001'de yayın yapmaya hazırlanır

### Aşama 2: Client Bağlantısı
1. **TraderClient** başlatılır
2. TCP üzerinden sunucuya bağlanır
3. Sunucunun hoş geldiniz mesajını alır
4. UDP listener başlatır (fiyat almak için)
5. Interaktif komut döngüsüne girer

### Aşama 3: Veri Akışı

```
GELEN AKIŞI (UDP - Canlı Fiyatlar):
─────────────────────────────────────
Sunucu (1 saniyede bir):
  "DOGE:0.25:+0.01|HODL:15.50:-0.25|..."
              ↓
         UDP Broadcast
              ↓
Client (Tüm clientler alır):
  Stock[] prices = Parse(message)
  displayPricePanel()

GIDEN AKIŞI (TCP - Komutlar):
─────────────────────────────
Client:
  "BUY DOGE 10"
       ↓
    TCP Gönder
       ↓
Server (ClientHandler thread'i):
  - Bakiye kontrol et
  - Emri işle
  - Cevap gönder
       ↓
Client (Yanıt alır):
  "ORDER_EXECUTED: Alım başarılı..."
```

### Aşama 4: İşlem Akışı Örneği

```
Trader "BUY DOGE 10" yazmak istesiyor:

1. Client hazırlanır:
   - Input: "BUY DOGE 10"
   - Validasyon: Komut geçerli mi?
   - TCP'ye gönder

2. Server (ClientHandler.HandleBuy):
   - Komut parse et: symbol=DOGE, qty=10
   - Piyasa verisi al: DOGE = $0.25
   - Maliyet hesapla: 0.25 × 10 = $2.50
   - Bakiye kontrol et: Var mı $2.50?
   - Order oluştur ve ExchangeServer'a gönder

3. ExchangeServer.ProcessOrder:
   - Order ID ata
   - Timestamp kaydet
   - Status = EXECUTED
   - Server console'unda bas:
     "[ORDER] [1] BUY 10 DOGE @ $0.25 - EXECUTED"

4. ClientHandler.HandleBuy (devam):
   - Portföy güncelle:
     * Balance: 10000 - 2.50 = 9997.50
     * Holdings: DOGE = 10
   - Cevap gönder: "ORDER_EXECUTED: ..."

5. Client (Sunucu listener thread'i):
   - Cevap alır ve ekrana yazar
   - "[SERVER] ORDER_EXECUTED: ..."
```

### Aşama 5: Piyasa Olayları
- **Sunucu** (5 saniye aralığında) %30 olasılıkla:
  - "MARKET_CRASH: Piyasa çöküşü! ⚠️"
  - "MARKET_RALLY: Piyasa yükselişi! 🚀"
- **Tüm Clientler** aynı anda uyarı alır
- UDP ve TCP kombinasyonu demo edilir

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- **.NET 8.0** SDK
- **Windows/Linux/macOS** (Platform bağımsız)
- **Visual Studio** veya **VS Code**

### Adımlar

#### 1. Solution Aç
```powershell
cd c:\cnpproject
# Visual Studio'da aç veya VS Code'da aç
```

#### 2. Projeyi Build Et
```powershell
dotnet build
```

#### 3. Sunucuyu Başlat (Terminal 1)
```powershell
cd c:\cnpproject\MemeStockTrader.Server
dotnet run
```

**Sunucu Çıktısı:**
```
[EXCHANGE] Hisse senetleri yüklendi.
[EXCHANGE] TCP Sunucu başladı: 127.0.0.1:5000
[EXCHANGE] UDP Broadcast hazır: 127.0.0.1:5001
[EXCHANGE] Sunucu çalışıyor. Çıkmak için 'Q' tuşuna basınız.
```

#### 4. Client(ler)i Başlat (Terminal 2, 3, ...)
```powershell
cd c:\cnpproject\MemeStockTrader.Client
dotnet run
```

**Client Çıktısı:**
```
╔════════════════════════════════════════════════════════════╗
║           MEME STOCK TRADER - TRADER UYGULAMASI            ║
║                                                            ║
║  İşlem Yap: BUY DOGE 10                                   ║
║  Portföy Gör: PORTFOLIO                                   ║
║  Çıkış: LOGOUT                                            ║
╚════════════════════════════════════════════════════════════╝

[CLIENT] Sunucuya bağlandı: 127.0.0.1:5000
[CLIENT] Sunucu mesajlarını bekleyiniz...

╔═══════════════════════════════════════════════════════════╗
║         MEME STOCK TRADER - CİVEL FİYAT BANDI         ║
╚═══════════════════════════════════════════════════════════╝

SİMBOL    │ FİYAT      │ DEĞİŞİM
──────────┼────────────┼──────────
DIAMOND   │ $100.05    │ +0.05  🟢
DOGE      │ $0.25      │ +0.01  🟢
HODL      │ $15.48     │ -0.02  🔴
LAMBO     │ $119.88    │ -0.12  🔴
MOON      │ $8.77      │ +0.02  🟢
ROCKET    │ $45.31     │ +0.01  🟢
────────────────────────────────────────────────────────────
>>
```

---

## 📝 Komutlar

| Komut | Kullanım | Örnek | Açıklama |
|-------|----------|-------|----------|
| **LOGIN** | `LOGIN <username>` | `LOGIN trader1` | Sisteme giriş yap |
| **BUY** | `BUY <SYMBOL> <ADET>` | `BUY DOGE 10` | Hisse satın al |
| **SELL** | `SELL <SYMBOL> <ADET>` | `SELL DOGE 5` | Hisse sat |
| **PORTFOLIO** | `PORTFOLIO` | `PORTFOLIO` | Portföyünü gör |
| **HELP** | `HELP` | `HELP` | Yardım göster |
| **LOGOUT** | `LOGOUT` | `LOGOUT` | Çıkış yap |

### Komut Örneği Senaryo

```
>> LOGIN alice
[SERVER] LOGIN_SUCCESS: alice olarak giriş yaptınız. Bakiye: $10000.00

>> BUY DOGE 100
[SERVER] ORDER_EXECUTED: Alım başarılı: 100 x DOGE @ $0.25

>> PORTFOLIO
[SERVER] PORTFOLIO_UPDATE:
[alice] Bakiye: $9975.00 | Portföy: DOGE:100

>> BUY HODL 10
[SERVER] ORDER_EXECUTED: Alım başarılı: 10 x HODL @ $15.50

>> PORTFOLIO
[SERVER] PORTFOLIO_UPDATE:
[alice] Bakiye: $9819.50 | Portföy: DOGE:100, HODL:10

>> SELL DOGE 50
[SERVER] ORDER_EXECUTED: Satış başarılı: 50 x DOGE @ $0.25

>> LOGOUT
[CLIENT] Sunucudan ayrıldınız.
```

---

## 🌐 Ağ Protokolleri

### TCP (Port 5000) - Güvenilir İletişim

#### Client → Server
```
BUY DOGE 10\n
SELL HODL 5\n
PORTFOLIO\n
LOGOUT\n
```

#### Server → Client
```
LOGIN_SUCCESS: alice olarak giriş yaptınız.
ORDER_EXECUTED: Alım başarılı: 100 x DOGE @ $0.25
PORTFOLIO_UPDATE: [alice] Bakiye: $9975.00 | Portföy: DOGE:100
MARKET_CRASH: Piyasa çöküşü! ⚠️
UNKNOWN_COMMAND: 'INVALID'
```

### UDP (Port 5001) - Broadcast Fiyatları

**Format:**
```
SYMBOL:PRICE:CHANGE|SYMBOL:PRICE:CHANGE|...

Örnek:
DOGE:0.25:+0.01|HODL:15.50:-0.25|MOON:8.75:+0.05|LAMBO:120.00:+0.10|ROCKET:45.30:-0.15|DIAMOND:99.99:+0.50
```

**Frekans:** Her 1 saniyede bir

---

## 🔍 Sınıf Diyagramı (UML-benzeri)

```
Shared (DLL):
├── Stock
│   ├── Symbol: string
│   ├── CurrentPrice: decimal
│   ├── Change: decimal
│   └── LastUpdate: DateTime
├── Order
│   ├── OrderId: int
│   ├── ClientId: string
│   ├── Symbol: string
│   ├── Type: OrderType (BUY/SELL)
│   ├── Quantity: int
│   ├── Status: OrderStatus
│   └── Message: string
├── Portfolio
│   ├── ClientId: string
│   ├── Username: string
│   ├── Balance: decimal
│   ├── Holdings: Dictionary<Symbol, Qty>
│   ├── CanBuy(): bool
│   ├── CanSell(): bool
│   └── AddHolding(), RemoveHolding()
├── Constants
│   ├── SERVER_HOST = "127.0.0.1"
│   ├── TCP_PORT = 5000
│   ├── UDP_PORT = 5001
│   └── MEME_STOCKS[] = {"DOGE", "HODL", ...}
└── Commands
    ├── LOGIN, BUY, SELL, PORTFOLIO, LOGOUT, HELP
    └── ServerMessages (SUCCESS, EXECUTED, REJECTED, etc.)

Server (EXE):
├── ExchangeServer
│   ├── _tcpListener: TcpListener
│   ├── _udpClient: UdpClient
│   ├── _marketData: Dictionary<Symbol, Stock>
│   ├── _connectedClients: Dictionary<ClientId, ClientHandler>
│   ├── Start(): void
│   ├── AcceptTcpConnections(): void (thread)
│   ├── UpdatePricesAndBroadcast(): void (thread)
│   ├── GenerateMarketEvents(): void (thread)
│   ├── ProcessOrder(): Order
│   ├── BroadcastPrices(): void
│   └── Shutdown(): void
└── ClientHandler (per client)
    ├── _tcpClient: TcpClient
    ├── _clientId: string
    ├── _portfolio: Portfolio
    ├── HandleClient(): void (thread)
    ├── ProcessCommand(): void
    ├── HandleLogin(), HandleBuy(), HandleSell(): void
    ├── SendMessage(): void
    └── Disconnect(): void

Client (EXE):
└── TraderClient
    ├── _tcpClient: TcpClient
    ├── _udpClient: UdpClient
    ├── _stockPrices: Dictionary<Symbol, Stock>
    ├── Connect(): bool
    ├── StartListeningPrices(): void (thread - UDP)
    ├── StartListeningServer(): void (thread - TCP)
    ├── SendCommand(): void
    ├── UpdatePrices(): void
    ├── DisplayPricePanel(): void
    ├── RunInteractive(): void
    └── Disconnect(): void
```

---

## 📊 Veri Akışı Diyagramı

```
┌────────────────────────────────────────────────────────────────┐
│                        SUNUCU (ExchangeServer)                 │
│                                                                │
│  Piyasa Verisi:                                                │
│  ┌─────────────────────────────────────────────┐              │
│  │ Stock[] { DOGE, HODL, MOON, LAMBO, ... }  │              │
│  └─────────────────────────────────────────────┘              │
│                  ↑                         ↑                   │
│    Random Walk   │    Process Order        │  TCP Response    │
│    Her 1 sec     │    (verify, execute)    │  Client Thread   │
│                  │                         ↓                   │
│  ┌─────────────────────────────────────────────┐              │
│  │ UDP: Broadcast Prices  │  TCP: Process Orders│              │
│  │ (Hızlı, broadcast)     │  (Güvenilir)        │              │
│  └─────────────────────────────────────────────┘              │
└────────────────────────────────────────────────────────────────┘
        UDP ↓                                  ↑ TCP
    Broadcast                            (Binary string)
        Packets                          Commands (BUY, SELL)
            ↓                                  ↑
┌────────────────────────────────────────────────────────────────┐
│                      CLIENT (TraderClient)                      │
│                                                                │
│  ┌──────────────────────┐        ┌───────────────────────┐   │
│  │ UDP Listener Thread  │        │ TCP Sender/Receiver   │   │
│  │ (Alır fiyatları)     │        │ (Komut gönde, al)     │   │
│  └──────────────────────┘        └───────────────────────┘   │
│           ↓                               ↑                    │
│      UpdatePrices()                    ProcessInput()         │
│      _stockPrices dict                SendCommand()           │
│           ↓                               ↓                    │
│  ┌──────────────────────────────────────────────────┐         │
│  │        Interactive Display Loop                 │         │
│  │  1. DisplayPricePanel() her 300ms (UDP data)    │         │
│  │  2. Input alırsan → SendCommand() (TCP)         │         │
│  │  3. Server respons → ServerListener thread      │         │
│  └──────────────────────────────────────────────────┘         │
│                       ↓                                        │
│              Console Output:                                  │
│              ┌──────────────────┐                             │
│              │ SİMBOL │ FİYAT    │ (Solda UDP)                │
│              │ DOGE   │ $0.25 🟢 │                            │
│              │ HODL   │ $15.50🔴 │                            │
│              │ ...    │ ...      │                            │
│              │ >> (Komut prompt) │ (Sağda TCP)                │
│              └──────────────────┘                             │
└────────────────────────────────────────────────────────────────┘
```

---

## 🎓 Thread Yönetimi

### Sunucu (ExchangeServer)
```
Main Thread
├── AcceptTcpConnections Thread (Sürekli)
│   └── Yeni client gelirse → ClientHandler thread oluştur
├── UpdatePricesAndBroadcast Thread (Sürekli)
│   ├── Fiyatları güncelle (Random Walk)
│   └── UDP Broadcast (1 saniyede bir)
└── GenerateMarketEvents Thread (Sürekli)
    └── Rastgele olaylar (5 saniye aralığı)

Per Client:
ClientHandler Thread
├── ReadLine() → Komut oku (blocking)
├── ProcessCommand() → Komut işle
└── SendMessage() → Cevap gönder
```

### Client (TraderClient)
```
Main Thread
├── Connect() → TCP bağlantı
├── StartListeningServer() Thread
│   └── ReadLine() → Server mesajlarını oku (blocking)
├── StartListeningPrices() Thread
│   └── UdpClient.Receive() → Fiyatları al (blocking)
└── RunInteractive() Loop
    ├── DisplayPricePanel() → Ekrana bas
    ├── ReadLine() → User komut (blocking)
    └── SendCommand() → Sunucuya gönder
```

---

## 📈 İşlem Yönetimi

### Order Processing Flow

```
1. Client: "BUY DOGE 10"
                ↓
2. TCP → Server'a git
                ↓
3. ClientHandler.HandleBuy()
   ├── Komut parse: symbol="DOGE", qty=10
   ├── Market data al: DOGE price = $0.25
   ├── Cost hesapla: 0.25 × 10 = $2.50
   ├── Bakiye kontrol: 10000 >= 2.50 ✓
   ├── Order oluştur (ID=1)
   └── Server.ProcessOrder() çağır
                ↓
4. ExchangeServer.ProcessOrder()
   ├── Status = EXECUTED
   ├── ExecutionPrice = $0.25 (anlık fiyat)
   ├── Console bas: "[ORDER] [1] BUY 10 DOGE @ $0.25"
   └── Order return et
                ↓
5. ClientHandler.HandleBuy() (devam)
   ├── Portfolio.Balance -= $2.50 (9997.50)
   ├── Portfolio.AddHolding("DOGE", 10)
   └── SendMessage() → Client'e cevap
                ↓
6. Client (ServerListener thread):
   "ORDER_EXECUTED: Alım başarılı: 10 x DOGE @ $0.25"
```

---

## 🔐 Hata Yönetimi

### Try-Catch Stratejisi

**Sunucu:**
- `AcceptTcpConnections()`: TCP hatası yakalanır, devam eder
- `UpdatePricesAndBroadcast()`: Broadcast hatası → log, devam
- `ClientHandler.HandleClient()`: Client disconnected → graceful shutdown

**Client:**
- `Connect()`: Connection failed → "Sunucuya bağlanılamadı"
- `SendCommand()`: Send failed → "Komut gönderme hatası"
- `StartListeningPrices()`: UDP error → "Fiyat alma hatası"

---

## 📚 Paper (Bildiri) İçeriği Şablonu

### Giriş (Introduction)
```
Bu çalışma, finansal piyasaların kaotik yapısını ağ programlama 
prensipleriyle simüle eden bir "Meme Stock Trader" sistemi sunmaktadır.
Sistem, Client-Server mimarisine dayalı olup, TCP (güvenilir iletişim 
için alım-satım emirleri) ve UDP (hızlı broadcast için canlı fiyatlar) 
olmak üzere iki ağ protokolünü paralel olarak kullanmaktadır.
```

### Yöntem (Methodology)
```
1. Sistem Mimarisi:
   - Client-Server Model
   - TCP Port 5000: Order Management
   - UDP Port 5001: Price Broadcasting

2. Piyasa Simülasyonu:
   - Random Walk Algoritması
   - 1 saniye güncelleme aralığı
   - 6 meme hisse senedi (DOGE, HODL, MOON, LAMBO, ROCKET, DIAMOND)

3. İşlem Yönetimi:
   - Bakiye doğrulama
   - Portföy takibi
   - Order processing (BUY/SELL)

4. Teknoloji Stack:
   - C# .NET 8.0
   - Multi-threading (Thread class)
   - Socket Programming (TcpListener, UdpClient)
```

---

## 🛠️ Geliştirme Sonrası Yapılacaklar

- [ ] Veri tabanı entegrasyonu (SQL Server/PostgreSQL)
- [ ] GUI uygulaması (WPF/MAUI)
- [ ] Gerçek finansal veri bağlantısı (Alpha Vantage API)
- [ ] Yapay zeka trader bot'u
- [ ] Brokerage platformu entegrasyonu
- [ ] Blockchain tabanlı işlem kaydı
- [ ] Load balancing (birden fazla sunucu)
- [ ] Docker containerization

---

## 📞 İletişim ve Sorular

Bu iskelet yapısı tamamen hazırdır ve Paper yazımına temel oluşturmaktadır.

**Başarılar! 🚀**
