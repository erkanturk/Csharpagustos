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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_KayitOl_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_kPassword.Text != txt_kRePassword.Text)
                {
                    MessageBox.Show($"Şifreler Uyuşmuyor.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClearKayitFields();
                    return;
                }
                using var context = new DataContext();
                var customer = context.Musteriler.FirstOrDefault(i => i.Telefon == txt_kTelefon.Text);
                if (customer != null)
                {
                    MessageBox.Show($"Bu telefon numarası zaten kayıtlı.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_kTelefon.Clear();
                    return;
                }
                var musteri = new Musteri()
                {
                    Telefon = txt_kTelefon.Text,
                    AdSoyad = txt_kAdSoyad.Text,
                    Password = txt_kPassword.Text,
                    Bakiye = 0,
                };
                context.Musteriler.Add(musteri);
                int result = context.SaveChanges();
                if (result > 0)
                {
                    MessageBox.Show($"Kayıt başarılı.", "✅ Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearKayitFields();
                }
                else
                {
                    MessageBox.Show($"Kayıt başarısız.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void ClearKayitFields()
        {
            txt_kAdSoyad.Clear();
            txt_kPassword.Clear();
            txt_kRePassword.Clear();
            txt_kTelefon.Clear();
        }

        private void btn_GirisYap_Click(object sender, EventArgs e)
        {
            string telefon = txt_GirisTel.Text.Trim();
            string password = txt_GirisSifre.Text.Trim();

            if (string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show($"Lütfen tüm alanları doldurun.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var context = new DataContext();
                var musteri = context.Musteriler.FirstOrDefault(m => m.Telefon == telefon && m.Password == password);
                if (musteri != null)
                {
                    MessageBox.Show($"Giriş başarılı. Hoş geldiniz, {musteri.AdSoyad}!", "✅ Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    var arabaForm = new ArabaForm(musteri);
                    arabaForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"Telefon numarası veya şifre yanlış.", "🚨Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_GirisSifre.Clear();
                    txt_GirisTel.Clear();
                    txt_GirisSifre.Focus();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_AdminGiris_Click(object sender, EventArgs e)
        {
            var adminLoginForm = new AdminLoginForm();
            adminLoginForm.ShowDialog();
        }
    }
}
