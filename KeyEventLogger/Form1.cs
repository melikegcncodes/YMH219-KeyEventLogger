using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        private bool kayitAcik;

        public Form1()
        {
            InitializeComponent();

            KeyPreview = true;
            btnDurdur.Enabled = false;
            lblDurum.Text = "Durum — Hazır";

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;

            KeyDown += Form1_KeyDown;
            PreviewKeyDown += Kontrol_PreviewKeyDown;

            foreach (Control kontrol in Controls)
            {
                kontrol.PreviewKeyDown += Kontrol_PreviewKeyDown;
            }
        }

        private void KayitDurumunuAyarla(bool aktif)
        {
            kayitAcik = aktif;
            btnBaslat.Enabled = !aktif;
            btnDurdur.Enabled = aktif;

            lblDurum.Text = aktif
                ? "Durum — Kayıt açık"
                : "Durum — Durduruldu";

            lblDurum.ForeColor = aktif
                ? Color.DarkGreen
                : Color.MidnightBlue;
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            KayitDurumunuAyarla(true);
            lstKayitlar.Focus();
        }

        private void BtnDurdur_Click(object sender, EventArgs e)
        {
            KayitDurumunuAyarla(false);
        }

        private void Kontrol_PreviewKeyDown(
            object sender, PreviewKeyDownEventArgs e)
        {
            if (kayitAcik)
            {
                e.IsInputKey = true;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!kayitAcik)
            {
                return;
            }

            TusKaydi kayit = new TusKaydi(e.KeyData.ToString());
            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;

            e.SuppressKeyPress = true;
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
            lstKayitlar.Focus();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show(this,
                    "Kaydetmek için önce birkaç tuş kaydı oluştur.",
                    "Kayıt listesi boş",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = "Tuş kayıtlarını kaydet";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.DefaultExt = "txt";
                pencere.AddExtension = true;
                pencere.FileName =
                    $"TusKayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string[] satirlar = lstKayitlar.Items
                        .Cast<TusKaydi>()
                        .Select(kayit => kayit.ToString())
                        .ToArray();

                    File.WriteAllLines(
                        pencere.FileName, satirlar, Encoding.UTF8);

                    MessageBox.Show(this,
                        "Tuş kayıtları dosyaya kaydedildi.",
                        "Kaydetme tamamlandı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (IOException hata)
                {
                    MessageBox.Show(this,
                        "Dosya kaydedilemedi.\n" + hata.Message,
                        "Kaydetme hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException hata)
                {
                    MessageBox.Show(this,
                        "Bu konuma yazma izni yok. Başka bir klasör seç.\n"
                        + hata.Message,
                        "Kaydetme hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblDurum_Click(object sender, EventArgs e)
        {
        }
    }
}