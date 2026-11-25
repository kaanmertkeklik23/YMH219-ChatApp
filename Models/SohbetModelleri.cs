using System;
using System.IO;
using System.Net.Sockets;

namespace YMH219_ChatApp.Models
{
    public class BagliIstemciBilgisi
    {
        public string KullaniciAdi { get; set; } = "";
        public string stringUcNokta { get; set; } = "";
        public DateTime BaglanmaZamani { get; set; } = DateTime.Now;
        public TcpClient Client { get; set; }
        public StreamWriter Writer { get; set; }

        public override string ToString()
        {
            return $"{KullaniciAdi} ({stringUcNokta}) - {BaglanmaZamani:HH:mm:ss}";
        }
    }

    public class SohbetMesaji
    {
        public DateTime Zaman { get; set; } = DateTime.Now;
        public string Gonderen { get; set; } = "";
        public string Alici { get; set; } = "Herkes";
        public string Icerik { get; set; } = "";
        public bool OzelMesajMi => !string.IsNullOrEmpty(Alici) && Alici != "Herkes";

        public override string ToString()
        {
            string etiket = OzelMesajMi ? $"[ÖZEL -> {Alici}]" : "[GENEL]";
            return $"[{Zaman:HH:mm:ss}] {etiket} {Gonderen}: {Icerik}";
        }
    }
}
