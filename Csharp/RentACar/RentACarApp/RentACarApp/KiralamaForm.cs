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
    public partial class KiralamaForm : Form
    {
        Musteri? _musteri;
        Kiralama? _secilenKiralama;
        public KiralamaForm(Musteri musteri)
        {
            InitializeComponent();
            _musteri = musteri;
        }

        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            using var context = new DataContext();
            var musteri = context.Musteriler.Find(_musteri.Id);

            if (_musteri.Id != musteri.Id)
            {
                MessageBox.Show("Yetkisiz giriş");
                return;
            }
            dtg_kiralamalar.CellDoubleClick += dtg_kiralamalar_CellDoubleClick;//Double click olayını manuel bağlama
            dtg_kiralamalar.ReadOnly = true;//Grid ayarı tıklamayı kolaylaştırma
            dtg_kiralamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;//Tüm satırı seç

            this.Height += 50;
            dtg_kiralamalar.Top += 30;
            dtg_kiralamalar.Height -= 30;

            Label lblBilgi = new Label();
            lblBilgi.Text = "Bilgi:Detayları görmek için satıra çift tıklayınız.";
            lblBilgi.AutoSize = true;
            lblBilgi.ForeColor = Color.DarkBlue;
            lblBilgi.Location = new Point(dtg_kiralamalar.Left, dtg_kiralamalar.Top - 25);
            this.Controls.Add(lblBilgi);
            KiralamalariYukle();


        }
        private void KiralamalariYukle()
        {
            try
            {

                using var context = new DataContext();
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Kiralama No", typeof(int));
                dataTable.Columns.Add("Başlangıç Tarihi", typeof(DateTime));
                dataTable.Columns.Add("Bitiş Tarihi", typeof(DateTime));
                dataTable.Columns.Add("Toplam Tutar (₺)", typeof(double));
                dataTable.Columns.Add("Araç", typeof(string));
                dataTable.Columns.Add("Müşteri", typeof(string));
                dataTable.Columns.Add("Durum", typeof(string));


                var kiralamaListesi = context.Kiralamalar
                    .Where(i => i.MusteriId == _musteri.Id && i.Musteri.AdSoyad == _musteri.AdSoyad)
                    .Include(i => i.Araba)
                    .ThenInclude(a => a.Marka)
                    .Include(i => i.Musteri)
                    .Include(b => b.Bildirimler).ToList();

                foreach (var kiralama in kiralamaListesi)
                {
                    string aracBilgisi = kiralama.Araba != null && kiralama.Araba.Marka != null ?
                        $"{kiralama.Araba.Model}" : "";
                    string musteriBilgisi = kiralama.Musteri != null ?
                        $"{kiralama.Musteri.AdSoyad}" : "Bilinmiyor";
                    string durumBilgisi = "Aktif";
                    var sonBildirim = kiralama.Bildirimler?
                        .OrderByDescending(b => b.Id).FirstOrDefault();
                    if (sonBildirim != null)
                    {
                        switch (sonBildirim.Durum)
                        {
                            case BildirimDurumu.Beklemede:
                                durumBilgisi = "İnceleniyor";
                                break;
                            case BildirimDurumu.Onaylandi:
                                if (kiralama.BitisTarihi.Date < DateTime.Now && kiralama.BaslangicTarihi < kiralama.BitisTarihi)
                                    durumBilgisi = "Tamamandı";
                                else
                                    durumBilgisi = "Aktif(Onaylandı)"; break;

                            case BildirimDurumu.Reddedildi:
                                durumBilgisi = "Talep Reddedildi";
                                break;
                            default:
                                durumBilgisi = "Bir hata Oluştu";
                                break;
                        }
                    }
                    else if (kiralama.BitisTarihi.Date < DateTime.Now && kiralama.BaslangicTarihi < kiralama.BitisTarihi)
                    {
                        durumBilgisi = "Tamamlandı";
                    }
                    dataTable.Rows.Add(
                        kiralama.Id,
                        kiralama.BaslangicTarihi,
                        kiralama.BitisTarihi,
                        kiralama.ToplamTutar,
                        aracBilgisi,
                        musteriBilgisi,
                        durumBilgisi
                        );
                }
                dtg_kiralamalar.DataSource = dataTable;
                dtg_kiralamalar.Columns["Toplam Tutar (₺)"].DefaultCellStyle.Format = "C2";
                if (dtg_kiralamalar.Rows.Count > 0)
                {
                    dtg_kiralamalar.ClearSelection();
                }
                _secilenKiralama = null;
                btn_KiralamaDuzenle.Enabled = false;
                btn_KiralamaSil.Enabled = false;

            }
            catch (Exception ex)
            {
                Console.WriteLine("hata" + ex.Message);

            }
        }

        private void dtg_kiralamalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            try
            {
                using var context = new DataContext();
                int kiralamaId = Convert.ToInt32(dtg_kiralamalar.Rows[e.RowIndex].Cells["Kiralama No"].Value);
                var kiralama = context.Kiralamalar
                    .Include(k => k.Araba)
                    .ThenInclude(k => k.Marka)
                    .FirstOrDefault(k => k.Id == kiralamaId);
                if (kiralama == null)
                {
                    MessageBox.Show("Kiralama kaydı bulunamadı ", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var sonBildirim = context.Bildirimler
                    .Where(b => b.KiralamaId == kiralamaId)
                    .OrderByDescending(b => b.Id).FirstOrDefault();
                string baslik = "Talep durumu";
                string mesaj = "";
                MessageBoxIcon icon = MessageBoxIcon.Information;
                if (sonBildirim != null)
                {
                    switch (sonBildirim.Durum)
                    {
                        case BildirimDurumu.Reddedildi:
                            baslik = "Talep Reddedildi";
                            mesaj = "Talebiniz admin tarafından reddedildi.\n\n" +
                                $"Talep Tarihi {sonBildirim.TalepTarihi:dd.MM.yyyy HH:mm}\n" +
                                $"Admin Açıklaması:{sonBildirim.AdminNotu ?? "Belirtilmedi"}";
                            icon = MessageBoxIcon.Warning;
                            break;
                        case BildirimDurumu.Beklemede:
                            baslik = "İnceleniyor";
                            mesaj = "Talebiniz admin tarafından incelenmesi bekleniyor.\n\n" +
                                $"Talep Tarihi {sonBildirim.TalepTarihi:dd.MM.yyyy HH:mm}\n" +
                                $"Admin Açıklaması:{sonBildirim.AdminNotu}";
                            icon = MessageBoxIcon.Information;
                            break;
                        case BildirimDurumu.Onaylandi:
                            baslik = "Onaylandı";
                            mesaj = "Talebiniz Onaylandı\n\n" +
                                $"Talep Tarihi {sonBildirim.TalepTarihi:dd.MM.yyyy HH:mm}\n" +
                                $"Admin Açıklaması:{sonBildirim.AdminNotu}";
                            icon = MessageBoxIcon.Information;
                            break;

                    }
                }
                if (string.IsNullOrEmpty(mesaj))
                {
                    baslik = "Kiralama Detayı";
                    mesaj = $"Araç:{kiralama.Araba?.Marka?.Ad} {kiralama.Araba?.Model}\n" +
                        $"Başlangıç:{kiralama.BaslangicTarihi:dd.MM.yyyy HH:mm}\n" +
                        $"Bitiş:{kiralama.BitisTarihi:dd.MM.yyyy HH:mm}\n" +
                        $"Tutar:{kiralama.ToplamTutar:C2}\n\n" +
                        $"Herhangi bir bekleyen talep veya olumsuz durum yok.";
                }
                MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, icon);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata:" + ex.Message);
                ;
            }
        }

        private void btn_YeniKiralama_Click(object sender, EventArgs e)
        {
            ArabaForm arabaForm;
            if (_musteri != null)
            {
                arabaForm = new ArabaForm(_musteri);
            }
            else
            {
                MessageBox.Show("Yetkiniz yoktur");
                return;
            }
            arabaForm.ShowDialog();
            this.Close();
            KiralamalariYukle();
        }

        private void dtg_kiralamalar_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                using var context = new DataContext();
                if (dtg_kiralamalar.SelectedRows.Count > 0)
                {
                    int kiralamaId = Convert.ToInt32(dtg_kiralamalar.SelectedRows[0].Cells["Kiralama No"].Value);
                    _secilenKiralama = context.Kiralamalar
                        .Include(k => k.Araba)
                        .Include(k => k.Araba.Marka)
                        .Include(k => k.Musteri)
                        .FirstOrDefault(k => k.Id == kiralamaId);
                    Console.WriteLine($"Seçilen kiralama ID {kiralamaId},bulunan {_secilenKiralama != null} ");
                    btn_KiralamaDuzenle.Enabled = _secilenKiralama != null;
                    btn_KiralamaSil.Enabled = _secilenKiralama != null;
                }
                else
                {
                    _secilenKiralama = null;
                    btn_KiralamaDuzenle.Enabled = false;
                    btn_KiralamaSil.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata" + ex.Message);
                _secilenKiralama = null;
                btn_KiralamaDuzenle.Enabled = false;
                btn_KiralamaSil.Enabled = false;
            }
        }





        private void btn_KiralamaSil_Click(object sender, EventArgs e)
        {
            if (_secilenKiralama == null)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz kiralamayı seçiniz");
                return;
            }
            var dialog = MessageBox.Show("Bu kiralama kaydını silmek istediğinize emin misiniz ?", "uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                try
                {
                    using var context = new DataContext();
                    var araba = context.Arabalar.Find(_secilenKiralama.ArabaId);
                    if (araba != null)
                    {
                        araba.Aktif = true;
                    }
                    context.Kiralamalar.Remove(_secilenKiralama);
                    context.SaveChanges();
                    MessageBox.Show("Kiralama Kaydı Silindi");
                    KiralamalariYukle();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi başarısız oldu" + ex.Message);

                }
            }
        }

        private void btn_KiralamaDuzenle_Click(object sender, EventArgs e)
        {

            using var context = new DataContext();
            if (_secilenKiralama == null)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz kiralamayı seçin");
                return;
            }
            var bekleyenBildirim = context.Bildirimler
                .Where(b => b.KiralamaId == _secilenKiralama.Id && b.Durum == BildirimDurumu.Beklemede).FirstOrDefault();
            if (bekleyenBildirim != null)
            {
                MessageBox.Show("Bu kiralama için zaten onay bekleyen bir talep bulunmaktadır.\n\n" +
                  $"Talep Tarihi:{bekleyenBildirim.TalepTarihi:dd.MM.yyyy HH:mm}\n" +
                  "Lütfen talebinizin sonuçlanmasını bekleyin",
                  $"Bekleyen Talep Var", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var guncelKiralama = context.Kiralamalar
                .Include(k => k.Araba)
                .Include(k => k.Araba.Marka)
                .Include(k => k.Musteri)
                .FirstOrDefault(k => k.Id == _secilenKiralama.Id);
            if (guncelKiralama == null)
            {
                MessageBox.Show("Secilen Kiralama Kaydı Artık Mevcut Değil", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            KiralamaDuzenlemeForm duzenlemeForm = new KiralamaDuzenlemeForm(guncelKiralama, _musteri);
            duzenlemeForm.ShowDialog();
            this.Close();
            KiralamalariYukle();
        }

        private void btn_Kapat_Click(object sender, EventArgs e)
        {
            KiralamaDuzenlemeForm duzenlemeForm = new KiralamaDuzenlemeForm(_secilenKiralama, _musteri);
            duzenlemeForm.ShowDialog();
            this.Close();
        }
    }
}
