namespace RentACarApp
{
    partial class AracEkleForm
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
            numUcret = new NumericUpDown();
            numYil = new NumericUpDown();
            txtPlaka = new TextBox();
            txtModel = new TextBox();
            cmbMarka = new ComboBox();
            btnIptal = new Button();
            btnKaydet = new Button();
            chkAktif = new CheckBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numUcret).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYil).BeginInit();
            SuspendLayout();
            // 
            // numUcret
            // 
            numUcret.Font = new Font("Arial", 11.25F);
            numUcret.Location = new Point(136, 274);
            numUcret.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numUcret.Name = "numUcret";
            numUcret.Size = new Size(192, 25);
            numUcret.TabIndex = 41;
            numUcret.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // numYil
            // 
            numYil.Font = new Font("Arial", 11.25F);
            numYil.Location = new Point(136, 229);
            numYil.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            numYil.Minimum = new decimal(new int[] { 2010, 0, 0, 0 });
            numYil.Name = "numYil";
            numYil.Size = new Size(192, 25);
            numYil.TabIndex = 40;
            numYil.Value = new decimal(new int[] { 2010, 0, 0, 0 });
            // 
            // txtPlaka
            // 
            txtPlaka.Font = new Font("Arial", 11.25F);
            txtPlaka.Location = new Point(135, 180);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(192, 25);
            txtPlaka.TabIndex = 39;
            // 
            // txtModel
            // 
            txtModel.Font = new Font("Arial", 11.25F);
            txtModel.Location = new Point(135, 136);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(192, 25);
            txtModel.TabIndex = 38;
            // 
            // cmbMarka
            // 
            cmbMarka.Font = new Font("Arial", 11.25F);
            cmbMarka.FormattingEnabled = true;
            cmbMarka.Location = new Point(135, 87);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(192, 25);
            cmbMarka.TabIndex = 37;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = SystemColors.ControlDarkDark;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Arial", 11.25F);
            btnIptal.ForeColor = SystemColors.ControlLightLight;
            btnIptal.Location = new Point(221, 383);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(107, 33);
            btnIptal.TabIndex = 36;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.SeaGreen;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Arial", 11.25F);
            btnKaydet.ForeColor = SystemColors.ControlLightLight;
            btnKaydet.Location = new Point(76, 383);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(104, 33);
            btnKaydet.TabIndex = 35;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.BackColor = Color.Transparent;
            chkAktif.Font = new Font("Arial", 11.25F);
            chkAktif.ForeColor = SystemColors.ControlLightLight;
            chkAktif.Location = new Point(136, 335);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(54, 21);
            chkAktif.TabIndex = 34;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Arial", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(11, 332);
            label6.Name = "label6";
            label6.Size = new Size(61, 19);
            label6.TabIndex = 33;
            label6.Text = "Durum";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Arial", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(15, 280);
            label5.Name = "label5";
            label5.Size = new Size(105, 19);
            label5.TabIndex = 32;
            label5.Text = "Saatlik Ücret";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(26, 234);
            label4.Name = "label4";
            label4.Size = new Size(27, 19);
            label4.TabIndex = 31;
            label4.Text = "Yıl";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(15, 185);
            label3.Name = "label3";
            label3.Size = new Size(51, 19);
            label3.TabIndex = 30;
            label3.Text = "Plaka";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(14, 136);
            label2.Name = "label2";
            label2.Size = new Size(55, 19);
            label2.TabIndex = 29;
            label2.Text = "Model";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(12, 87);
            label1.Name = "label1";
            label1.Size = new Size(61, 19);
            label1.TabIndex = 28;
            label1.Text = "Marka:";
            // 
            // AracEkleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Car_Photography;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(358, 505);
            Controls.Add(numUcret);
            Controls.Add(numYil);
            Controls.Add(txtPlaka);
            Controls.Add(txtModel);
            Controls.Add(cmbMarka);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AracEkleForm";
            Text = "AracEkleForm";
            ((System.ComponentModel.ISupportInitialize)numUcret).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numUcret;
        private NumericUpDown numYil;
        private TextBox txtPlaka;
        private TextBox txtModel;
        private ComboBox cmbMarka;
        private Button btnIptal;
        private Button btnKaydet;
        private CheckBox chkAktif;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}