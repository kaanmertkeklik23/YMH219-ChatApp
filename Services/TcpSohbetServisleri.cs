using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using YMH219_ChatApp.Models;

namespace YMH219_ChatApp.Services
{
    public class TcpSohbetSunucusu
    {
        private TcpListener _listener;
        private bool _calisiyor;
        private readonly object _kilit = new object();

        public List<BagliIstemciBilgisi> BagliIstemciler { get; } = new List<BagliIstemciBilgisi>();
        public bool Calisiyor => _calisiyor;

        public event Action<string> SunucuLogOlustu;
        public event Action IstemciListesiDegisti;

        public void Baslat(int port)
        {
            if (_calisiyor) return;

            _listener = new TcpListener(IPAddress.Loopback, port);
            _listener.Start();
            _calisiyor = true;
            SunucuLogOlustu?.Invoke($"Sunucu 127.0.0.1:{port} adresinde başlatıldı.");

            Task.Run(KabulDongusuAsync);
        }

        public void Durdur()
        {
            if (!_calisiyor) return;
            _calisiyor = false;

            try { _listener?.Stop(); } catch { }

            lock (_kilit)
            {
                foreach (var ist in BagliIstemciler)
                {
                    try { ist.Client?.Close(); } catch { }
                }
                BagliIstemciler.Clear();
            }

            IstemciListesiDegisti?.Invoke();
            SunucuLogOlustu?.Invoke("Sunucu durduruldu ve tüm bağlantılar kapatıldı.");
        }

        private async Task KabulDongusuAsync()
        {
            while (_calisiyor)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => IstemciDinleAsync(client));
                }
                catch
                {
                    if (!_calisiyor) break;
                }
            }
        }

        private async Task IstemciDinleAsync(TcpClient client)
        {
            BagliIstemciBilgisi bilgi = null;
            try
            {
                NetworkStream stream = client.GetStream();
                using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                // İlk satır: JOIN|KullaniciAdi
                string ilkSatir = await reader.ReadLineAsync();
                string kullaniciAdi = "Misafir";
                if (!string.IsNullOrWhiteSpace(ilkSatir) && ilkSatir.StartsWith("JOIN|"))
                {
                    kullaniciAdi = ilkSatir.Substring(5).Trim();
                }

                bilgi = new BagliIstemciBilgisi
                {
                    KullaniciAdi = kullaniciAdi,
                    stringUcNokta = client.Client.RemoteEndPoint?.ToString() ?? "127.0.0.1",
                    BaglanmaZamani = DateTime.Now,
                    Client = client,
                    Writer = writer
                };

                lock (_kilit)
                {
                    BagliIstemciler.Add(bilgi);
                }

                SunucuLogOlustu?.Invoke($"İstemci bağlandı: {bilgi}");
                IstemciListesiDegisti?.Invoke();
                await YayinlaAsync($"SYS|{kullaniciAdi} sohbet odasına katıldı.", null);

                while (_calisiyor && client.Connected)
                {
                    string satir = await reader.ReadLineAsync();
                    if (satir == null) break;

                    // Format: MSG|Gonderen|Alici|Icerik
                    string[] parcalar = satir.Split('|', 4);
                    if (parcalar.Length == 4 && parcalar[0] == "MSG")
                    {
                        string gonderen = parcalar[1];
                        string alici = parcalar[2];
                        string icerik = parcalar[3];

                        var mesaj = new SohbetMesaji
                        {
                            Zaman = DateTime.Now,
                            Gonderen = gonderen,
                            Alici = alici,
                            Icerik = icerik
                        };

                        SunucuLogOlustu?.Invoke(mesaj.ToString());
                        await YayinlaAsync($"CHAT|{mesaj}", alici == "Herkes" ? null : alici, gonderen);
                    }
                }
            }
            catch (Exception ex)
            {
                if (_calisiyor)
                    SunucuLogOlustu?.Invoke($"İstemci bağlantı uyarısı: {ex.Message}");
            }
            finally
            {
                if (bilgi != null)
                {
                    lock (_kilit)
                    {
                        BagliIstemciler.Remove(bilgi);
                    }
                    try { client.Close(); } catch { }
                    SunucuLogOlustu?.Invoke($"İstemci ayrıldı: {bilgi.KullaniciAdi}");
                    IstemciListesiDegisti?.Invoke();
                    await YayinlaAsync($"SYS|{bilgi.KullaniciAdi} sohbetten ayrıldı.", null);
                }
            }
        }

        private async Task YayinlaAsync(string hamVeri, string hedefKullanici, string gonderen = null)
        {
            List<BagliIstemciBilgisi> hedefler;
            lock (_kilit)
            {
                if (string.IsNullOrEmpty(hedefKullanici))
                {
                    hedefler = BagliIstemciler.ToList();
                }
                else
                {
                    hedefler = BagliIstemciler
                        .Where(x => x.KullaniciAdi.Equals(hedefKullanici, StringComparison.OrdinalIgnoreCase) ||
                                    (!string.IsNullOrEmpty(gonderen) && x.KullaniciAdi.Equals(gonderen, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }
            }

            foreach (var h in hedefler)
            {
                try
                {
                    await h.Writer.WriteLineAsync(hamVeri);
                }
                catch
                {
                    // Kopmuş istemci
                }
            }
        }
    }

    public class TcpSohbetIstemcisi
    {
        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private bool _bagli;

        public string KullaniciAdi { get; private set; } = "";
        public bool Bagli => _bagli && _client != null && _client.Connected;

        public event Action<string> MesajAlindi;
        public event Action<string> BaglantiDurumuDegisti;

        public async Task<(bool Basarili, string Hata)> BaglanAsync(string host, int port, string kullaniciAdi)
        {
            try
            {
                if (Bagli) BaglantiyiKes();

                KullaniciAdi = kullaniciAdi;
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);

                NetworkStream stream = _client.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                _bagli = true;

                await _writer.WriteLineAsync($"JOIN|{KullaniciAdi}");
                BaglantiDurumuDegisti?.Invoke($"Bağlandı ({KullaniciAdi} -> {host}:{port})");

                _ = Task.Run(DinleAsync);
                return (true, "");
            }
            catch (Exception ex)
            {
                _bagli = false;
                BaglantiDurumuDegisti?.Invoke("Bağlantı Hatası");
                return (false, $"Sunucuya bağlanılamadı ({host}:{port}): {ex.Message}");
            }
        }

        public async Task<(bool Basarili, string Hata)> MesajGonderAsync(string alici, string icerik)
        {
            if (!Bagli)
                return (false, "Mesaj göndermek için önce sunucuya bağlanmalısınız.");

            try
            {
                string hedef = string.IsNullOrWhiteSpace(alici) ? "Herkes" : alici.Trim();
                await _writer.WriteLineAsync($"MSG|{KullaniciAdi}|{hedef}|{icerik}");
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, $"Mesaj gönderilemedi: {ex.Message}");
            }
        }

        private async Task DinleAsync()
        {
            try
            {
                while (_bagli && _client != null && _client.Connected)
                {
                    string satir = await _reader.ReadLineAsync();
                    if (satir == null) break;

                    if (satir.StartsWith("SYS|"))
                    {
                        MesajAlindi?.Invoke($"[{DateTime.Now:HH:mm:ss}] * {satir.Substring(4)}");
                    }
                    else if (satir.StartsWith("CHAT|"))
                    {
                        MesajAlindi?.Invoke(satir.Substring(5));
                    }
                }
            }
            catch
            {
                // Bağlantı koptu
            }
            finally
            {
                if (_bagli)
                {
                    _bagli = false;
                    BaglantiDurumuDegisti?.Invoke("Bağlantı Kesildi");
                }
            }
        }

        public void BaglantiyiKes()
        {
            _bagli = false;
            try { _writer?.Close(); } catch { }
            try { _reader?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            BaglantiDurumuDegisti?.Invoke("Bağlantı Kesildi");
        }
    }
}
