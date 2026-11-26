# YMH219 - İstemci-Sunucu Chat Uygulaması

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, TCP/IP soketleri ve asenkron programlama (`async/await`) mimarisine dayalı bir Windows Forms sohbet (Chat) uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın amacı; `TcpListener` ve `TcpClient` sınıfları üzerinden yerel ağda/bilgisayarda istemci-sunucu (Client-Server) iletişimini sağlamak, ağ akışlarını (`NetworkStream`, `StreamReader`, `StreamWriter`) yönetmek ve nesne tabanlı mimariyle arayüzü asenkron olarak eş zamanlı güncellemektir.

---

## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C# 13 / .NET 10.0
- **Platform:** Windows Forms (WinForms Desktop)
- **Ağ Protokolü:** TCP/IP (`System.Net.Sockets`)
- **Asenkron Mimari:** `Task`, `async/await`, `CancellationToken`
- **Dosya İşlemleri:** `System.IO` (`StreamWriter`, `SaveFileDialog`)
- **IDE:** Visual Studio 2022 / 2026
- **Versiyon Kontrol:** Git & GitHub

---

## 📦 Kurulum ve Çalıştırma Adımları
1. Bu repository'yi bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone https://github.com/EcenurUner/YMH219-ChatApp.git
   ```
2. Visual Studio ile `YMH219-ChatApp.sln` çözüm dosyasını açın.
3. Çözümü derleyin (**Build > Build Solution** veya `Ctrl+Shift+B`).
4. **F5** tuşuna basarak uygulamayı başlatın.
5. **Sunucu Başlatma:** "Sunucu Yönetimi" sekmesinden **Sunucuyu Başlat** butonuna basın.
6. **Sohbete Bağlanma:** "Sohbet Odası" sekmesine geçip kullanıcı adınızı girerek **Bağlan** butonuna basın ve mesajlaşmaya başlayın!

---

## 🎮 Uygulamanın Temel Özellikleri
- **Sunucu Yönetimi (Server Mode):**
  - Belirtilen port (örn: 5000) üzerinden gelen bağlantıları asenkron dinler.
  - **Bağlı İstemciler Paneli:** Odaya bağlı tüm kullanıcıları; Kullanıcı Adı, IP:Port bilgisi ve bağlantı saatiyle dinamik listeler.
  - **Sunucu Olay Günlüğü:** Katılma, ayrılma ve mesajlaşma trafiğini anlık loglar.
- **İstemci Sohbet Odası (Client Mode):**
  - İstemciler kullanıcı adıyla sunucuya bağlanır ve bağlantıyı güvenli şekilde kesebilir.
  - Odaya katılan ve ayrılan kullanıcılar tüm odaya sistem duyurusu olarak bildirilir.
  - Tüm mesajlar saniyesine kadar zaman damgası ve gönderici adıyla listelenir.
  - Hata durumunda uygulama çökmeden kullanıcıya anlaşılır hata mesajı gösterilir.
- **İsteğe Bağlı Bonus Özellikler:**
  - **Çoklu İstemci (Broadcast):** Birden fazla istemci aynı anda odaya katılıp grup sohbeti yapabilir.
  - **Sohbet Geçmişini Kaydetme:** Sohbet dökümü tek tıkla `.txt` formatında bilgisayara kaydedilebilir.

---

## 🏗️ Nesne Tabanlı Tasarım (OOP) Mimarisi
- **`ChatMessage.cs`**: Ağ üzerinden iletilen mesaj paketlerini modeller; gönderen, zaman, mesaj tipi ve metin alanlarını içerir.
- **`ChatServer.cs`**: `TcpListener` tabanlı sunucu sınıfıdır. Yeni gelen bağlantıları karşılar, bağlı istemcileri yönetir ve gelen mesajları odadaki tüm kullanıcılara asenkron dağıtır (Broadcast).
- **`ChatClient.cs`**: `TcpClient` tabanlı istemci sınıfıdır. Sunucuyla asenkron soket bağlantısı kurar, arka planda gelen mesajları dinler ve olay tabanlı (event-driven) olarak arayüze iletir.
- **`Form1.cs`**: Sunucu ve İstemci sekmelerini modern ve duyarlı bir şekilde barındıran kullanıcı arayüzüdür.

---

## 📸 Ekran Görüntüleri
### 1. Sohbet Odası (İstemci Mesajlaşma Ekranı)
![Sohbet Odası](YMH219-ChatApp/YMH219-ChatApp/screenshot1.png)

### 2. Sunucu Yönetimi (Bağlı İstemciler ve Olay Günlüğü)
![Sunucu Yönetimi](YMH219-ChatApp/YMH219-ChatApp/screenshot2.png)


---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama yerel ağda veya yerel makinede (`127.0.0.1`) çalışacak şekilde optimize edilmiştir.
- Gelecek versiyonlarda uçtan uca şifreleme ve özel mesajlaşma (DM) sekmesi eklenebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
