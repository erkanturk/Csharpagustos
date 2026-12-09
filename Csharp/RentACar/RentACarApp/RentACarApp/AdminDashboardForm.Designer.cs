namespace RentACarApp
{
    partial class AdminDashboardForm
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
            btnOnayla = new Button();
            btnYenile = new Button();
            panel1 = new Panel();
            btnReddet = new Button();
            dgvBildirimler = new DataGridView();
            panel2 = new Panel();
            tabPage3 = new TabPage();
            pnlAraclar = new Panel();
            btnDuzenle = new Button();
            btnAracSil = new Button();
            btnAracEkle = new Button();
            tabPage2 = new TabPage();
            dgvAraclar = new DataGridView();
            dgvMarkalar = new DataGridView();
            btnMarkaSil = new Button();
            btnMarkaEkle = new Button();
            pnlMarkaButtons = new Panel();
            tabPage1 = new TabPage();
            tabControl1 = new TabControl();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).BeginInit();
            panel2.SuspendLayout();
            tabPage3.SuspendLayout();
            pnlAraclar.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMarkalar).BeginInit();
            pnlMarkaButtons.SuspendLayout();
            tabPage1.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // btnOnayla
            // 
            btnOnayla.BackColor = Color.SeaGreen;
            btnOnayla.FlatStyle = FlatStyle.Flat;
            btnOnayla.Font = new Font("Arial", 11.25F);
            btnOnayla.ForeColor = SystemColors.ControlLightLight;
            btnOnayla.Location = new Point(391, 21);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(162, 40);
            btnOnayla.TabIndex = 6;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = false;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.DodgerBlue;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Arial", 11.25F);
            btnYenile.ForeColor = SystemColors.ControlLightLight;
            btnYenile.Location = new Point(5, 21);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(162, 40);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnOnayla);
            panel1.Controls.Add(btnReddet);
            panel1.Controls.Add(btnYenile);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1067, 100);
            panel1.TabIndex = 1;
            // 
            // btnReddet
            // 
            btnReddet.BackColor = Color.Firebrick;
            btnReddet.FlatStyle = FlatStyle.Flat;
            btnReddet.Font = new Font("Arial", 11.25F);
            btnReddet.ForeColor = SystemColors.ControlLightLight;
            btnReddet.Location = new Point(198, 21);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(162, 40);
            btnReddet.TabIndex = 4;
            btnReddet.Text = "Reddet";
            btnReddet.UseVisualStyleBackColor = false;
            btnReddet.Click += btnReddet_Click;
            // 
            // dgvBildirimler
            // 
            dgvBildirimler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBildirimler.Location = new Point(-1, 3);
            dgvBildirimler.Name = "dgvBildirimler";
            dgvBildirimler.Size = new Size(1067, 671);
            dgvBildirimler.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel1);
            panel2.Location = new Point(1, 669);
            panel2.Name = "panel2";
            panel2.Size = new Size(1069, 100);
            panel2.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvBildirimler);
            tabPage3.Controls.Add(panel2);
            tabPage3.Location = new Point(4, 28);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1066, 745);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "🔔Bildirimler";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // pnlAraclar
            // 
            pnlAraclar.Controls.Add(btnDuzenle);
            pnlAraclar.Controls.Add(btnAracSil);
            pnlAraclar.Controls.Add(btnAracEkle);
            pnlAraclar.Location = new Point(3, 664);
            pnlAraclar.Name = "pnlAraclar";
            pnlAraclar.Size = new Size(1067, 100);
            pnlAraclar.TabIndex = 0;
            // 
            // btnDuzenle
            // 
            btnDuzenle.BackColor = Color.SeaGreen;
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.Font = new Font("Arial", 11.25F);
            btnDuzenle.ForeColor = SystemColors.ControlLightLight;
            btnDuzenle.Location = new Point(391, 21);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(162, 40);
            btnDuzenle.TabIndex = 6;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnAracSil
            // 
            btnAracSil.BackColor = Color.Firebrick;
            btnAracSil.FlatStyle = FlatStyle.Flat;
            btnAracSil.Font = new Font("Arial", 11.25F);
            btnAracSil.ForeColor = SystemColors.ControlLightLight;
            btnAracSil.Location = new Point(198, 21);
            btnAracSil.Name = "btnAracSil";
            btnAracSil.Size = new Size(162, 40);
            btnAracSil.TabIndex = 4;
            btnAracSil.Text = "Araç Sil";
            btnAracSil.UseVisualStyleBackColor = false;
            btnAracSil.Click += btnAracSil_Click;
            // 
            // btnAracEkle
            // 
            btnAracEkle.BackColor = Color.DodgerBlue;
            btnAracEkle.FlatStyle = FlatStyle.Flat;
            btnAracEkle.Font = new Font("Arial", 11.25F);
            btnAracEkle.ForeColor = SystemColors.ControlLightLight;
            btnAracEkle.Location = new Point(5, 21);
            btnAracEkle.Name = "btnAracEkle";
            btnAracEkle.Size = new Size(162, 40);
            btnAracEkle.TabIndex = 5;
            btnAracEkle.Text = "Araç Ekle";
            btnAracEkle.UseVisualStyleBackColor = false;
            btnAracEkle.Click += btnAracEkle_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvAraclar);
            tabPage2.Controls.Add(pnlAraclar);
            tabPage2.Location = new Point(4, 28);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1066, 745);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "🚗Araçlar";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvAraclar
            // 
            dgvAraclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAraclar.Location = new Point(3, 1);
            dgvAraclar.Name = "dgvAraclar";
            dgvAraclar.Size = new Size(1060, 668);
            dgvAraclar.TabIndex = 1;
            // 
            // dgvMarkalar
            // 
            dgvMarkalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMarkalar.Location = new Point(-2, 0);
            dgvMarkalar.Name = "dgvMarkalar";
            dgvMarkalar.Size = new Size(1072, 638);
            dgvMarkalar.TabIndex = 0;
            // 
            // btnMarkaSil
            // 
            btnMarkaSil.BackColor = Color.Firebrick;
            btnMarkaSil.FlatStyle = FlatStyle.Flat;
            btnMarkaSil.Font = new Font("Arial", 11.25F);
            btnMarkaSil.ForeColor = SystemColors.ControlLightLight;
            btnMarkaSil.Location = new Point(206, 26);
            btnMarkaSil.Name = "btnMarkaSil";
            btnMarkaSil.Size = new Size(162, 40);
            btnMarkaSil.TabIndex = 2;
            btnMarkaSil.Text = "Marka Sil";
            btnMarkaSil.UseVisualStyleBackColor = false;
            btnMarkaSil.Click += btnMarkaSil_Click;
            // 
            // btnMarkaEkle
            // 
            btnMarkaEkle.BackColor = Color.DodgerBlue;
            btnMarkaEkle.FlatStyle = FlatStyle.Flat;
            btnMarkaEkle.Font = new Font("Arial", 11.25F);
            btnMarkaEkle.ForeColor = SystemColors.ControlLightLight;
            btnMarkaEkle.Location = new Point(12, 26);
            btnMarkaEkle.Name = "btnMarkaEkle";
            btnMarkaEkle.Size = new Size(162, 40);
            btnMarkaEkle.TabIndex = 3;
            btnMarkaEkle.Text = "Marka Ekle";
            btnMarkaEkle.UseVisualStyleBackColor = false;
            btnMarkaEkle.Click += btnMarkaEkle_Click;
            // 
            // pnlMarkaButtons
            // 
            pnlMarkaButtons.BackColor = Color.LightGray;
            pnlMarkaButtons.Controls.Add(btnMarkaSil);
            pnlMarkaButtons.Controls.Add(btnMarkaEkle);
            pnlMarkaButtons.Location = new Point(0, 637);
            pnlMarkaButtons.Name = "pnlMarkaButtons";
            pnlMarkaButtons.Size = new Size(1070, 100);
            pnlMarkaButtons.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(pnlMarkaButtons);
            tabPage1.Controls.Add(dgvMarkalar);
            tabPage1.Location = new Point(4, 28);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1066, 745);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "🏷️Markalar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1074, 777);
            tabControl1.TabIndex = 1;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 769);
            Controls.Add(tabControl1);
            Name = "AdminDashboardForm";
            Text = "AdminDashboardForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).EndInit();
            panel2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            pnlAraclar.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMarkalar).EndInit();
            pnlMarkaButtons.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnOnayla;
        private Button btnYenile;
        private Panel panel1;
        private Button btnReddet;
        private DataGridView dgvBildirimler;
        private Panel panel2;
        private TabPage tabPage3;
        private Panel pnlAraclar;
        private Button btnDuzenle;
        private Button btnAracSil;
        private Button btnAracEkle;
        private TabPage tabPage2;
        private DataGridView dgvAraclar;
        private DataGridView dgvMarkalar;
        private Button btnMarkaSil;
        private Button btnMarkaEkle;
        private Panel pnlMarkaButtons;
        private TabPage tabPage1;
        private TabControl tabControl1;
    }
}