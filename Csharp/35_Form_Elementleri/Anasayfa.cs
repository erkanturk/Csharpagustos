using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _35_Form_Elementleri
{
    public partial class Anasayfa : Form
    {
        public Anasayfa()
        {
            InitializeComponent();
           var result= MessageBox.Show("Hoşgeldiniz Bilgileriniz Doğru mu ?", 
               "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Devam Edebilirsiniz");
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("Tekrar giriş yapınız");
                label10.Visible = false;
                label11.Visible = false;
                label12.Visible = false;
                label3.Visible = false;
                label4.Visible = false;
                label5.Visible = false;
                lstIller.Visible=   false;
                cmbIlce.Visible = false;
                mtxtTelefon.Visible = false;
                button1.Enabled = false;
            }
        }
    }
}
