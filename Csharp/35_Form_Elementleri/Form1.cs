namespace _35_Form_Elementleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kad = "Admin";
            string pass = "123";
            if (txtGiris.Text == kad && txtSifre.Text == pass)
            {
                MessageBox.Show("Giriş Başarılı");
                Anasayfa anasayfa = new Anasayfa();
                anasayfa.Show();
                this.Hide();
            }
            else if (string.IsNullOrEmpty(txtGiris.Text) || string.IsNullOrEmpty(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı veya şifre zorunludur 🚨🚨🚨🚨",
                    "Bilgi 🚨", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kullanıcı Adı veya şifre hatalıdır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
