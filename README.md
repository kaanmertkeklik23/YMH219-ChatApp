# YMH219-ChatApp — TCP/IP İstemci-Sunucu Chat Uygulaması

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında `TcpListener`, `TcpClient`, `NetworkStream`, `StreamReader`/`StreamWriter` ve asenkron programlama (`async`/`await`) kullanılarak geliştirilmiş çok istemcili bir **İstemci-Sunucu Sohbet (Chat)** masaüstü uygulamasıdır.

## Kullanılan Teknolojiler ve Kütüphaneler

- **Dil & Platform:** C# 12 · .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Ağ & Asenkron İletişim:** `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`), `System.IO` (`StreamReader`, `StreamWriter`), `System.Threading.Tasks` (`async`/`await`)

## Kurulum ve Çalıştırma Adımları

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/kaanmertkeklik23/YMH219-ChatApp.git
   cd YMH219-ChatApp
   ```
2. Uygulamayı derleyin ve çalıştırın:
   ```bash
   dotnet run
   ```
3. **Kullanım:**
   - Sol panelden **`Sunucuyu Başlat`** butonuna tıklayarak TCP sunucusunu ayağa kaldırın.
   - Sağ panelden kullanıcı adınızı girip **`Bağlan`** butonuna tıklayın.
   - Aynı bilgisayarda ikinci veya üçüncü bir istemci açmak için **`+ İkinci İstemci Penceresi Aç`** butonuna tıklayabilir ya da ikinci bir `dotnet run` örneği çalıştırabilirsiniz.

## Uygulamanın Temel Özellikleri

- **TCP Sunucu ve Bağlı İstemci Listesi:** Sunucu başlatıldığında bağlanan tüm istemcilerin kullanıcı adı, `IP:Port` uç noktası ve bağlanma saati canlı olarak listelenir.
- **Çoklu İstemci ve Eş Zamanlı Arayüz Güncelleme:** Birden fazla istemci aynı sohbet odasına katılabilir; mesajlar arka plan görevlerinden `BeginInvoke` ile thread-safe biçimde arayüze yansıtılır.
- **Zaman Damgalı Genel ve Özel Mesajlaşma:** İstemciler tüm odaya (`Herkes`) mesaj gönderebildiği gibi listeden belirli bir kullanıcıyı seçerek yalnızca o kişiye **Özel Mesaj (`[ÖZEL -> Kullanıcı]`)** gönderebilir.
- **Hata Yönetimi:** Sunucu kapalıyken bağlanma denemesi veya ani bağlantı kopmaları yakalanarak uygulama kapanmadan kullanıcıya bildirilir.
- **Sohbet Geçmişini `.TXT` Olarak Kaydetme:** Tüm mesaj geçmişi zaman damgasıyla birlikte metin dosyasına aktarılabilir.

## Ekran Görüntüleri

### 1. Sunucu Aktifken Bağlı İstemciler ve Genel Oda Mesajlaşması
![Genel Sohbet Görünümü](screenshots/ekran1.png)

### 2. Çoklu İstemci Katılımı ve Kullanıcılar Arası Özel Mesajlaşma
![Özel Mesajlaşma Görünümü](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Varsayılan olarak yerel ağ (`127.0.0.1` / LAN) üzerinde TCP soketleriyle çalışmaktadır.

## Öğrenci Bilgileri

- **Ad Soyad:** Kaan Mert KEKLİK
- **Öğrenci Numarası:** 250541053
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
