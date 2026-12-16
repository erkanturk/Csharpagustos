using RentACarApp.Data;
using RentACarApp.Models;
using System;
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
        }

        private void KiralamaDuzenlemeForm_Load(object sender, EventArgs e)
        {
            try
            {
                string markaAd = _kiralama.Araba?.Marka?.Ad ?? "";
                string model = _kiralama.Araba?.Model ?? "";

                txt_arac.Text = $"{markaAd} {model}";

                dtp_baslaTarih.Value = _kiralama.BaslangicTarihi.Date;
                dtp_baslaSaat.Value = _kiralama.BaslangicTarihi;

                // Önce eski tarihi minimum değer olarak belirle.
                // Böylece geçmiş tarihli kiralamalarda hata oluşmaz.
                dtp_bitisTarih.MinDate = DateTimePicker.MinimumDateTime;

                // Eski bitiş tarihini yükle.
                dtp_bitisTarih.Value = _kiralama.BitisTarihi.Date;

                dtp_bitisSaat.Value = _kiralama.BitisTarihi;

                // Yeni tarih seçiminde bugünden önceki tarihleri engelle.
                DateTime minimumTarih = DateTime.Today.AddDays(1);

                dtp_bitisTarih.MinDate =
                    _kiralama.BitisTarihi.Date < minimumTarih
                    ? _kiralama.BitisTarihi.Date
                    : minimumTarih;

                HesaplaVeDGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Form yüklenirken hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void HesaplaVeDGoster()
        {
            try
            {
                DateTime baslangicTarihi =
                    dtp_baslaTarih.Value.Date +
                    dtp_baslaSaat.Value.TimeOfDay;

                DateTime bitisTarihi =
                    dtp_bitisTarih.Value.Date +
                    dtp_bitisSaat.Value.TimeOfDay;

                if (bitisTarihi <= baslangicTarihi)
                {
                    txt_toplamSaat.Text = "0";
                    txt_toplamTutar.Text = "0,00";
                    return;
                }

                TimeSpan fark = bitisTarihi - baslangicTarihi;

                double toplamSaat = Math.Ceiling(fark.TotalHours);

                double saatlikUcret =
                    _kiralama.Araba?.SaatlikUcret ?? 0;

                double toplamTutar = toplamSaat * saatlikUcret;

                txt_toplamSaat.Text = toplamSaat.ToString("N0");

                txt_toplamTutar.Text = toplamTutar.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hesaplama hatası: " + ex.Message,
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btn_Hesapla_Click(object sender, EventArgs e)
        {
            HesaplaVeDGoster();
        }

        private void btn_Iptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime baslangicTarihi =
                    dtp_baslaTarih.Value.Date +
                    dtp_baslaSaat.Value.TimeOfDay;

                DateTime yeniBitisTarihi =
                    dtp_bitisTarih.Value.Date +
                    dtp_bitisSaat.Value.TimeOfDay;

                if (yeniBitisTarihi <= baslangicTarihi)
                {
                    MessageBox.Show(
                        "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (yeniBitisTarihi == _eskiBitisTarihi)
                {
                    MessageBox.Show(
                        "Tarihler arasında herhangi bir değişiklik yapılmadı.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using var context = new DataContext();

                // Kiralama kaydının hâlâ mevcut ve müşteriye ait olduğunu kontrol et.
                var guncelKiralama = context.Kiralamalar
                    .FirstOrDefault(k =>
                        k.Id == _kiralama.Id &&
                        k.MusteriId == _musteri.Id
                    );

                if (guncelKiralama == null)
                {
                    MessageBox.Show("Kiralama kaydı bulunamadı.");
                    return;
                }

                // Daha önce bekleyen talep olup olmadığını kontrol et.
                bool bekleyenTalep = context.Bildirimler.Any(b =>
                    b.KiralamaId == _kiralama.Id &&
                    b.Durum == BildirimDurumu.Beklemede
                );

                if (bekleyenTalep)
                {
                    MessageBox.Show(
                        "Bu kiralama için zaten bekleyen bir talep bulunmaktadır.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                BildirimTipi bildirimTipi =
                    yeniBitisTarihi > _eskiBitisTarihi
                    ? BildirimTipi.TarihUzatma
                    : BildirimTipi.TarihKisaltma;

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

                string islemTuru =
                    bildirimTipi == BildirimTipi.TarihUzatma
                    ? "Uzatma"
                    : "Kısaltma";

                MessageBox.Show(
                    $"Tarih {islemTuru} talebiniz admin'e gönderildi!\n\n" +
                    $"Mevcut Bitiş: {_eskiBitisTarihi:dd.MM.yyyy HH:mm}\n" +
                    $"Talep Edilen: {yeniBitisTarihi:dd.MM.yyyy HH:mm}\n\n" +
                    "Admin onayladığında tarih güncellenecektir.",
                    "Talep Gönderildi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                KiralamaForm kiralama = new KiralamaForm(_musteri);
                kiralama.ShowDialog();
                this.DialogResult = DialogResult.OK;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İşlem sırasında hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}