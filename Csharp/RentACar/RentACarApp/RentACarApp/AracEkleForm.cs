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
    public partial class AracEkleForm : Form
    {
        private readonly int? _aracId;
        public AracEkleForm()
        {
            _aracId = null;
            InitializeComponent();
            this.Text = "Yeni Araç Ekle";
            LoadMarkalar();
        }
        public AracEkleForm(int id)
        {
            _aracId = id;
            InitializeComponent();
            this.Text = "Araç Düzele";
            LoadAracBilgileri();
            LoadMarkalar();

        }
        private void LoadMarkalar()
        {
            using var context = new DataContext();
            var markalar = context.Markalar.ToList();
            cmbMarka.DisplayMember = "Ad";
            cmbMarka.ValueMember = "Id";
            cmbMarka.DataSource = markalar;

        }
        private void LoadAracBilgileri()
        {
            if (!_aracId.HasValue) return;
            using var context = new DataContext();
            var arac = context.Arabalar.Find(_aracId.Value);
            if (arac != null)
            {
                cmbMarka.SelectedValue = arac.MarkaId;
                txtModel.Text = arac.Model;
                txtPlaka.Text = arac.Plaka;
                numYil.Value = arac.Yil;
                numUcret.Value = (decimal)arac.SaatlikUcret;
                chkAktif.Checked = arac.Aktif;
            }
        }





        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMarka.SelectedValue == null || string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Boş Alanları Lütfen Doldurun");
                return;
            }
            try
            {
                using var context = new DataContext();
                if (_aracId.HasValue)
                {
                    var arac = context.Arabalar.Find(_aracId.Value);
                    if (arac != null)
                    {
                        arac.MarkaId = (int)cmbMarka.SelectedValue;
                        arac.Model = txtModel.Text;
                        arac.Plaka = txtPlaka.Text;
                        arac.Yil = (int)numYil.Value;
                        arac.SaatlikUcret = (double)numUcret.Value;
                        arac.Aktif = chkAktif.Checked;
                    }

                }
                else
                {
                    var yeniArac = new Araba()
                    {
                        MarkaId = (int)cmbMarka.SelectedValue,
                        Model = txtModel.Text,
                        Plaka = txtPlaka.Text,
                        Yil = (int)numYil.Value,
                        SaatlikUcret = (double)numUcret.Value,
                        Aktif = chkAktif.Checked
                    };
                    context.Arabalar.Add(yeniArac);
                }
                context.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {

                Console.WriteLine("Hata" + ex.Message);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
