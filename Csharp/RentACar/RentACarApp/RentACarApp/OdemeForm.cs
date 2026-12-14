using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RentACarApp
{
    public partial class OdemeForm : Form
    {
        private readonly Kiralama _kiralama;
        public OdemeForm(Kiralama kiralama)
        {
            InitializeComponent();
            _kiralama = kiralama;
            lblTutar.Text = $"Toplam Tutar:{_kiralama.ToplamTutar:C2} ₺";
            YilEkle();
            cmbAy.SelectedIndex = 0;
            cmbYil.SelectedIndex = 0;

        }
        private void YilEkle()
        {
            for (int i = 0; i < 10; i++)
            {
                DateTime time = DateTime.Now.AddYears(i);
                cmbYil.Items.Add(time.Year);
            }
        }

        private void txtKartNo_TextChanged(object sender, EventArgs e)
        {
            string text = new string(txtKartNo.Text.Where(char.IsDigit).ToArray());
            var formetted = new StringBuilder();
            for (int i = 0; i < text.Length && i < 16; i++)
            {
                if (i > 0 && i % 4 == 0)
                    formetted.Append(' ');
                formetted.Append(text[i]);

            }
            int cursorPost = txtKartNo.SelectionStart;
            txtKartNo.Text = formetted.ToString();
            txtKartNo.SelectionStart = Math.Min(cursorPost + 1, txtKartNo.TextLength);
        }

        private void btnOde_Click(object sender, EventArgs e)
        {
            string kartNo = new string(txtKartNo.Text.Where(char.IsDigit).ToArray());
            if (kartNo.Length != 16)
            {
                MessageBox.Show("Geçerli bir kart numarası giriniz");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKartSahibi.Text))
            {
                MessageBox.Show("Geçerli bir isim giriniz");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCVV.Text))
            {
                MessageBox.Show("Geçerli bir cvv girin");
                return;
            }
            string hashedKartNo = HashKartNo(kartNo);
            MessageBox.Show(hashedKartNo);
            var result = MessageBox.Show($"Ödeme Özeti:\n\n" +
                $"Tutar{_kiralama.ToplamTutar:N2}₺\n" +
                $"Ödemeyi onaylıyor musunuz ?", "Ödeme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using var context = new DataContext();
                MusteriBilgileri musteri = new MusteriBilgileri()
                {
                    MusteriAdi = txtKartSahibi.Text,
                    KartNumarasi = hashedKartNo,
                    Tutar = (decimal)_kiralama.ToplamTutar,

                };
                context.MusteriBilgileri.Add(musteri);
                context.SaveChanges();
            }
            DialogResult = DialogResult.OK;
            this.Close();
        }
        private static string HashKartNo(string kartNo)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(kartNo));
            return Convert.ToBase64String(bytes);
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
