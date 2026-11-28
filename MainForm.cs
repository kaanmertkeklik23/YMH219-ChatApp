using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YMH219_ChatApp.Services;

namespace YMH219_ChatApp
{
    public class MainForm : Form
    {
        private readonly TcpSohbetSunucusu _sunucu = new TcpSohbetSunucusu();
        private readonly TcpSohbetIstemcisi _istemci1 = new TcpSohbetIstemcisi();

        private EliteHeaderBar _header;
        private EliteStatCard _statSunucu;
        private EliteStatCard _statAktifIstemci;
        private EliteStatCard _statOturum;

        private EliteTextField _txtPort;
        private EliteButton _btnSunucuBaslat;
        private EliteButton _btnSunucuDurdur;
        private EliteVirtualList<string> _lstBagliIstemciler;
        private EliteVirtualList<string> _lstSunucuLog;

        private EliteTextField _txtHost;
        private EliteTextField _txtKullaniciAdi;
        private EliteButton _btnBaglan;
        private EliteButton _btnBaglantiKes;
        private EliteButton _btnYeniIstemciPenceresi;
        private EliteVirtualList<string> _lstSohbet;
        private EliteSelect _cmbAlici;
        private EliteTextField _txtMesaj;
        private EliteButton _btnGonder;
        private EliteButton _btnGecmisKaydet;
        private Label _lblAltDurum;

        public MainForm(bool sadeceIstemciModu = false)
        {
            AutoScaleMode = AutoScaleMode.None;
            InitializeComponents(sadeceIstemciModu);
            OlaylariBagla();
        }

        private void InitializeComponents(bool sadeceIstemciModu)
        {
            Text = sadeceIstemciModu
                ? "YMH219 — NexusChat Pro | İkinci İstemci Oturumu"
                : "YMH219 — NexusChat Pro | TCP/IP İstemci-Sunucu Ağ İletişim Stüdyosu";
            ClientSize = new Size(1060, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = EliteTheme.BgCanvas;
            ForeColor = EliteTheme.TextPrimary;
            Font = EliteTheme.Font(13f);

            _header = new EliteHeaderBar
            {
                Title = "NEXUSCHAT PRO  —  TCP/IP İstemci-Sunucu Eş Zamanlı Sohbet Sistemi",
                Subtitle = "TcpListener & TcpClient  •  NetworkStream Async/Await  •  Çoklu Oda & Özel Mesajlaşma (Direct Message)",
                BadgeText = "● TCP SOCKET ENGINE",
                AccentColor = EliteTheme.AccentTeal
            };

            // Üst KPI Durum Kartları
            _statSunucu = new EliteStatCard
            {
                Location = new Point(20, 84),
                Size = new Size(330, 72),
                Title = "TCP SUNUCU DURUMU",
                Value = "● KAPALI",
                Subtitle = "127.0.0.1:5050 hazır",
                AccentColor = EliteTheme.AccentRose
            };

            _statAktifIstemci = new EliteStatCard
            {
                Location = new Point(365, 84),
                Size = new Size(330, 72),
                Title = "BAĞLI İSTEMCİ SAYISI",
                Value = "0 İstemci",
                Subtitle = "Çoklu oturum desteği aktif",
                AccentColor = EliteTheme.AccentBlue
            };

            _statOturum = new EliteStatCard
            {
                Location = new Point(710, 84),
                Size = new Size(330, 72),
                Title = "AKTİF İSTEMCİ OTURUMU",
                Value = "● BAĞLI DEĞİL",
                Subtitle = "Kullanıcı girişi bekleniyor",
                AccentColor = EliteTheme.AccentAmber
            };

            // Sol Kart: TCP Sunucu Yönetimi ve Bağlı İstemciler
            EliteCardPanel pnlSunucu = new EliteCardPanel
            {
                Location = new Point(20, 170),
                Size = new Size(390, 464),
                AccentStripeColor = EliteTheme.AccentTeal,
                SectionTitle = "1. TCP SUNUCU KONTROLÜ (TcpListener)"
            };

            Label lblPort = new Label
            {
                Text = "Port:",
                Location = new Point(16, 44),
                Size = new Size(38, 22),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(12f)
            };
            _txtPort = new EliteTextField("5050")
            {
                Location = new Point(56, 38),
                Size = new Size(74, 34),
                Text = "5050"
            };

            _btnSunucuBaslat = new EliteButton
            {
                Text = "● Başlat",
                Location = new Point(138, 38),
                Size = new Size(118, 34),
                ColorTop = EliteTheme.AccentEmerald,
                ColorBottom = Color.FromArgb(5, 150, 105)
            };
            _btnSunucuBaslat.Click += (s, e) => SunucuBaslat();

            _btnSunucuDurdur = new EliteButton
            {
                Text = "■ Durdur",
                Location = new Point(264, 38),
                Size = new Size(110, 34),
                ColorTop = EliteTheme.AccentRose,
                ColorBottom = Color.FromArgb(225, 29, 72),
                Enabled = false
            };
            _btnSunucuDurdur.Click += (s, e) => SunucuDurdur();

            Label lblBaglilar = new Label
            {
                Text = "BAĞLANAN İSTEMCİLER (KULLANICI • IP:PORT • SAAT)",
                Location = new Point(16, 82),
                Size = new Size(358, 18),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(10.5f)
            };

            _lstBagliIstemciler = new EliteVirtualList<string>
            {
                Location = new Point(16, 102),
                Size = new Size(358, 134),
                ItemHeight = 32,
                ItemRenderer = RenderIstemciRow
            };

            Label lblLog = new Label
            {
                Text = "SUNUCU AĞ TRAFİK GÜNLÜĞÜ (REAL-TIME LOG)",
                Location = new Point(16, 246),
                Size = new Size(358, 18),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(10.5f)
            };

            _lstSunucuLog = new EliteVirtualList<string>
            {
                Location = new Point(16, 266),
                Size = new Size(358, 182),
                ItemHeight = 28,
                ItemRenderer = RenderLogRow
            };

            pnlSunucu.Controls.AddRange(new Control[]
            {
                lblPort, _txtPort, _btnSunucuBaslat, _btnSunucuDurdur,
                lblBaglilar, _lstBagliIstemciler, lblLog, _lstSunucuLog
            });

            // Sağ Kart: İstemci Sohbet Ekranı
            EliteCardPanel pnlIstemci = new EliteCardPanel
            {
                Location = new Point(425, 170),
                Size = new Size(615, 464),
                AccentStripeColor = EliteTheme.AccentBlue,
                SectionTitle = "2. İSTEMCİ SOHBET TERMİNALİ (TcpClient)"
            };

            _btnYeniIstemciPenceresi = new EliteButton
            {
                Text = "+ Yeni İstemci Penceresi",
                Location = new Point(422, 8),
                Size = new Size(176, 26),
                ColorTop = EliteTheme.AccentIndigo,
                ColorBottom = Color.FromArgb(79, 70, 229)
            };
            _btnYeniIstemciPenceresi.Click += (s, e) =>
            {
                var yeniForm = new MainForm(true);
                yeniForm.Show();
            };

            Label lblHost = new Label
            {
                Text = "IP:",
                Location = new Point(16, 44),
                Size = new Size(26, 22),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(12f)
            };
            _txtHost = new EliteTextField("127.0.0.1")
            {
                Location = new Point(44, 38),
                Size = new Size(110, 34),
                Text = "127.0.0.1"
            };

            Label lblKul = new Label
            {
                Text = "Kullanıcı:",
                Location = new Point(164, 44),
                Size = new Size(64, 22),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(12f)
            };
            _txtKullaniciAdi = new EliteTextField("Kullanıcı adı")
            {
                Location = new Point(230, 38),
                Size = new Size(136, 34),
                Text = sadeceIstemciModu ? "Ahmet_23" : "KaanMert"
            };

            _btnBaglan = new EliteButton
            {
                Text = "Bağlan",
                Location = new Point(376, 38),
                Size = new Size(106, 34),
                ColorTop = EliteTheme.AccentBlue,
                ColorBottom = Color.FromArgb(37, 99, 235)
            };
            _btnBaglan.Click += async (s, e) => await IstemciBaglanAsync();

            _btnBaglantiKes = new EliteButton
            {
                Text = "Bağlantı Kes",
                Location = new Point(490, 38),
                Size = new Size(108, 34),
                ColorTop = Color.FromArgb(71, 85, 105),
                ColorBottom = Color.FromArgb(51, 65, 85),
                Enabled = false
            };
            _btnBaglantiKes.Click += (s, e) => IstemciBaglantiKes();

            Label lblSohbetAkisi = new Label
            {
                Text = "CANLI MESAJ AKIŞI (ZAMAN BİLGİSİ • KANAL/ÖZEL ETİKETİ • GÖNDEREN • MESAJ)",
                Location = new Point(16, 82),
                Size = new Size(580, 18),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(10.5f)
            };

            _lstSohbet = new EliteVirtualList<string>
            {
                Location = new Point(16, 102),
                Size = new Size(582, 286),
                ItemHeight = 36,
                ItemRenderer = RenderSohbetRow
            };

            Label lblHedef = new Label
            {
                Text = "ALICI (GENEL / ÖZEL):",
                Location = new Point(16, 396),
                Size = new Size(135, 16),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(10f)
            };
            _cmbAlici = new EliteSelect
            {
                Location = new Point(16, 414),
                Size = new Size(135, 34)
            };
            _cmbAlici.SetItems("Herkes", "Ahmet_YMH", "Zeynep_23");

            Label lblMesaj = new Label
            {
                Text = "MESAJ İÇERİĞİ:",
                Location = new Point(160, 396),
                Size = new Size(220, 16),
                ForeColor = EliteTheme.TextSecondary,
                Font = EliteTheme.SemiBold(10f)
            };
            _txtMesaj = new EliteTextField("Mesajınızı yazın...")
            {
                Location = new Point(160, 414),
                Size = new Size(236, 34)
            };
            _txtMesaj.InnerTextBox.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await MesajGonderAsync();
                }
            };

            _btnGonder = new EliteButton
            {
                Text = "Gönder",
                Location = new Point(404, 414),
                Size = new Size(94, 34),
                ColorTop = EliteTheme.AccentEmerald,
                ColorBottom = Color.FromArgb(5, 150, 105)
            };
            _btnGonder.Click += async (s, e) => await MesajGonderAsync();

            _btnGecmisKaydet = new EliteButton
            {
                Text = ".TXT Kaydet",
                Location = new Point(504, 414),
                Size = new Size(94, 34),
                ColorTop = EliteTheme.AccentTeal,
                ColorBottom = Color.FromArgb(13, 148, 136)
            };
            _btnGecmisKaydet.Click += (s, e) => SohbetGecmisiniKaydet();

            pnlIstemci.Controls.AddRange(new Control[]
            {
                _btnYeniIstemciPenceresi,
                lblHost, _txtHost, lblKul, _txtKullaniciAdi, _btnBaglan, _btnBaglantiKes,
                lblSohbetAkisi, _lstSohbet,
                lblHedef, _cmbAlici, lblMesaj, _txtMesaj, _btnGonder, _btnGecmisKaydet
            });

            // Alt Bilgi Çubuğu
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(14, 20, 34)
            };
            _lblAltDurum = new Label
            {
                Text = "Hazır. Önce Sunucuyu Başlatın, ardından Bağlan butonuna tıklayın.",
                Location = new Point(20, 7),
                Size = new Size(1020, 18),
                Font = EliteTheme.Mono(12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248)
            };
            pnlAlt.Controls.Add(_lblAltDurum);

            Controls.AddRange(new Control[] { _header, _statSunucu, _statAktifIstemci, _statOturum, pnlSunucu, pnlIstemci, pnlAlt });

            FormClosing += (s, e) =>
            {
                _istemci1.BaglantiyiKes();
                _sunucu.Durdur();
            };
        }

        private void RenderIstemciRow(Graphics g, string text, Rectangle row, int index, bool secili)
        {
            using (SolidBrush bg = new SolidBrush(index % 2 == 0 ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd))
            using (SolidBrush dot = new SolidBrush(EliteTheme.AccentEmerald))
            using (Font f = EliteTheme.Mono(11.5f, FontStyle.Bold))
            {
                g.FillRectangle(bg, row);
                g.FillEllipse(dot, row.X + 8, row.Y + (row.Height - 8) / 2, 8, 8);
                TextRenderer.DrawText(g, text, f, new Rectangle(row.X + 22, row.Y, row.Width - 26, row.Height),
                    EliteTheme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }

        private void RenderLogRow(Graphics g, string text, Rectangle row, int index, bool secili)
        {
            using (SolidBrush bg = new SolidBrush(index % 2 == 0 ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd))
            using (Font f = EliteTheme.Mono(11f))
            {
                g.FillRectangle(bg, row);
                TextRenderer.DrawText(g, text, f, new Rectangle(row.X + 6, row.Y, row.Width - 10, row.Height),
                    EliteTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }

        private void RenderSohbetRow(Graphics g, string text, Rectangle row, int index, bool secili)
        {
            bool isSystem = text.Contains(" * ");
            bool isPrivate = text.Contains("[ÖZEL");

            Color bgCol = isPrivate ? Color.FromArgb(46, 26, 71) :
                          (isSystem ? Color.FromArgb(16, 38, 48) : (index % 2 == 0 ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd));
            Color accentCol = isPrivate ? Color.FromArgb(192, 132, 252) :
                              (isSystem ? EliteTheme.AccentTeal : EliteTheme.AccentBlue);

            using (GraphicsPath path = EliteTheme.RoundedRect(row, 6))
            using (SolidBrush bg = new SolidBrush(bgCol))
            using (SolidBrush bar = new SolidBrush(accentCol))
            using (Font f = EliteTheme.Mono(11.5f, isPrivate ? FontStyle.Bold : FontStyle.Regular))
            {
                g.FillPath(bg, path);
                g.FillRectangle(bar, row.X, row.Y + 4, 3, row.Height - 8);
                TextRenderer.DrawText(g, text, f, new Rectangle(row.X + 10, row.Y, row.Width - 14, row.Height),
                    isSystem ? Color.FromArgb(153, 246, 228) : EliteTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }

        private void OlaylariBagla()
        {
            _sunucu.SunucuLogOlustu += msg => GuvenliUi(() =>
            {
                _lstSunucuLog.AddItem($"[{DateTime.Now:HH:mm:ss}] {msg}");
            });

            _sunucu.IstemciListesiDegisti += () => GuvenliUi(() =>
            {
                var list = _sunucu.BagliIstemciler.Select(x => x.ToString()).ToList();
                _lstBagliIstemciler.SetItems(list, false);

                var alicilar = new List<string> { "Herkes" };
                foreach (var ist in _sunucu.BagliIstemciler)
                {
                    if (!alicilar.Contains(ist.KullaniciAdi))
                        alicilar.Add(ist.KullaniciAdi);
                }
                _cmbAlici.SetItems(alicilar.ToArray());

                _statAktifIstemci.Value = $"{_sunucu.BagliIstemciler.Count} İstemci";
                _statAktifIstemci.Subtitle = _sunucu.BagliIstemciler.Count > 0 ? "Oda iletişimi aktif" : "Bağlantı bekleniyor";
                _statAktifIstemci.Invalidate();
            });

            _istemci1.MesajAlindi += msg => GuvenliUi(() =>
            {
                _lstSohbet.AddItem(msg);
            });

            _istemci1.BaglantiDurumuDegisti += durum => GuvenliUi(() =>
            {
                bool bagli = _istemci1.Bagli;
                _btnBaglan.Enabled = !bagli;
                _btnBaglantiKes.Enabled = bagli;
                _btnBaglan.Invalidate();
                _btnBaglantiKes.Invalidate();

                _statOturum.Value = bagli ? $"● {_istemci1.KullaniciAdi}" : "● BAĞLI DEĞİL";
                _statOturum.Subtitle = durum;
                _statOturum.AccentColor = bagli ? EliteTheme.AccentEmerald : EliteTheme.AccentRose;
                _statOturum.Invalidate();
            });
        }

        private void GuvenliUi(Action islem)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }

        private void SunucuBaslat()
        {
            if (!int.TryParse(_txtPort.Text.Trim(), out int port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Lütfen 1024-65535 arasında geçerli bir port numarası giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _sunucu.Baslat(port);
                _btnSunucuBaslat.Enabled = false;
                _btnSunucuDurdur.Enabled = true;
                _btnSunucuBaslat.Invalidate();
                _btnSunucuDurdur.Invalidate();

                _statSunucu.Value = $"● AKTİF (:{port})";
                _statSunucu.Subtitle = $"127.0.0.1:{port} dinleniyor";
                _statSunucu.AccentColor = EliteTheme.AccentEmerald;
                _statSunucu.Invalidate();

                _lblAltDurum.Text = $"Sunucu 127.0.0.1:{port} üzerinde aktif ve istemci bağlantılarını kabul ediyor.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SunucuDurdur()
        {
            _sunucu.Durdur();
            _btnSunucuBaslat.Enabled = true;
            _btnSunucuDurdur.Enabled = false;
            _btnSunucuBaslat.Invalidate();
            _btnSunucuDurdur.Invalidate();

            _statSunucu.Value = "● DURDURULDU";
            _statSunucu.Subtitle = "Port dinleme kapalı";
            _statSunucu.AccentColor = EliteTheme.AccentRose;
            _statSunucu.Invalidate();

            _lblAltDurum.Text = "Sunucu durduruldu.";
        }

        private async Task IstemciBaglanAsync()
        {
            if (string.IsNullOrWhiteSpace(_txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(_txtPort.Text.Trim(), out int port))
                port = 5050;

            var sonuc = await _istemci1.BaglanAsync(_txtHost.Text.Trim(), port, _txtKullaniciAdi.Text.Trim());
            if (!sonuc.Basarili)
            {
                _lblAltDurum.Text = sonuc.Hata;
                MessageBox.Show(sonuc.Hata, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                _lblAltDurum.Text = $"'{_txtKullaniciAdi.Text}' kullanıcısı sunucuya başarıyla bağlandı.";
            }
        }

        private void IstemciBaglantiKes()
        {
            _istemci1.BaglantiyiKes();
            _lblAltDurum.Text = "İstemci bağlantısı kullanıcı tarafından sonlandırıldı.";
        }

        private async Task MesajGonderAsync()
        {
            if (string.IsNullOrWhiteSpace(_txtMesaj.Text))
                return;

            var sonuc = await _istemci1.MesajGonderAsync(_cmbAlici.Text, _txtMesaj.Text.Trim());
            if (!sonuc.Basarili)
            {
                _lblAltDurum.Text = sonuc.Hata;
                MessageBox.Show(sonuc.Hata, "Mesaj Gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                _txtMesaj.Clear();
            }
        }

        private void SohbetGecmisiniKaydet()
        {
            if (_lstSohbet.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"SohbetGecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("=== YMH219 CHAT UYGULAMASI SOHBET GEÇMİŞİ ===");
                        foreach (var item in _lstSohbet.Items)
                            sw.WriteLine(item);
                    }
                    _lblAltDurum.Text = $"Sohbet geçmişi dosyaya kaydedildi: {Path.GetFileName(sfd.FileName)}";
                }
            }
        }

        public void CaptureScreenshots(string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            Show();

            int port = 5050;
            _txtPort.Text = port.ToString();
            _btnSunucuBaslat.Enabled = false;
            _btnSunucuDurdur.Enabled = true;
            _btnBaglan.Enabled = false;
            _btnBaglantiKes.Enabled = true;

            _header.BadgeText = "● 2 CLIENTS ONLINE";
            _header.AccentColor = EliteTheme.AccentEmerald;

            _statSunucu.Value = $"● AKTİF (:{port})";
            _statSunucu.Subtitle = $"127.0.0.1:{port} dinleniyor";
            _statSunucu.AccentColor = EliteTheme.AccentEmerald;

            _statAktifIstemci.Value = "2 Aktif İstemci";
            _statAktifIstemci.Subtitle = "Oda iletişimi aktif";
            _statAktifIstemci.AccentColor = EliteTheme.AccentBlue;

            _statOturum.Value = "● KaanMert (Bağlı)";
            _statOturum.Subtitle = $"Sunucu: 127.0.0.1:{port}";
            _statOturum.AccentColor = EliteTheme.AccentEmerald;

            _lstBagliIstemciler.SetItems(new[]
            {
                "KaanMert (127.0.0.1:52140) - 20:50:12",
                "Ahmet_YMH (127.0.0.1:52144) - 20:50:15"
            }, false);

            _lstSunucuLog.SetItems(new[]
            {
                "[20:50:10] Sunucu 127.0.0.1:5050 adresinde başlatıldı.",
                "[20:50:12] İstemci bağlandı: KaanMert (127.0.0.1:52140)",
                "[20:50:15] İstemci bağlandı: Ahmet_YMH (127.0.0.1:52144)",
                "[20:50:18] [GENEL] KaanMert: Selam arkadaşlar, sunucu aktif!",
                "[20:50:22] [GENEL] Ahmet_YMH: Merhaba Kaan, bağlantım kuruldu."
            });

            _lstSohbet.SetItems(new[]
            {
                "[20:50:12] * KaanMert sohbet odasına katıldı.",
                "[20:50:15] * Ahmet_YMH sohbet odasına katıldı.",
                "[20:50:18] [GENEL] KaanMert: Selam arkadaşlar, NexusChat TCP/IP sunucusu aktif!",
                "[20:50:22] [GENEL] Ahmet_YMH: Merhaba Kaan, düşük gecikmeli soket bağlantım kuruldu."
            });

            _lblAltDurum.Text = "[20:50:22]  Sunucu 127.0.0.1:5050 üzerinde aktif. 2 istemci genel odada mesajlaşıyor.";
            Invalidate(true);
            Application.DoEvents();

            using (Bitmap bmp1 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp1, new Rectangle(0, 0, Width, Height));
                bmp1.Save(Path.Combine(outputDir, "ekran1.png"), ImageFormat.Png);
            }

            _header.BadgeText = "● 3 CLIENTS ONLINE";
            _statAktifIstemci.Value = "3 Aktif İstemci";
            _lstBagliIstemciler.AddItem("Zeynep_23 (127.0.0.1:52149) - 20:50:30");
            _lstSunucuLog.AddItem("[20:50:30] İstemci bağlandı: Zeynep_23 (127.0.0.1:52149)");
            _lstSunucuLog.AddItem("[20:50:35] [ÖZEL -> Ahmet_YMH] KaanMert: GitHub depoları hazır mı?");
            _lstSunucuLog.AddItem("[20:50:40] [ÖZEL -> KaanMert] Ahmet_YMH: Evet, yeni elit arayüz harika!");

            _lstSohbet.AddItem("[20:50:30] * Zeynep_23 sohbet odasına katıldı.");
            _lstSohbet.AddItem("[20:50:35] [ÖZEL -> Ahmet_YMH] KaanMert: Özel mesaj: GitHub depolarını kontrol ettin mi?");
            _lstSohbet.AddItem("[20:50:40] [ÖZEL -> KaanMert] Ahmet_YMH: Evet, yeni elit arayüz tasarımları harika görünüyor!");

            _cmbAlici.Text = "Ahmet_YMH";
            _lblAltDurum.Text = "[20:50:40]  3 istemci çevrimiçi. Özel mesajlaşma ([ÖZEL -> Ahmet_YMH]) ve .TXT kayıt aktif.";
            Invalidate(true);
            Application.DoEvents();

            using (Bitmap bmp2 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp2, new Rectangle(0, 0, Width, Height));
                bmp2.Save(Path.Combine(outputDir, "ekran2.png"), ImageFormat.Png);
            }
        }
    }
}
