using RentACarApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RentACarApp
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show($"Lütfen tüm alanları doldurun.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var context = new DataContext();
                var admin = context.Adminler.FirstOrDefault(a => a.KullaniciAdi == kullaniciAdi && a.Sifre == sifre);
                if (admin != null)
                {
                    MessageBox.Show($"Giriş başarılı.", "✅ Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    var adminPanelForm = new AdminDashboardForm();
                    adminPanelForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"Kullanıcı adı veya şifre hatalı.", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "🚨Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
