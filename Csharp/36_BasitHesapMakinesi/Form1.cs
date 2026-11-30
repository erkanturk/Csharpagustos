namespace _36_BasitHesapMakinesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            double sayi1, sayi2, sonuc = 0;
            if (!SayiKontrol(txtSayi1.Text, out sayi1))
                return;
            if (!SayiKontrol(txtSayi2.Text, out sayi2))
                return;
            if (cmbIslem.Text == "+")
            {
                sonuc = sayi1 + sayi2;
            }
            else if (cmbIslem.Text == "-")
            {
                sonuc = sayi1 - sayi2;
            }
            else if (cmbIslem.Text == "*")
            {
                sonuc = sayi1 * sayi2;
            }
            else if (cmbIslem.Text == "/")
            {
                if (sayi2 == 0)
                {
                    MessageBox.Show("Sayı sıfıra bölünemez");
                    return;
                }
                sonuc = sayi1 / sayi2;
            }
            else
            {
                MessageBox.Show("Bir işlem türü seçin");
                cmbIslem.BackColor = Color.Red;
                return;
            }
            cmbIslem.BackColor = Color.White;
            lstSonuc.Items.Add(sonuc.ToString());


        }
        private bool SayiKontrol(string deger, out double sayi)
        {
            if (double.TryParse(deger, out sayi))
            {
                return true;
            }
            else
            {
                MessageBox.Show("Lütfen sayısal bir değer giriniz!");
                return false;
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtSayi1.Clear();
            txtSayi2.Clear();
            lstSonuc.Items.Clear();
            cmbIslem.BackColor = Color.White;
            txtSayi1.Focus();
            // cmbIslem.SelectedItem= null;
            cmbIslem.SelectedIndex = -1;
        }

        private void txtSayi1_TextChanged(object sender, EventArgs e)
        {
            foreach (char karakter in txtSayi1.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    
                    txtSayi1.Clear();
                    return;
                }
            }
        }

        private void txtSayi2_TextChanged(object sender, EventArgs e)
        {
            foreach (char karakter in txtSayi2.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    
                    txtSayi1.Clear();
                    return;
                }
            }
        }
    }
}
