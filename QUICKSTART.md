# MEME STOCK TRADER - Hızlı Başlangıç Kılavuzu

## 🚀 1 Dakikada Başlayın

### Terminal 1: Sunucuyu Başlat
```powershell
cd c:\cnpproject\MemeStockTrader.Server
dotnet run
```

**Beklenen Çıktı:**
```
[EXCHANGE] Hisse senetleri yüklendi.
[EXCHANGE] TCP Sunucu başladı: 127.0.0.1:5000
[EXCHANGE] UDP Broadcast hazır: 127.0.0.1:5001
[EXCHANGE] Sunucu çalışıyor. Çıkmak için 'Q' tuşuna basınız.
```

### Terminal 2: Client #1 Başlat
```powershell
cd c:\cnpproject\MemeStockTrader.Client
dotnet run
```

Komutlar yazın:
```
LOGIN alice
BUY DOGE 100
PORTFOLIO
SELL DOGE 50
LOGOUT
```

### Terminal 3: Client #2 Başlat (İsteğe bağlı)
```powershell
cd c:\cnpproject\MemeStockTrader.Client
dotnet run
```

Başka bir trader adıyla başlayın:
```
LOGIN bob
BUY HODL 20
PORTFOLIO
```

---

## 📋 Komut Listesi

| Komut | Örnek |
|-------|-------|
| Giriş | `LOGIN alice` |
| Hisse Al | `BUY DOGE 10` |
| Hisse Sat | `SELL DOGE 5` |
| Portföy Gör | `PORTFOLIO` |
| Yardım | `HELP` |
| Çıkış | `LOGOUT` |

---

## 🎯 Test Senaryosu

### Senaryo 1: Basit Alım-Satım
```
Trader 1:
LOGIN trader1          → Bakiye: $10,000
BUY DOGE 100          → Maliyet: ~$25
BUY MOON 50           → Maliyet: ~$437
PORTFOLIO             → Hisseler göster
SELL DOGE 50          → Yarısını sat
LOGOUT                → Çıkış
```

### Senaryo 2: Eşzamanlı İşlem (2 Trader)
```
Terminal 2 (Trader A):
LOGIN trader_a
BUY ROCKET 10

Terminal 3 (Trader B):
LOGIN trader_b
BUY ROCKET 10
PORTFOLIO
```

### Senaryo 3: Piyasa Olaylarını Gözle
```
Client açık tutulan bir halde bekle:
- 5 saniye sonra "MARKET_CRASH" veya "MARKET_RALLY" mesajı alacaksın
- Fiyatlar gerçek zamanlı güncelleniyor
```

---

## 🔧 Proje Yapısı

```
MemeStockTrader/
├── Shared/          ← Tüm taraflar tarafından kullanılan sınıflar
├── Server/          ← Sunucu (Port 5000 TCP, 5001 UDP)
├── Client/          ← Trader uygulaması (İstemci)
└── README.md        ← Detaylı dokümantasyon
```

---

## 🆘 Yaygın Sorunlar

### "Sunucuya bağlanılamadı"
✓ Sunucunun çalışıyor olduğundan emin ol
✓ Port 5000 ve 5001 açık mı kontrol et

### "HATA: Yetersiz bakiye"
✓ Başlangıç bakiye: $10,000
✓ Fiyatları kontrol: `PORTFOLIO` komutunu çalıştır

### "UNKNOWN_COMMAND"
✓ Komut yazımı kontrol et (BUY, SELL, PORTFOLIO, vb.)

---

## 📊 Hisse Sembolleri ve Başlangıç Fiyatları

| Sembol | Fiyat | Volatilite |
|--------|-------|-----------|
| DOGE | $0.25 | Yüksek |
| HODL | $15.50 | Orta |
| MOON | $8.75 | Yüksek |
| LAMBO | $120.00 | Düşük |
| ROCKET | $45.30 | Orta |
| DIAMOND | $99.99 | Yüksek |

---

## 🌐 Ağ Mimarisi

```
┌─────────────────────────────────────┐
│   SUNUCU (Port 5000 TCP + 5001 UDP) │
└──────────┬──────────────────────────┘
           │
    ┌──────┴───────┐
    │              │
┌───▼──┐       ┌──▼───┐
│Trader│       │Trader│
│  1   │       │  2   │
└──────┘       └──────┘
```

---

## 🎓 Öğrenme Noktaları

Bu proje şunları öğretir:
- ✅ TCP soketi (TcpListener, TcpClient)
- ✅ UDP broadcast'i (UdpClient)
- ✅ Multi-threading (Thread sınıfı)
- ✅ Network protokolleri
- ✅ Client-Server mimarisi
- ✅ C# ile ağ programlama

---

## 📝 Paper Yazımı için Başlangıç

Giriş Bölümü Şablonu:
```
"Bu çalışmada, finansal piyasaları simüle eden bir dağıtık 
ticaret sistemi sunmaktayız. Sistem, TCP protokolü ile güvenilir 
alım-satım işlemleri ve UDP protokolü ile canlı fiyat yayını 
sağlamaktadır. Client-Server mimarisi ile 10 ve üzeri eş zamanlı 
kullanıcı desteği mümkündür."
```

Yöntem Bölümü Şablonu:
```
"Sistem üç ana bileşenden oluşmaktadır:
1. ExchangeServer: Piyasa verisi yönetimi ve işlem işleme
2. ClientHandler: Per-client thread ile eş zamanlılık
3. TraderClient: Kullanıcı arayüzü ve network iletişimi

TCP-UDP kombinasyonu ile hız ve güvenilirliği dengelemektedir."
```

---

**Son Not:** Tüm kod açık ve hazırdır. Şimdi Paper yazabileceğin ve geliştirmelere başlayabileceğin tam bir temel vardır! 🚀
