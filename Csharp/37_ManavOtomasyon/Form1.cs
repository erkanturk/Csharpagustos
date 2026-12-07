using _37_ManavOtomasyon.Data;
using _37_ManavOtomasyon.Models;

namespace _37_ManavOtomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbhalKategori.SelectedIndex = 0;
            cmbManavKategori.SelectedIndex = 0;
            GuncelleHalUrunler();
            GuncelleManavUrunler();
            Satis();

        }
        private void GuncelleHalUrunler()
        {
            LstHalUrunler.Items.Clear();
            using var context = new DataContext();
            string kategori = cmbhalKategori!.SelectedItem!.ToString()!;
            //! bu alanın null olamayacağını belirtiyor. Eğer null olursa exception fırlatır
            var urunler = context.Urunler.Where(u => u.Kategori == kategori).ToList();
            foreach (var urun in urunler)
            {
                LstHalUrunler.Items.Add($"{urun.Ad} {urun.Stok} kg");
            }
        }
        private void GuncelleManavUrunler()
        {
            lstManavListe.Items.Clear();
            using var context = new DataContext();
            string kategori = cmbManavKategori!.SelectedItem!.ToString()!;
            //! bu alanın null olamayacağını belirtiyor. Eğer null olursa exception fırlatır
            var urunler = context.Manavlar.Where(u => u.Kategori == kategori).ToList();
            foreach (var urun in urunler)
            {
                lstManavListe.Items.Add($"{urun.Ad} {urun.Stok} kg");
            }
        }
        private void Satis()
        {
            using var context = new DataContext();
            var urunler = context.Satislar.ToList();
            foreach (var urun in urunler)
            {
                lst_Satis.Items.Add($"{urun.UrunAdi} {urun.Miktar} kg Satış Tarihi {urun.SatisTarihi}");
            }
        }

        private void btn_halEkle_Click(object sender, EventArgs e)
        {
            double kilo;
            using var context = new DataContext();
            string urunAdi = txt_urun.Text.ToUpper().Trim();
            string kategori = cmbhalKategori.SelectedItem.ToString();
            if (string.IsNullOrEmpty(urunAdi))
            {
                MessageBox.Show("Lütfen bir ürün adı giriniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Numaric(txt_halKilo.Text, out kilo))
            {
                return;

            }
            var urun = context.Urunler.FirstOrDefault(u => u.Ad == urunAdi && u.Kategori == kategori);
            if (urun == null)
            {

                urun = new Urun { Ad = urunAdi, Kategori = kategori, Stok = 0 };
                context.Urunler.Add(urun);
            }
            urun.Stok += kilo;
            context.SaveChanges();
            MessageBox.Show($"{urunAdi} {kilo} stoğa eklend,", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_halKilo.Clear();
            txt_urun.Clear();
            GuncelleHalUrunler();

        }
        private bool Numaric(string deger, out double deger2)
        {
            foreach (char item in deger)
            {
                if (!char.IsDigit(item))
                {
                    deger2 = 0;
                    return false;
                }
            }
            if (!double.TryParse(txt_halKilo.Text, out deger2))
            {

                return false;
            }
          
            deger2 = Convert.ToDouble(txt_halKilo.Text);
         

            return true;
        }

        private void cmbhalKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            GuncelleHalUrunler();

        }

        private void txt_halKilo_TextChanged(object sender, EventArgs e)
        {
            double sayi;
            if (!Numaric(txt_halKilo.Text, out sayi) || sayi <= 0)
            {
                txt_halKilo.Clear();
            }
        }

        private void btn_manavAl_Click(object sender, EventArgs e)
        {
            double alinacakKilo;
            using var context = new DataContext();
            string secilenUrunFull = LstHalUrunler.SelectedItem?.ToString();
            if (secilenUrunFull == null)
            {
                MessageBox.Show($"Lütfen bir ürün seçiniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Numaric(txt_halKilo.Text, out alinacakKilo))
            {
                return;
            }
            string[] urunParts = secilenUrunFull.Split(' ');
            string secilenUrunAdi = urunParts[0].Trim();
            string kategori = cmbhalKategori.SelectedItem?.ToString();
            var halUrun = context.Urunler.FirstOrDefault(m => m.Ad == secilenUrunAdi && kategori == m.Kategori);
            if (halUrun == null)
            {
                MessageBox.Show($"Ürün Bulunamadı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (halUrun.Stok < alinacakKilo)
            {
                MessageBox.Show($"Elimizde yeterli stok yok {halUrun.Stok}kg mevcut", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var manavUrunu = context.Manavlar.FirstOrDefault(m => m.Ad == secilenUrunAdi && m.Kategori == kategori);
            if (manavUrunu == null)
            {
                manavUrunu = new Manav()
                {
                    Ad = secilenUrunAdi,
                    Kategori = kategori,
                    Stok = 0
                };
                context.Manavlar.Add(manavUrunu);
            }
            halUrun.Stok -= alinacakKilo;
            manavUrunu.Stok += alinacakKilo;
            if (halUrun.Stok == 0)
            {
                context.Urunler.Remove(halUrun);
            }
            context.SaveChanges();
            MessageBox.Show($"{secilenUrunAdi}-{alinacakKilo} kg manava satış yapıldı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_halKilo.Clear();
            GuncelleHalUrunler();
            GuncelleManavUrunler();

        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            double alinacakKilo;
            using var context = new DataContext();
            string secilenUrunFull = LstHalUrunler.SelectedItem?.ToString();
            if (secilenUrunFull == null)
            {
                MessageBox.Show($"Lütfen bir ürün seçiniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Numaric(txt_halKilo.Text, out alinacakKilo))
            {
                return;
            }
            string[] urunParts = secilenUrunFull.Split(' ');
            string secilenUrunAdi = urunParts[0].Trim();
            string kategori = cmbhalKategori.SelectedItem?.ToString();
            var halUrun = context.Urunler.FirstOrDefault(m => m.Ad == secilenUrunAdi && kategori == m.Kategori);
            if (halUrun == null)
            {
                MessageBox.Show($"Ürün Bulunamadı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            halUrun.Stok = alinacakKilo;
            if (!string.IsNullOrEmpty(txt_urun.Text.ToUpper().Trim()))
            {
                halUrun.Ad = txt_urun.Text.ToUpper().Trim();
            }
            context.SaveChanges();
            MessageBox.Show("Stok başarı ile güncellendi");
            GuncelleHalUrunler();
            txt_halKilo.Clear();
            txt_urun.Clear();
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            using var context = new DataContext();
            string secilenUrunFull = LstHalUrunler.SelectedItem?.ToString();
            if (secilenUrunFull == null)
            {
                MessageBox.Show($"Lütfen bir ürün seçiniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] urunParts = secilenUrunFull.Split(' ');
            string secilenUrunAdi = urunParts[0].Trim();
            var halUrun = context.Urunler.FirstOrDefault(m => m.Ad == secilenUrunAdi);
            if (halUrun == null)
            {
                MessageBox.Show($"Ürün Bulunamadı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show($"'{secilenUrunAdi}' ürünü silmek istiyor musunuz ?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                context.Urunler.Remove(halUrun);
                context.SaveChanges();
                MessageBox.Show($"Ürün başarı ile silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GuncelleHalUrunler();
            }
        }

        private void btn_cikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_satisyap_Click(object sender, EventArgs e)
        {
            using var context = new DataContext();
            string secilenUrunFull = lstManavListe.SelectedItem?.ToString();
            if(secilenUrunFull == null)
            {
                MessageBox.Show($"Lütfen bir ürün seçiniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string[] urunParts = secilenUrunFull.Split(' ');
            string secilenUrunAdi = urunParts[0].Trim();
            if (!int.TryParse(txt_manavKilo.Text, out int alinacakKilo) || alinacakKilo <= 0)
            {
                MessageBox.Show($"Lütfen geçerli bir kilo giriniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var manavUrunu = context.Manavlar.FirstOrDefault(m => m.Ad == secilenUrunAdi);
            if (manavUrunu == null|| manavUrunu.Stok < alinacakKilo)
            {
                MessageBox.Show($"Ürün Bulunamadı veya yeterli stok yok", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            manavUrunu.Stok -= alinacakKilo;
            context.Satislar.Add(new Satis
            {
                UrunAdi = secilenUrunAdi,
                Miktar = alinacakKilo,
                SatisTarihi = DateTime.Now
            });
            if(manavUrunu.Stok == 0)
            {
                context.Manavlar.Remove(manavUrunu);
            }
            lst_Musteri.Items.Add($"{secilenUrunAdi} {alinacakKilo} kg Satış Tarihi {DateTime.Now}");
            context.SaveChanges();
            MessageBox.Show($"Satış başarı ile tamamlandı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_manavKilo.Clear();
           
            GuncelleManavUrunler();
        }

        private void cmbManavKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            GuncelleManavUrunler();
        }
    }
}
