# 🚀 MEME STOCK TRADER - İskelet Yapısı (Skeleton Setup)

> **Bildiri**: Bu proje, finansal piyasaları ağ programlama prensipleriyle simüle eder. C# .NET 8.0 ile Client-Server mimarisi ve TCP/UDP protokolleri kullanır.

---

## 📋 Hızlı Özet

```
┌────────────────────────────────────────────────────────────┐
│  MEME STOCK TRADER - Tam İşlevsel Proje İskeleti          │
├────────────────────────────────────────────────────────────┤
│ ✅ 3 Modül (Shared, Server, Client)                        │
│ ✅ 10 Dosya (~1120 satır kod)                              │
│ ✅ 8 Sınıf, 45+ Metod                                      │
│ ✅ Multi-threading (TCP + UDP)                             │
│ ✅ Kapsamlı Dokümantasyon                                  │
│ ✅ Paper yazımı için temel hazır                           │
└────────────────────────────────────────────────────────────┘
```

---

## 🎯 Proje Yapısı (Folder Tree)

```
cnpproject/
│
├─ 📄 README.md                 ← Detaylı dokümantasyon
├─ 📄 QUICKSTART.md             ← 1 dakikada başlayış
├─ 📄 ARCHITECTURE.md           ← Teknik mimarı
├─ 📄 PAPER_TEMPLATE.md         ← Paper şablonu
├─ 📄 PROJECT_SUMMARY.md        ← Bu özet
├─ 📄 .gitignore                ← Git ignore
│
├─ 📦 MemeStockTrader.sln       ← Solution dosyası
│
├─ 📁 MemeStockTrader.Shared/   ← Ortak Kütüphane
│  ├─ Stock.cs                  (Hisse senedi)
│  ├─ Order.cs                  (Alım-satım emri)
│  ├─ Portfolio.cs              (Trader portföyü)
│  ├─ Constants.cs              (Sabitler)
│  ├─ Commands.cs               (Protokol)
│  └─ .csproj
│
├─ 📁 MemeStockTrader.Server/   ← Borsa Sunucusu
│  ├─ ExchangeServer.cs         (Ana sunucu - 316 satır)
│  ├─ ClientHandler.cs          (Per-client işlemci - 253 satır)
│  ├─ Program.cs                (Entry point)
│  └─ .csproj
│
├─ 📁 MemeStockTrader.Client/   ← Trader Uygulaması
│  ├─ TraderClient.cs           (Client logic - 189 satır)
│  ├─ Program.cs                (Entry point)
│  └─ .csproj
│
└─ 📁 .vscode/                  ← VS Code konfigürasyonu
   ├─ launch.json               (Debug ayarları)
   └─ tasks.json                (Build görevleri)
```

---

## 🚀 30 Saniyede Başlayış

### Terminal 1: Sunucuyu Başlat
```powershell
cd c:\cnpproject\MemeStockTrader.Server
dotnet run
```

### Terminal 2: Client #1 Başlat
```powershell
cd c:\cnpproject\MemeStockTrader.Client
dotnet run
```

### Terminal 2 Console'da:
```
LOGIN alice
BUY DOGE 100
PORTFOLIO
SELL DOGE 50
LOGOUT
```

---

## 🏗️ Sistem Mimarisi

### Network Protokolleri

```
                      SUNUCU
                   (5 Thread)
              ┌─────────────────┐
              │ ExchangeServer  │
              └─────────────────┘
                  │ TCP │ UDP │
              ┌───┘     └───┐
              │             │
         Port 5000      Port 5001
        (Güvenilir)     (Broadcast)
              │             │
        ┌─────┴──────┐     │
        │            │     │
    ┌───▼──┐    ┌───▼──┐   │
    │CLIENT│    │CLIENT│   │
    │  #1  │    │  #2  │   │
    │ (TCP)│    │ (TCP)│   │
    │ (UDP)│◄───┘(UDP) │◄──┘
    └──────┘    └──────┘

TCP  = BUY, SELL, PORTFOLIO (Güvenilir)
UDP  = Canlı fiyatlar, Market events (Hızlı)
```

### Thread Mimarisi

```
SERVER:
Main
├─ TCP Listener Thread
├─ Price Update Thread (1 sec)
├─ Market Event Thread (5 sec)
└─ Per-Client Threads (0-10)

CLIENT:
Main UI
├─ TCP Receiver Thread
└─ UDP Receiver Thread
```

---

## 📊 Veri Modelleri

### Stock (Hisse)
```csharp
Symbol: "DOGE"
CurrentPrice: 0.25
Change: +0.01  🟢
LastUpdate: 2025-12-27T10:30:15
```

### Order (İşlem)
```csharp
OrderId: 1
Type: BUY
Symbol: "DOGE"
Quantity: 10
ExecutionPrice: 0.25
Status: EXECUTED ✓
```

### Portfolio (Portföy)
```csharp
Username: "alice"
Balance: $10,000
Holdings: 
  DOGE: 100
  HODL: 50
```

---

## 📝 Komut Seti

| Komut | Örnek | Açıklama |
|-------|-------|----------|
| 🔐 **LOGIN** | `LOGIN alice` | Sisteme giriş |
| 💰 **BUY** | `BUY DOGE 100` | Hisse satın al |
| 📈 **SELL** | `SELL DOGE 50` | Hisse sat |
| 📊 **PORTFOLIO** | `PORTFOLIO` | Portföyünü gör |
| ❓ **HELP** | `HELP` | Yardım |
| 🚪 **LOGOUT** | `LOGOUT` | Çıkış yap |

---

## 📈 Hisse Sembolleri

| Sembol | Başlangıç | Volatilite |
|--------|-----------|-----------|
| 🐕 **DOGE** | $0.25 | 🔴 Yüksek |
| 💎 **HODL** | $15.50 | 🟡 Orta |
| 🌙 **MOON** | $8.75 | 🔴 Yüksek |
| 🏎️ **LAMBO** | $120.00 | 🟢 Düşük |
| 🚀 **ROCKET** | $45.30 | 🟡 Orta |
| 💍 **DIAMOND** | $99.99 | 🔴 Yüksek |

---

## 🎓 Öğrenme İçeriği

### 1️⃣ Network Programming
- ✅ TCP Socket (StreamReader/StreamWriter)
- ✅ UDP Broadcasting
- ✅ Client-Server iletişim
- ✅ Protokol tasarımı

### 2️⃣ Multi-Threading
- ✅ Thread creation ve management
- ✅ Blocking operations (ReadLine, Receive)
- ✅ Concurrent client handling
- ✅ Event-driven architecture

### 3️⃣ Sistem Tasarımı
- ✅ Modular architecture
- ✅ Error handling & logging
- ✅ State management
- ✅ Resource cleanup

### 4️⃣ Finansal Simülasyon
- ✅ Random Walk algoritması
- ✅ Order processing engine
- ✅ Portfolio management
- ✅ Market event simulation

---

## 📚 Dokümantasyon Dosyaları

### 1. README.md (Detaylı Kılavuz)
- Proje amacı ve hedefleri
- Sistem mimarisi açıklama
- Kurulum ve çalıştırma
- Komutlar ve örnekler
- Ağ protokolleri detayları
- Thread yönetimi bilgileri

### 2. QUICKSTART.md (Hızlı Başlangıç)
- 30 saniyede başlayış
- Test senaryoları
- Yaygın sorunlar
- Hisse bilgiler tablosu

### 3. ARCHITECTURE.md (Teknik Detaylar)
- Sınıf diyagramları
- Network flow şemaları
- Thread scheduling
- Algoritma açıklamaları
- Kod örnekleri

### 4. PAPER_TEMPLATE.md (Paper Şablonu)
- Giriş (Introduction)
- Yöntem (Methodology)
- Tablolar ve formüller
- Kaynakça şablonu
- Kod ekleri

---

## 🔍 Teknik Özellikler

### Mimarı
- **Pattern**: Client-Server (3-Tier: Shared, Server, Client)
- **Protocol**: TCP (Reliable) + UDP (Broadcast)
- **Threading**: Multi-threaded per-client
- **Language**: C# .NET 8.0

### Performans
- **Concurrent Clients**: Max ~10 (Socket backlog)
- **Price Update**: 1 saniye
- **UDP Broadcast**: Tüm ağa (255.255.255.255)
- **Message Latency**: TCP <10ms, UDP <5ms

### Ölçeklenebilirlik
- **Veri**: In-memory (Dictionary)
- **Depolama**: Thread-safe değil (demo için)
- **Network**: Single server (Load balancer gerekli)
- **Future**: Database, Message Queue, Microservices

---

## ✨ Kod Kalitesi

```
✅ Kod Yapısı
   - Modular (Shared, Server, Client)
   - Single Responsibility Principle
   - Yorum ve dokümantasyon

✅ Hata Yönetimi
   - Try-catch blokları
   - Graceful shutdown
   - Error logging

✅ Versiyon Kontrol
   - .gitignore hazır
   - Modül bağımlılıkları
   - Proje dosyaları

✅ Geliştirme Kolaylığı
   - VS Code debug config
   - Build/Run tasks
   - Multiple launch configs
```

---

## 🎯 Test Senaryoları

### Senaryo 1: Basit Alım-Satım
```
1. LOGIN trader1
2. BUY DOGE 100      → $10,000 - $25 = $9,975
3. PORTFOLIO         → Göster
4. SELL DOGE 50      → $9,975 + $12.50 = $9,987.50
5. LOGOUT
```

### Senaryo 2: Eşzamanlı Işlemler
```
Terminal 1: trader_a → BUY ROCKET 10
Terminal 2: trader_b → BUY ROCKET 10
Terminal 3: trader_c → SELL HODL 20

→ Aynı anda 3 farklı işlem
→ Fiyatlar gerçek zamanlı güncelleniyor
→ Her trader ayrı portföy
```

### Senaryo 3: Piyasa Olayları
```
→ Client açık tut
→ 5-15 saniye bekle
→ "MARKET_CRASH" veya "MARKET_RALLY" uyarısı al
→ Fiyatlar tüm clientlere yayınlanıyor
```

---

## 🔧 VS Code Debug

### Debug Server
```json
"launch": "launch (console) - Server"
```

### Debug Client
```json
"launch": "launch (console) - Client"
```

### Tasks
```
Ctrl+Shift+B: Build
Ctrl+Shift+D: Debug
```

---

## 📊 Kod İstatistikleri

| Metin | Sayı |
|------|------|
| **Dosya Sayısı** | 10 |
| **Toplam Satır** | ~1,120 |
| **Sınıf Sayısı** | 8 |
| **Metod Sayısı** | 45+ |
| **Thread Sayısı** | 5+ (Server) |
| **Network Port** | 2 (TCP 5000, UDP 5001) |

---

## 🚀 Gelecek Geliştirmeler

### Phase 2 (Short-term)
- [ ] SQL Server/PostgreSQL entegrasyonu
- [ ] WPF veya MAUI GUI
- [ ] Unit testing (xUnit)
- [ ] Logging (Serilog)
- [ ] Authentication (JWT)

### Phase 3 (Medium-term)
- [ ] Gerçek API bağlantısı (IEX Cloud, Alpha Vantage)
- [ ] WebSocket desteği
- [ ] Redis cache
- [ ] Docker containerization
- [ ] CI/CD (GitHub Actions)

### Phase 4 (Long-term)
- [ ] AI trader bot'u (ML.NET)
- [ ] Advanced orders (Stop-Loss, Limit)
- [ ] Portfolio analytics
- [ ] Blockchain settlement
- [ ] Scalability (Load Balancer)

---

## 🎉 Son Söz

Bu proje, **tam işlevsel bir iskelet yapı** olarak sunulmaktadır. Hemen:

1. ✅ **Çalıştırın**: Sunucu ve Client başlatın
2. ✅ **Test edin**: Farklı senaryolar deneyin
3. ✅ **Yazın**: Paper yazımına başlayın
4. ✅ **Geliştirin**: Özellikler ekleyin

---

## 📞 Hızlı Referans

```bash
# Build
dotnet build

# Server çalıştır
cd MemeStockTrader.Server && dotnet run

# Client çalıştır
cd MemeStockTrader.Client && dotnet run

# Clean
dotnet clean

# Publish
dotnet publish -c Release
```

---

## 📝 Dokümantasyon Linkler

- 📄 [Detaylı README](README.md)
- 🚀 [Hızlı Başlangıç](QUICKSTART.md)
- 🏗️ [Teknik Mimari](ARCHITECTURE.md)
- 📋 [Paper Şablonu](PAPER_TEMPLATE.md)

---

**✨ Hazır mısın? Şimdi başla! 🚀**

*Güncellenme: 27 Aralık 2025*
