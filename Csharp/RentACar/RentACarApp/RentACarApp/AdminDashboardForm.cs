using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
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
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            using var context = new DataContext();
            dgvMarkalar.DataSource = context.Markalar.Select(m => new { m.Id, m.Ad }).ToList();
            dgvAraclar.DataSource = context.Arabalar
                .Include(a => a.Marka)
                .Select(a => new
                {
                    a.Id,
                    Marka = a.Marka != null ? a.Marka.Ad : "",
                    a.Model,
                    a.Plaka,
                    a.Yil,
                    a.SaatlikUcret,
                    Durum = a.Aktif ? "Aktif" : "Pasif"
                }).ToList();
            dgvBildirimler.DataSource = context.Bildirimler
                .Include(b => b.Kiralama)
                .ThenInclude(k => k.Musteri)
                .Include(k => k.Kiralama.Araba)
                .OrderByDescending(b => b.Id).Select(b => new
                {
                    b.Id,
                    Musteri = b.Kiralama.Musteri != null ? b.Kiralama.Musteri.AdSoyad : "",
                    Araba = b.Kiralama.Araba != null ? b.Kiralama.Araba.Model : "",
                    Tipi = b.Tipi.ToString(),
                    b.TalepTarihi,
                    b.YeniBitisTarihi,
                    Durum = b.Durum.ToString()
                }
                ).ToList();

        }

        private void btnMarkaEkle_Click(object sender, EventArgs e)
        {
            string markaAd = Interaction.InputBox("Lütfen marka adını girin:", "Yeni Marka");
            if (!string.IsNullOrWhiteSpace(markaAd))
            {
                using var context = new DataContext();
                var marka = new Marka { Ad = markaAd };
                context.Markalar.Add(marka);
                context.SaveChanges();
                LoadData();
                MessageBox.Show($"Marka başarıyla eklendi: {markaAd}", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMarkaSil_Click(object sender, EventArgs e)
        {
            if (dgvMarkalar.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvMarkalar.SelectedRows[0].Cells["Id"].Value);
            if (MessageBox.Show("Seçili markayı silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var context = new DataContext();
                var marka = context.Markalar.Find(id);
                if (marka != null)
                {
                    context.Markalar.Remove(marka);
                    context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Marka başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            var form = new AracEkleForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (dgvAraclar.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvAraclar.SelectedRows[0].Cells["Id"].Value);
            if (MessageBox.Show("Seçili aracı silmek istediğinize emin misiniz?", "Uyarı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var context = new DataContext();
                var arac = context.Arabalar.Find(id);
                if (arac != null)
                {
                    context.Arabalar.Remove(arac);
                    context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Araç başarıyla silindi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (dgvAraclar.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvAraclar.SelectedRows[0].Cells["Id"].Value);
            var form = new AracEkleForm(id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgvBildirimler.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvBildirimler.SelectedRows[0].Cells["Id"].Value);
            using var context = new DataContext();
            var bildirim = context.Bildirimler.Include(b => b.Kiralama).FirstOrDefault(b => b.Id == id);
            if (bildirim is not null)
            {
                bildirim.Durum = BildirimDurumu.Onaylandi;
                bildirim.DegerlendirmeTarihi = DateTime.Now;
                if (bildirim.Tipi == BildirimTipi.TarihUzatma && bildirim.YeniBitisTarihi.HasValue)
                {
                    bildirim.Kiralama.BitisTarihi = bildirim.YeniBitisTarihi.Value;
                }
                else if (bildirim.Tipi == BildirimTipi.TarihKisaltma && bildirim.YeniBitisTarihi.HasValue)
                {
                    bildirim.Kiralama.BitisTarihi = bildirim.YeniBitisTarihi.Value;
                }

                context.SaveChanges();
                LoadData();
                MessageBox.Show($"Bildirim başarıyla onaylandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            if (dgvBildirimler.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvBildirimler.SelectedRows[0].Cells["Id"].Value);
            using var context = new DataContext();
            var bildirim = context.Bildirimler.Find(id);
            if (bildirim is not null)
            {
                string adminNotu = Interaction.InputBox("Lütfen reddetme nedenini girin:",
                    "Bildirim Reddetme",
                    "Uygun Görülmedi");
                bildirim.Durum = BildirimDurumu.Reddedildi;
                bildirim.DegerlendirmeTarihi = DateTime.Now;
                bildirim.AdminNotu = adminNotu;
                context.SaveChanges();
                LoadData();
                MessageBox.Show($"Bildirim başarıyla reddedildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
