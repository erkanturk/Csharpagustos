namespace _36_BasitHesapMakinesi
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
            groupBox1 = new GroupBox();
            lstSonuc = new ListBox();
            btnTemizle = new Button();
            btnHesapla = new Button();
            cmbIslem = new ComboBox();
            txtSayi2 = new TextBox();
            txtSayi1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lstSonuc);
            groupBox1.Controls.Add(btnTemizle);
            groupBox1.Controls.Add(btnHesapla);
            groupBox1.Controls.Add(cmbIslem);
            groupBox1.Controls.Add(txtSayi2);
            groupBox1.Controls.Add(txtSayi1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox1.Location = new Point(1, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(420, 444);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hesap Makinesi";
            // 
            // lstSonuc
            // 
            lstSonuc.FormattingEnabled = true;
            lstSonuc.Location = new Point(239, 69);
            lstSonuc.Name = "lstSonuc";
            lstSonuc.Size = new Size(167, 151);
            lstSonuc.TabIndex = 8;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(111, 290);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(98, 31);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(111, 234);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(98, 37);
            btnHesapla.TabIndex = 6;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // cmbIslem
            // 
            cmbIslem.FormattingEnabled = true;
            cmbIslem.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbIslem.Location = new Point(95, 182);
            cmbIslem.Name = "cmbIslem";
            cmbIslem.Size = new Size(138, 29);
            cmbIslem.TabIndex = 5;
            // 
            // txtSayi2
            // 
            txtSayi2.Location = new Point(95, 125);
            txtSayi2.Name = "txtSayi2";
            txtSayi2.Size = new Size(138, 29);
            txtSayi2.TabIndex = 4;
            txtSayi2.TextChanged += txtSayi2_TextChanged;
            // 
            // txtSayi1
            // 
            txtSayi1.Location = new Point(95, 75);
            txtSayi1.Name = "txtSayi1";
            txtSayi1.Size = new Size(138, 29);
            txtSayi1.TabIndex = 3;
            txtSayi1.TextChanged += txtSayi1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 182);
            label3.Name = "label3";
            label3.Size = new Size(49, 21);
            label3.TabIndex = 2;
            label3.Text = "İşlem";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 128);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 1;
            label2.Text = "2.Sayı";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 75);
            label1.Name = "label1";
            label1.Size = new Size(49, 21);
            label1.TabIndex = 0;
            label1.Text = "1.Sayı";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(419, 447);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtSayi1;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbIslem;
        private TextBox txtSayi2;
        private ListBox lstSonuc;
        private Button btnTemizle;
        private Button btnHesapla;
    }
}
