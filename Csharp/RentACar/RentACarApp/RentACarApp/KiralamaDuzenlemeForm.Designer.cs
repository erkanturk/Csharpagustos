namespace RentACarApp
{
    partial class KiralamaDuzenlemeForm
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
            btn_Iptal = new Button();
            btn_Hesapla = new Button();
            btn_Kaydet = new Button();
            dtp_bitisSaat = new DateTimePicker();
            dtp_bitisTarih = new DateTimePicker();
            dtp_baslaSaat = new DateTimePicker();
            dtp_baslaTarih = new DateTimePicker();
            txt_toplamTutar = new TextBox();
            txt_toplamSaat = new TextBox();
            txt_arac = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btn_Iptal
            // 
            btn_Iptal.BackColor = Color.DarkGray;
            btn_Iptal.FlatStyle = FlatStyle.Flat;
            btn_Iptal.ForeColor = SystemColors.ControlLightLight;
            btn_Iptal.Location = new Point(346, 234);
            btn_Iptal.Name = "btn_Iptal";
            btn_Iptal.Size = new Size(88, 30);
            btn_Iptal.TabIndex = 47;
            btn_Iptal.Text = "İptal";
            btn_Iptal.UseVisualStyleBackColor = false;
            btn_Iptal.Click += btn_Iptal_Click;
            // 
            // btn_Hesapla
            // 
            btn_Hesapla.BackColor = Color.RoyalBlue;
            btn_Hesapla.FlatStyle = FlatStyle.Flat;
            btn_Hesapla.ForeColor = SystemColors.ControlLightLight;
            btn_Hesapla.Location = new Point(346, 189);
            btn_Hesapla.Name = "btn_Hesapla";
            btn_Hesapla.Size = new Size(88, 30);
            btn_Hesapla.TabIndex = 46;
            btn_Hesapla.Text = "Hesapla";
            btn_Hesapla.UseVisualStyleBackColor = false;
            btn_Hesapla.Click += btn_Hesapla_Click;
            // 
            // btn_Kaydet
            // 
            btn_Kaydet.BackColor = Color.SeaGreen;
            btn_Kaydet.FlatStyle = FlatStyle.Flat;
            btn_Kaydet.ForeColor = SystemColors.ControlLightLight;
            btn_Kaydet.Location = new Point(205, 278);
            btn_Kaydet.Name = "btn_Kaydet";
            btn_Kaydet.Size = new Size(88, 30);
            btn_Kaydet.TabIndex = 45;
            btn_Kaydet.Text = "Kaydet";
            btn_Kaydet.UseVisualStyleBackColor = false;
            btn_Kaydet.Click += btn_Kaydet_Click;
            // 
            // dtp_bitisSaat
            // 
            dtp_bitisSaat.Format = DateTimePickerFormat.Time;
            dtp_bitisSaat.Location = new Point(266, 144);
            dtp_bitisSaat.Name = "dtp_bitisSaat";
            dtp_bitisSaat.Size = new Size(66, 23);
            dtp_bitisSaat.TabIndex = 44;
            // 
            // dtp_bitisTarih
            // 
            dtp_bitisTarih.Format = DateTimePickerFormat.Short;
            dtp_bitisTarih.Location = new Point(168, 144);
            dtp_bitisTarih.Name = "dtp_bitisTarih";
            dtp_bitisTarih.Size = new Size(92, 23);
            dtp_bitisTarih.TabIndex = 43;
            // 
            // dtp_baslaSaat
            // 
            dtp_baslaSaat.Enabled = false;
            dtp_baslaSaat.Format = DateTimePickerFormat.Time;
            dtp_baslaSaat.Location = new Point(266, 99);
            dtp_baslaSaat.Name = "dtp_baslaSaat";
            dtp_baslaSaat.Size = new Size(66, 23);
            dtp_baslaSaat.TabIndex = 42;
            // 
            // dtp_baslaTarih
            // 
            dtp_baslaTarih.Enabled = false;
            dtp_baslaTarih.Format = DateTimePickerFormat.Short;
            dtp_baslaTarih.Location = new Point(168, 99);
            dtp_baslaTarih.Name = "dtp_baslaTarih";
            dtp_baslaTarih.Size = new Size(92, 23);
            dtp_baslaTarih.TabIndex = 41;
            // 
            // txt_toplamTutar
            // 
            txt_toplamTutar.Location = new Point(168, 234);
            txt_toplamTutar.Name = "txt_toplamTutar";
            txt_toplamTutar.ReadOnly = true;
            txt_toplamTutar.Size = new Size(172, 23);
            txt_toplamTutar.TabIndex = 40;
            // 
            // txt_toplamSaat
            // 
            txt_toplamSaat.Location = new Point(168, 189);
            txt_toplamSaat.Name = "txt_toplamSaat";
            txt_toplamSaat.ReadOnly = true;
            txt_toplamSaat.Size = new Size(172, 23);
            txt_toplamSaat.TabIndex = 39;
            // 
            // txt_arac
            // 
            txt_arac.Location = new Point(168, 9);
            txt_arac.Name = "txt_arac";
            txt_arac.ReadOnly = true;
            txt_arac.Size = new Size(172, 23);
            txt_arac.TabIndex = 38;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Arial", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(12, 234);
            label6.Name = "label6";
            label6.Size = new Size(108, 19);
            label6.TabIndex = 37;
            label6.Text = "Toplam Tutar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Arial", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(103, 19);
            label5.TabIndex = 36;
            label5.Text = "Toplam Saat";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(12, 144);
            label4.Name = "label4";
            label4.Size = new Size(89, 19);
            label4.TabIndex = 35;
            label4.Text = "Bitiş Tarihi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(12, 99);
            label3.Name = "label3";
            label3.Size = new Size(131, 19);
            label3.TabIndex = 34;
            label3.Text = "Başlangıç Tarihi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(12, 54);
            label2.Name = "label2";
            label2.Size = new Size(137, 19);
            label2.TabIndex = 33;
            label2.Text = "Kiralama Bilgileri";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(44, 19);
            label1.TabIndex = 32;
            label1.Text = "Araç";
            // 
            // KiralamaDuzenlemeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.istockphoto_1916729901_612x612;
            ClientSize = new Size(444, 369);
            Controls.Add(btn_Iptal);
            Controls.Add(btn_Hesapla);
            Controls.Add(btn_Kaydet);
            Controls.Add(dtp_bitisSaat);
            Controls.Add(dtp_bitisTarih);
            Controls.Add(dtp_baslaSaat);
            Controls.Add(dtp_baslaTarih);
            Controls.Add(txt_toplamTutar);
            Controls.Add(txt_toplamSaat);
            Controls.Add(txt_arac);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "KiralamaDuzenlemeForm";
            Text = "KiralamaDuzenlemeForm";
            Load += KiralamaDuzenlemeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Iptal;
        private Button btn_Hesapla;
        private Button btn_Kaydet;
        private DateTimePicker dtp_bitisSaat;
        private DateTimePicker dtp_bitisTarih;
        private DateTimePicker dtp_baslaSaat;
        private DateTimePicker dtp_baslaTarih;
        private TextBox txt_toplamTutar;
        private TextBox txt_toplamSaat;
        private TextBox txt_arac;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}