using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RentACarApp
{
    public partial class KiralamaDuzenlemeForm : Form
    {
        private readonly Kiralama _kiralama;
        private readonly Musteri _musteri;
        private DateTime _eskiBitisTarihi;
        public KiralamaDuzenlemeForm(Kiralama kiralama, Musteri musteri)
        {
            InitializeComponent();
            _musteri = musteri;
            _kiralama = kiralama;
            _eskiBitisTarihi = kiralama.BitisTarihi;
            dtp_bitisTarih.MinDate = DateTime.Now.AddDays(1);
        }

        private void KiralamaDuzenlemeForm_Load(object sender, EventArgs e)
        {
            string markaAd = _kiralama.Araba?.Marka?.Ad ?? "";
            string model = _kiralama.Araba?.Model ?? "";
            txt_arac.Text = $"{markaAd} {model}";
            dtp_baslaTarih.Value = _kiralama.BaslangicTarihi.Date;
            dtp_baslaSaat.Value = _kiralama.BaslangicTarihi;
            dtp_bitisTarih.Value = _kiralama.BitisTarihi.Date;
            dtp_bitisSaat.Value = _kiralama.BitisTarihi;
            HesaplaVeDGoster();

        }
        private void HesaplaVeDGoster()
        {

            try
            {

                DateTime baslangicTarihi = dtp_baslaTarih.Value.Date + dtp_baslaSaat.Value.TimeOfDay;
                DateTime bitisTarihi = dtp_bitisTarih.Value.Date + dtp_bitisSaat.Value.TimeOfDay;
                if (bitisTarihi <= baslangicTarihi)
                {
                    MessageBox.Show($"Bitiş tarihi başlangıç tarihinden önce olamaz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                TimeSpan fark = bitisTarihi - baslangicTarihi;
                double toplamSaat = Math.Ceiling(fark.TotalHours);
                double saatlikUcret = _kiralama.Araba?.SaatlikUcret ?? 0;
                double toplamTutar = toplamSaat * saatlikUcret;
                txt_toplamSaat.Text = Math.Round(toplamSaat, 2).ToString();
                txt_toplamTutar.Text = toplamTutar.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"hata {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btn_Hesapla_Click(object sender, EventArgs e)
        {
            HesaplaVeDGoster();
        }

        private void btn_Iptal_Click(object sender, EventArgs e)
        {
            ArabaForm arabaForm = new ArabaForm(_musteri);
            arabaForm.ShowDialog();
            this.Close();
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using var context = new DataContext();
                DateTime baslangicTarihi = dtp_baslaTarih.Value.Date + dtp_baslaSaat.Value.TimeOfDay;
                DateTime yeniBitisTarihi = dtp_bitisTarih.Value.Date + dtp_bitisSaat.Value.TimeOfDay;
                if (yeniBitisTarihi <= baslangicTarihi)
                {
                    MessageBox.Show($"Bitiş tarihi başlangıç tarihinden önce olamaz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (yeniBitisTarihi == _eskiBitisTarihi)
                {
                    MessageBox.Show("Tarihler arasında herhangi bir değişiklik yapılmadı", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                BildirimTipi bildirimTipi = yeniBitisTarihi > _eskiBitisTarihi ? BildirimTipi.TarihUzatma : BildirimTipi.TarihKisaltma;
                var bildirim = new Bildirim()
                {
                    KiralamaId = _kiralama.Id,
                    Tipi = bildirimTipi,
                    TalepTarihi = DateTime.Now,
                    YeniBitisTarihi = yeniBitisTarihi,
                    Durum = BildirimDurumu.Beklemede

                };
                context.Bildirimler.Add(bildirim);
                context.SaveChanges();

                string islemTuru = bildirimTipi == BildirimTipi.TarihUzatma ? "Uzatma" : "Kısaltma";
                MessageBox.Show($"Tarih {islemTuru} Talebiniz Admin'e gönderildi!\n\n" +
                    $"Mevcut Bitiş:{_eskiBitisTarihi:dd.MM.yyyy HH:mm}\n" +
                    $"Talep Edilen:{yeniBitisTarihi:dd.MM.yyyy HH:mm}\n\n" +
                    $"Admin onayladığında tarih güncellenecektir.", "Talep Gönderildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {

                Console.WriteLine("Hata" + ex.Message);
            }

        }
    }
}
