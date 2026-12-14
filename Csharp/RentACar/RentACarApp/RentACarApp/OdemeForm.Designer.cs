namespace RentACarApp
{
    partial class OdemeForm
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
            btnIptal = new Button();
            btnOde = new Button();
            txtCVV = new TextBox();
            cmbYil = new ComboBox();
            cmbAy = new ComboBox();
            txtKartSahibi = new TextBox();
            txtKartNo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblTutar = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnIptal
            // 
            btnIptal.BackColor = SystemColors.ControlDarkDark;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnIptal.ForeColor = SystemColors.ControlLightLight;
            btnIptal.Location = new Point(159, 386);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(123, 31);
            btnIptal.TabIndex = 41;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnOde
            // 
            btnOde.BackColor = Color.LimeGreen;
            btnOde.FlatStyle = FlatStyle.Flat;
            btnOde.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOde.ForeColor = SystemColors.ControlLightLight;
            btnOde.Location = new Point(131, 324);
            btnOde.Name = "btnOde";
            btnOde.Size = new Size(199, 45);
            btnOde.TabIndex = 40;
            btnOde.Text = "Ödemeyi Tamamla";
            btnOde.UseVisualStyleBackColor = false;
            btnOde.Click += btnOde_Click;
            // 
            // txtCVV
            // 
            txtCVV.Location = new Point(131, 254);
            txtCVV.Name = "txtCVV";
            txtCVV.Size = new Size(79, 23);
            txtCVV.TabIndex = 39;
            // 
            // cmbYil
            // 
            cmbYil.FormattingEnabled = true;
            cmbYil.Location = new Point(226, 188);
            cmbYil.Name = "cmbYil";
            cmbYil.Size = new Size(79, 23);
            cmbYil.TabIndex = 38;
            // 
            // cmbAy
            // 
            cmbAy.FormattingEnabled = true;
            cmbAy.Items.AddRange(new object[] { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" });
            cmbAy.Location = new Point(131, 188);
            cmbAy.Name = "cmbAy";
            cmbAy.Size = new Size(79, 23);
            cmbAy.TabIndex = 37;
            // 
            // txtKartSahibi
            // 
            txtKartSahibi.Location = new Point(131, 130);
            txtKartSahibi.Name = "txtKartSahibi";
            txtKartSahibi.Size = new Size(224, 23);
            txtKartSahibi.TabIndex = 36;
            // 
            // txtKartNo
            // 
            txtKartNo.Location = new Point(131, 69);
            txtKartNo.Name = "txtKartNo";
            txtKartNo.Size = new Size(224, 23);
            txtKartNo.TabIndex = 35;
            txtKartNo.TextChanged += txtKartNo_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.ForeColor = SystemColors.ControlDark;
            label6.Location = new Point(121, 434);
            label6.Name = "label6";
            label6.Size = new Size(234, 16);
            label6.TabIndex = 34;
            label6.Text = "Kart Bilgileriniz güvenli şekilde şifrelenir";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 12F);
            label5.Location = new Point(7, 254);
            label5.Name = "label5";
            label5.Size = new Size(42, 18);
            label5.TabIndex = 33;
            label5.Text = "CVV";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F);
            label4.Location = new Point(7, 188);
            label4.Name = "label4";
            label4.Size = new Size(108, 18);
            label4.TabIndex = 32;
            label4.Text = "Son Kullanma:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F);
            label3.Location = new Point(7, 130);
            label3.Name = "label3";
            label3.Size = new Size(90, 18);
            label3.TabIndex = 31;
            label3.Text = "Kart Sahibi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F);
            label2.Location = new Point(7, 71);
            label2.Name = "label2";
            label2.Size = new Size(111, 18);
            label2.TabIndex = 30;
            label2.Text = "Kart Numarası:";
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTutar.ForeColor = Color.LimeGreen;
            lblTutar.Location = new Point(7, 31);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(172, 22);
            lblTutar.TabIndex = 29;
            lblTutar.Text = "Toplam Tutar: 0 ₺";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(329, -23);
            label1.Name = "label1";
            label1.Size = new Size(191, 24);
            label1.TabIndex = 28;
            label1.Text = "Kredi Kartı ile Öde";
            // 
            // OdemeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_9i1wej9i1wej9i1w;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(427, 495);
            Controls.Add(btnIptal);
            Controls.Add(btnOde);
            Controls.Add(txtCVV);
            Controls.Add(cmbYil);
            Controls.Add(cmbAy);
            Controls.Add(txtKartSahibi);
            Controls.Add(txtKartNo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTutar);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "OdemeForm";
            Text = "OdemeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIptal;
        private Button btnOde;
        private TextBox txtCVV;
        private ComboBox cmbYil;
        private ComboBox cmbAy;
        private TextBox txtKartSahibi;
        private TextBox txtKartNo;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblTutar;
        private Label label1;
    }
}