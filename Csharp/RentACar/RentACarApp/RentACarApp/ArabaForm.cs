using Microsoft.EntityFrameworkCore;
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
    public partial class ArabaForm : Form
    {
        Araba? _kiralikAraba;
        Musteri _musteri;
        public ArabaForm(Musteri musteri)
        {
            InitializeComponent();
            _musteri = musteri;
            dtp_kTarih.MinDate = DateTime.Now;
            dtp_tTarih.MinDate = DateTime.Now.AddDays(1);
        }

        private void ArabaForm_Load(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            using var context = new DataContext();
            cmb_Listele.DataSource = context.Markalar.ToList();
            cmb_Listele.DisplayMember = "Ad";
            cmb_Listele.ValueMember = "Id";
            cmb_Listele.SelectedIndex = -1;
            dtp_tTarih.Value = time.AddDays(1);
            dtp_kTarih.Value = time;
            dtp_tSaat.Value = time;
            dtp_kSaat.Value = time;
            YukleAktifAraclar();

        }
        private async void YukleAktifAraclar()
        {
            using var context = new DataContext();
            var arabaList = await context.Arabalar.Where(a => a.Aktif)
                .Include(a => a.Marka)
                .Select(a => new
                {
                    Id = a.Id,
                    Marka = a.Marka != null ? a.Marka.Ad : "",
                    Model = a.Model,
                    Plaka = a.Plaka,
                    Yil = a.Yil,
                    SaatlikUcret = a.SaatlikUcret
                }
                ).ToListAsync();
            dtg_arabalar.DataSource = arabaList;
            if (dtg_arabalar.Columns.Contains("Id"))
            {
                dtg_arabalar.Columns["Id"].Visible = false;
            }
        }

        private void btn_arabaGetir_Click(object sender, EventArgs e)
        {
            //AsQueryable  ile veri tabanından çekilen veriyi sorgulanabilir hale getiriyoruz
            //Böylece veri tabanından arka planda çekilen veriyi hazırda tutup,
            //filtreleme işlemlerini daha sonra yapabiliriz.
            //Bu sayede filtreleme işlemleri daha hızlı ve verimli bir şekilde sıralama yapılabilir.

            using var context = new DataContext();

            var arabaList = context.Arabalar.Where(a => a.Aktif).AsQueryable();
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
                }
                ).ToList();
            dtg_arabalar.DataSource = sonuc;
            if (dtg_arabalar.Columns.Contains("Id"))
            {
                dtg_arabalar.Columns["Id"].Visible = false;
            }
        }

        private void dtg_arabalar_DoubleClick(object sender, EventArgs e)
        {
            if (dtg_arabalar.SelectedRows.Count > 0)
            {
                try
                {
                    using var context = new DataContext();
                    int id = Convert.ToInt32(dtg_arabalar.SelectedRows[0].Cells["Id"].Value);
                    _kiralikAraba = context.Arabalar.Include(a => a.Marka).FirstOrDefault(a => a.Id == id);
                    if (_kiralikAraba == null)
                    {
                        MessageBox.Show($"Seçili araba bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string markaAdi = _kiralikAraba.Marka?.Ad ?? "";
                    //?? null conditional operator, eğer _kiralikAraba.Marka null ise boş string döndürür.
                    //hata oluşmasını önler.
                    txt_kAraba.Text = $"{markaAdi} {_kiralikAraba.Model}";
                    MessageBox.Show($"Araç Seçildi: {_kiralikAraba.Model}" +
                        $"\n Şimdi  tarihleri seçip hesapla butonuna tıklayın.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btn_Kiralamalar_Click(object sender, EventArgs e)
        {
            KiralamaForm kiralama = new KiralamaForm(_musteri);
            kiralama.ShowDialog();
            this.Hide();
        }
    }
}
