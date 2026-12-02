namespace _37_ManavOtomasyon
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btn_manavAl = new Button();
            btn_sil = new Button();
            btn_guncelle = new Button();
            btn_halEkle = new Button();
            txt_halKilo = new TextBox();
            txt_urun = new TextBox();
            LstHalUrunler = new ListBox();
            cmbhalKategori = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            Kategori = new Label();
            tabPage2 = new TabPage();
            txt_manavKilo = new TextBox();
            lst_Satis = new ListBox();
            lst_Musteri = new ListBox();
            lstManavListe = new ListBox();
            btn_satisyap = new Button();
            cmbManavKategori = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            Kilo = new Label();
            label1 = new Label();
            btn_cikis = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabControl1.Location = new Point(3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(889, 537);
            tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.LightGray;
            tabPage1.Controls.Add(btn_manavAl);
            tabPage1.Controls.Add(btn_sil);
            tabPage1.Controls.Add(btn_guncelle);
            tabPage1.Controls.Add(btn_halEkle);
            tabPage1.Controls.Add(txt_halKilo);
            tabPage1.Controls.Add(txt_urun);
            tabPage1.Controls.Add(LstHalUrunler);
            tabPage1.Controls.Add(cmbhalKategori);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(Kategori);
            tabPage1.Location = new Point(4, 30);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(881, 503);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Hal-Toptancı";
            // 
            // btn_manavAl
            // 
            btn_manavAl.BackColor = Color.SeaGreen;
            btn_manavAl.FlatStyle = FlatStyle.Flat;
            btn_manavAl.ForeColor = SystemColors.ButtonHighlight;
            btn_manavAl.Location = new Point(137, 418);
            btn_manavAl.Name = "btn_manavAl";
            btn_manavAl.Size = new Size(90, 34);
            btn_manavAl.TabIndex = 3;
            btn_manavAl.Text = "Manav Al";
            btn_manavAl.UseVisualStyleBackColor = false;
            btn_manavAl.Click += btn_manavAl_Click;
            // 
            // btn_sil
            // 
            btn_sil.BackColor = Color.Firebrick;
            btn_sil.FlatStyle = FlatStyle.Flat;
            btn_sil.ForeColor = SystemColors.ButtonHighlight;
            btn_sil.Location = new Point(137, 458);
            btn_sil.Name = "btn_sil";
            btn_sil.Size = new Size(90, 34);
            btn_sil.TabIndex = 5;
            btn_sil.Text = "Sil";
            btn_sil.UseVisualStyleBackColor = false;
            btn_sil.Click += btn_sil_Click;
            // 
            // btn_guncelle
            // 
            btn_guncelle.BackColor = Color.SandyBrown;
            btn_guncelle.FlatStyle = FlatStyle.Flat;
            btn_guncelle.ForeColor = SystemColors.ButtonHighlight;
            btn_guncelle.Location = new Point(29, 458);
            btn_guncelle.Name = "btn_guncelle";
            btn_guncelle.Size = new Size(90, 34);
            btn_guncelle.TabIndex = 4;
            btn_guncelle.Text = "Güncelle";
            btn_guncelle.UseVisualStyleBackColor = false;
            btn_guncelle.Click += btn_guncelle_Click;
            // 
            // btn_halEkle
            // 
            btn_halEkle.BackColor = Color.DodgerBlue;
            btn_halEkle.FlatStyle = FlatStyle.Flat;
            btn_halEkle.ForeColor = SystemColors.ButtonHighlight;
            btn_halEkle.Location = new Point(29, 418);
            btn_halEkle.Name = "btn_halEkle";
            btn_halEkle.Size = new Size(90, 34);
            btn_halEkle.TabIndex = 2;
            btn_halEkle.Text = "Hal Ekle";
            btn_halEkle.UseVisualStyleBackColor = false;
            btn_halEkle.Click += btn_halEkle_Click;
            // 
            // txt_halKilo
            // 
            txt_halKilo.BackColor = Color.AliceBlue;
            txt_halKilo.Location = new Point(137, 375);
            txt_halKilo.Name = "txt_halKilo";
            txt_halKilo.Size = new Size(100, 29);
            txt_halKilo.TabIndex = 1;
            txt_halKilo.TextChanged += txt_halKilo_TextChanged;
            // 
            // txt_urun
            // 
            txt_urun.BackColor = Color.AliceBlue;
            txt_urun.Location = new Point(19, 375);
            txt_urun.Name = "txt_urun";
            txt_urun.Size = new Size(100, 29);
            txt_urun.TabIndex = 0;
            // 
            // LstHalUrunler
            // 
            LstHalUrunler.BackColor = Color.AliceBlue;
            LstHalUrunler.FormattingEnabled = true;
            LstHalUrunler.Location = new Point(6, 74);
            LstHalUrunler.Name = "LstHalUrunler";
            LstHalUrunler.Size = new Size(231, 256);
            LstHalUrunler.TabIndex = 8;
            // 
            // cmbhalKategori
            // 
            cmbhalKategori.BackColor = Color.AliceBlue;
            cmbhalKategori.FormattingEnabled = true;
            cmbhalKategori.Items.AddRange(new object[] { "Meyve", "Sebze" });
            cmbhalKategori.Location = new Point(116, 14);
            cmbhalKategori.Name = "cmbhalKategori";
            cmbhalKategori.Size = new Size(121, 29);
            cmbhalKategori.TabIndex = 7;
            cmbhalKategori.SelectedIndexChanged += cmbhalKategori_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 346);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 2;
            label3.Text = "Ürün Kilo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 346);
            label2.Name = "label2";
            label2.Size = new Size(78, 21);
            label2.TabIndex = 1;
            label2.Text = "Ürün Ekle";
            // 
            // Kategori
            // 
            Kategori.AutoSize = true;
            Kategori.Location = new Point(30, 22);
            Kategori.Name = "Kategori";
            Kategori.Size = new Size(73, 21);
            Kategori.TabIndex = 0;
            Kategori.Text = "Kategori";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.LightGray;
            tabPage2.Controls.Add(txt_manavKilo);
            tabPage2.Controls.Add(lst_Satis);
            tabPage2.Controls.Add(lst_Musteri);
            tabPage2.Controls.Add(lstManavListe);
            tabPage2.Controls.Add(btn_satisyap);
            tabPage2.Controls.Add(cmbManavKategori);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(Kilo);
            tabPage2.Controls.Add(label1);
            tabPage2.Location = new Point(4, 30);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(881, 503);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Manav";
            // 
            // txt_manavKilo
            // 
            txt_manavKilo.BackColor = Color.AliceBlue;
            txt_manavKilo.Location = new Point(50, 343);
            txt_manavKilo.Name = "txt_manavKilo";
            txt_manavKilo.Size = new Size(140, 29);
            txt_manavKilo.TabIndex = 10;
            // 
            // lst_Satis
            // 
            lst_Satis.BackColor = Color.AliceBlue;
            lst_Satis.FormattingEnabled = true;
            lst_Satis.Location = new Point(442, 292);
            lst_Satis.Name = "lst_Satis";
            lst_Satis.Size = new Size(401, 151);
            lst_Satis.TabIndex = 9;
            // 
            // lst_Musteri
            // 
            lst_Musteri.BackColor = Color.AliceBlue;
            lst_Musteri.FormattingEnabled = true;
            lst_Musteri.Location = new Point(442, 54);
            lst_Musteri.Name = "lst_Musteri";
            lst_Musteri.Size = new Size(401, 130);
            lst_Musteri.TabIndex = 8;
            // 
            // lstManavListe
            // 
            lstManavListe.BackColor = Color.AliceBlue;
            lstManavListe.FormattingEnabled = true;
            lstManavListe.Location = new Point(6, 89);
            lstManavListe.Name = "lstManavListe";
            lstManavListe.Size = new Size(220, 214);
            lstManavListe.TabIndex = 7;
            // 
            // btn_satisyap
            // 
            btn_satisyap.BackColor = Color.SeaGreen;
            btn_satisyap.FlatStyle = FlatStyle.Flat;
            btn_satisyap.ForeColor = Color.AliceBlue;
            btn_satisyap.Location = new Point(50, 388);
            btn_satisyap.Name = "btn_satisyap";
            btn_satisyap.Size = new Size(140, 34);
            btn_satisyap.TabIndex = 6;
            btn_satisyap.Text = "Satış Yap";
            btn_satisyap.UseVisualStyleBackColor = false;
            btn_satisyap.Click += btn_satisyap_Click;
            // 
            // cmbManavKategori
            // 
            cmbManavKategori.BackColor = Color.AliceBlue;
            cmbManavKategori.FormattingEnabled = true;
            cmbManavKategori.Items.AddRange(new object[] { "Meyve", "Sebze" });
            cmbManavKategori.Location = new Point(105, 21);
            cmbManavKategori.Name = "cmbManavKategori";
            cmbManavKategori.Size = new Size(121, 29);
            cmbManavKategori.TabIndex = 5;
            cmbManavKategori.SelectedIndexChanged += cmbManavKategori_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(442, 21);
            label4.Name = "label4";
            label4.Size = new Size(183, 21);
            label4.TabIndex = 4;
            label4.Text = "Müşterinin Alığı Ürünler";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(442, 268);
            label5.Name = "label5";
            label5.Size = new Size(114, 21);
            label5.TabIndex = 4;
            label5.Text = "Satılan ürünler";
            // 
            // Kilo
            // 
            Kilo.AutoSize = true;
            Kilo.Location = new Point(6, 346);
            Kilo.Name = "Kilo";
            Kilo.Size = new Size(38, 21);
            Kilo.TabIndex = 4;
            Kilo.Text = "Kilo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 24);
            label1.Name = "label1";
            label1.Size = new Size(73, 21);
            label1.TabIndex = 4;
            label1.Text = "Kategori";
            // 
            // btn_cikis
            // 
            btn_cikis.BackColor = Color.LightSlateGray;
            btn_cikis.FlatStyle = FlatStyle.Flat;
            btn_cikis.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn_cikis.ForeColor = SystemColors.ButtonFace;
            btn_cikis.Location = new Point(790, 545);
            btn_cikis.Name = "btn_cikis";
            btn_cikis.Size = new Size(98, 37);
            btn_cikis.TabIndex = 6;
            btn_cikis.Text = "Çıkış";
            btn_cikis.UseVisualStyleBackColor = false;
            btn_cikis.Click += btn_cikis_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 592);
            Controls.Add(tabControl1);
            Controls.Add(btn_cikis);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btn_manavAl;
        private Button btn_sil;
        private Button btn_guncelle;
        private Button btn_halEkle;
        private TextBox txt_halKilo;
        private TextBox txt_urun;
        private ListBox LstHalUrunler;
        private ComboBox cmbhalKategori;
        private Label label3;
        private Label label2;
        private Label Kategori;
        private Button btn_cikis;
        private ListBox lst_Satis;
        private ListBox lst_Musteri;
        private ListBox lstManavListe;
        private Button btn_satisyap;
        private ComboBox cmbManavKategori;
        private Label label4;
        private Label label1;
        private Label label5;
        private Label Kilo;
        private TextBox txt_manavKilo;
    }
}
