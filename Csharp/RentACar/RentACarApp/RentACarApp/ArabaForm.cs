using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;
using RentACarApp.Models;

using System.Data;


namespace RentACarApp
{
    public partial class ArabaForm : Form
    {
        private readonly DataContext _context;
        Araba? _kiralikAraba;//null kontrolü
        Musteri _musteri;
        public ArabaForm(Musteri musteri)
        {
            InitializeComponent();
            _context = new DataContext();
            this._musteri = musteri;//DI Dependency injection
            dtp_kTarih.MinDate = DateTime.Now;
            dtp_tTarih.MinDate = DateTime.Now.AddDays(1);

        }

        private void ArabaForm_Load(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            cmb_Listele.DataSource = _context.Markalar.ToList();
            cmb_Listele.DisplayMember = "Ad";//Arka planda marka sınıfının ad özeliğini gösteriyoruz.
            cmb_Listele.ValueMember = "Id";
            cmb_Listele.SelectedIndex = -1;
            dtp_kTarih.Value = time;
            dtp_kSaat.Value = time;
            dtp_tSaat.Value = time;
            dtp_tTarih.Value = time.AddDays(1);
            YukleAktifAraclar();

        }
        private void YukleAktifAraclar()
        {
            var arabaList = _context.Arabalar.Where(a => a.Aktif)
                .Include(a => a.Marka)
                .Select(a => new
                {
                    Id = a.Id,
                    Marka = a.Marka != null ? a.Marka.Ad : "",
                    Model = a.Model,
                    Plaka = a.Plaka,
                    Yil = a.Yil,
                    SaatlikUcret = a.SaatlikUcret
                }).ToList();
            dtg_arabalar.DataSource = arabaList;
            if (dtg_arabalar.Columns.Contains("Id"))
            {
                dtg_arabalar.Columns["Id"].Visible = false;//Id kolonunu gizliyoruz kullanıcı görmeyecek
            }
        }

        private void btn_arabaGetir_Click(object sender, EventArgs e)
        {
            cmb_Listele.BackColor = Color.White;
            //AsQueryable ile veritabanından çekilen veriyi sorgunalabilir hale getiriyoruz
            //Böylece filtreleme sıralama işlemlerini yapabiliyoruz.
            var arabaList = _context.Arabalar.Where(a => a.Aktif).AsQueryable();
            if (cmb_Listele.SelectedValue != null)
            {
                arabaList = arabaList.Where(a => a.MarkaId == (int)cmb_Listele.SelectedValue);
            }
            var sonuc = arabaList
                .Include(a => a.Marka)
                .Select(a => new
                {
                    Id = a.Id,
                    Marka = a.Marka != null ? a.Marka.Ad : "",
                    Model = a.Model,
                    Plaka = a.Plaka,
                    Yil = a.Yil,
                    SaatlikUcret = a.SaatlikUcret
                }).ToList();
            dtg_arabalar.DataSource = sonuc;
            if (dtg_arabalar.Columns.Contains("Id"))
            {
                dtg_arabalar.Columns["Id"].Visible = false;//Id kolonunu gizliyoruz kullanıcı görmeyecek
            }
        }

        private void dtg_arabalar_DoubleClick(object sender, EventArgs e)
        {
            if (dtg_arabalar.SelectedRows.Count > 0)
            {
                try
                {
                    int id = Convert.ToInt32(dtg_arabalar.SelectedRows[0].Cells["Id"].Value);
                    _kiralikAraba = _context.Arabalar.Include(a => a.Marka).FirstOrDefault(a => a.Id == id);

                    if (_kiralikAraba == null)
                    {
                        MessageBox.Show($"Araba Bulunamadı", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string markaAdi = _kiralikAraba.Marka?.Ad ?? "";//?? null conditional operatorü null ise hata vermez null döner değilse normal şekilde çalışır
                    txt_kAraba.Text = $"{markaAdi}{_kiralikAraba.Model}";
                    MessageBox.Show($"Araç Seçildi {_kiralikAraba.Model}" +
                        $"\nŞimdi tarihleri seçip hesapla butonuna tıklayın", "Araç Seçildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"hata {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    throw;
                }
            }
        }

     



        private void btn_Kiralamalar_Click(object sender, EventArgs e)
        {
            KiralamaForm kiralamaForm = new KiralamaForm(_musteri);
            kiralamaForm.ShowDialog();
            this.Hide();
        }

        private void btn_Hesapla_Click(object sender, EventArgs e)
        {
            try
            {
                if (_kiralikAraba == null)
                {
                    MessageBox.Show($"Lütfen bir araç seçiniz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DateTime baslangicTarihi = dtp_kTarih.Value.Date + dtp_kSaat.Value.TimeOfDay;
                DateTime bitisTarihi = dtp_tTarih.Value.Date + dtp_tSaat.Value.TimeOfDay;
                if (bitisTarihi <= baslangicTarihi)
                {
                    MessageBox.Show($"Bitiş tarihi başlangıç tarihinden önce olamaz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                TimeSpan fark = bitisTarihi - baslangicTarihi;
                double toplamSaat = Math.Ceiling(fark.TotalHours);
                txt_toplamSaat.Text = toplamSaat.ToString();
                double toplamTutar = toplamSaat * _kiralikAraba.SaatlikUcret;
                txt_toplamTutar.Text = toplamTutar.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"hata {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void btn_Kirala_Click(object sender, EventArgs e)
        {
            try
            {
                if (_kiralikAraba == null)
                {
                    MessageBox.Show($"Lütfen bir araç seçiniz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DateTime baslangicTarihi = dtp_kTarih.Value.Date + dtp_kSaat.Value.TimeOfDay;
                DateTime bitisTarihi = dtp_tTarih.Value.Date + dtp_tSaat.Value.TimeOfDay;
                if (bitisTarihi <= baslangicTarihi)
                {
                    MessageBox.Show($"Bitiş tarihi başlangıç tarihinden önce olamaz", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bool aracMusaitMi = _context.Kiralamalar.
                    Where(k => k.ArabaId == _kiralikAraba.Id)
                    .Where(k => (baslangicTarihi >= k.BaslangicTarihi && baslangicTarihi < k.BitisTarihi) ||
                (bitisTarihi > k.BaslangicTarihi && bitisTarihi <= k.BitisTarihi) || (baslangicTarihi <= k.BitisTarihi && bitisTarihi >= k.BitisTarihi)).Count() == 0;
                //Eğer bu koşullara uyan kiralama yoksa araç müsait demektir.
                if (!aracMusaitMi)
                {
                    MessageBox.Show($"Araç Seçtiğiniz tarihler arasında müsait değil!", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double toplamTutar = string.IsNullOrEmpty(txt_toplamTutar.Text) ? 0 : Convert.ToDouble(txt_toplamTutar.Text);
                if (toplamTutar <= 0)
                {
                    MessageBox.Show($"Lütfen geçerli bir tarih aralığı seçiniz ve hesapla butonuna tıklayınız", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var yeniKiralama = new Kiralama()
                {
                    MusteriId = _musteri.Id,
                    ArabaId = _kiralikAraba.Id,
                    BaslangicTarihi = baslangicTarihi,
                    BitisTarihi = bitisTarihi,
                    ToplamTutar = toplamTutar
                };
                var odemeForm = new OdemeForm(yeniKiralama);
                var result = odemeForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    _kiralikAraba.Aktif = false;
                    _context.Kiralamalar.Add(yeniKiralama);
                    _context.SaveChanges();
                    MessageBox.Show($"Araç başarıyla kiralandı! Araç:{_kiralikAraba.Marka?.Ad} {_kiralikAraba.Model}\n" +
                        $"Başlangıç:{baslangicTarihi:dd.MM.yyyy HH:mm}\nBitiş{bitisTarihi:dd.MM.yyyy HH:mm}\nToplam Tutar: {toplamTutar:N2}"//100.00
                        , "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    YukleAktifAraclar();
                    txt_kAraba.Clear();
                    txt_toplamTutar.Clear();
                    txt_toplamSaat.Clear();
                    _kiralikAraba = null;
                }
                else
                {
                    MessageBox.Show($"Ödeme işlemi tamalanmadı Kiralama iptal edildi Pis fakir ", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
            catch (Exception ex)
            {

                MessageBox.Show($"hata {ex.Message} ", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
