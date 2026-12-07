namespace RentACarApp
{
    partial class AdminLoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGiris = new Button();
            txtSifre = new TextBox();
            txtKullaniciAdi = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.SeaGreen;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Arial", 11.25F);
            btnGiris.ForeColor = SystemColors.ControlLightLight;
            btnGiris.Location = new Point(41, 206);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(94, 40);
            btnGiris.TabIndex = 19;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(3, 160);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(170, 23);
            txtSifre.TabIndex = 17;
            txtSifre.Text = "1453";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(3, 88);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(170, 23);
            txtKullaniciAdi.TabIndex = 18;
            txtKullaniciAdi.Text = "admin";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Arial Narrow", 11.25F);
            label4.Location = new Point(71, 126);
            label4.Name = "label4";
            label4.Size = new Size(34, 20);
            label4.TabIndex = 16;
            label4.Text = "Şifre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Arial Narrow", 11.25F);
            label5.Location = new Point(50, 56);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 15;
            label5.Text = "Kullanıcı Adı";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 22);
            label6.Name = "label6";
            label6.Size = new Size(152, 24);
            label6.TabIndex = 14;
            label6.Text = "👮Admin Girişi";
            // 
            // AdminLoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.user_icon;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(405, 326);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Name = "AdminLoginForm";
            Text = "AdminLoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGiris;
        private TextBox txtSifre;
        private TextBox txtKullaniciAdi;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}