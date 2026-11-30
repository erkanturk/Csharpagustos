namespace _35_Form_Elementleri
{
    partial class Anasayfa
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
            pictureBox1 = new PictureBox();
            nmrBoy = new NumericUpDown();
            dtpSaat = new DateTimePicker();
            dtpDogum = new DateTimePicker();
            cmbIlce = new ComboBox();
            lstIller = new ListBox();
            mtxtTelefon = new MaskedTextBox();
            rdbKadin = new RadioButton();
            rdbErkek = new RadioButton();
            chkList = new CheckedListBox();
            chkWeb = new CheckBox();
            chkSql = new CheckBox();
            chkCsharp = new CheckBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label12 = new Label();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmrBoy).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.images;
            pictureBox1.Location = new Point(949, 129);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(121, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 37;
            pictureBox1.TabStop = false;
            // 
            // nmrBoy
            // 
            nmrBoy.Location = new Point(686, 478);
            nmrBoy.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nmrBoy.Name = "nmrBoy";
            nmrBoy.Size = new Size(120, 23);
            nmrBoy.TabIndex = 36;
            // 
            // dtpSaat
            // 
            dtpSaat.Format = DateTimePickerFormat.Time;
            dtpSaat.Location = new Point(701, 412);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.Size = new Size(86, 23);
            dtpSaat.TabIndex = 35;
            // 
            // dtpDogum
            // 
            dtpDogum.Location = new Point(701, 317);
            dtpDogum.Name = "dtpDogum";
            dtpDogum.Size = new Size(200, 23);
            dtpDogum.TabIndex = 34;
            // 
            // cmbIlce
            // 
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Items.AddRange(new object[] { "Adana", "Amasya", "Ankara", "İstanbul", "İzmir", "Bursa", "Sivas", "Zonguldak", "Şanlı Urfa", "Kahraman Maraş", "Gazi Antep", "Tokat" });
            cmbIlce.Location = new Point(686, 243);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(121, 23);
            cmbIlce.TabIndex = 33;
            // 
            // lstIller
            // 
            lstIller.FormattingEnabled = true;
            lstIller.Items.AddRange(new object[] { "Adana", "Amasya", "Ankara", "İstanbul", "İzmir", "Bursa", "Sivas", "Zonguldak", "Şanlı Urfa", "Kahraman Maraş", "Gazi Antep", "Tokat" });
            lstIller.Location = new Point(688, 110);
            lstIller.Name = "lstIller";
            lstIller.Size = new Size(119, 109);
            lstIller.TabIndex = 32;
            // 
            // mtxtTelefon
            // 
            mtxtTelefon.Location = new Point(140, 454);
            mtxtTelefon.Mask = "(999) 000-0000";
            mtxtTelefon.Name = "mtxtTelefon";
            mtxtTelefon.Size = new Size(157, 23);
            mtxtTelefon.TabIndex = 31;
            // 
            // rdbKadin
            // 
            rdbKadin.AutoSize = true;
            rdbKadin.Location = new Point(197, 397);
            rdbKadin.Name = "rdbKadin";
            rdbKadin.Size = new Size(55, 19);
            rdbKadin.TabIndex = 30;
            rdbKadin.TabStop = true;
            rdbKadin.Text = "Kadın";
            rdbKadin.UseVisualStyleBackColor = true;
            // 
            // rdbErkek
            // 
            rdbErkek.AutoSize = true;
            rdbErkek.Location = new Point(131, 397);
            rdbErkek.Name = "rdbErkek";
            rdbErkek.Size = new Size(53, 19);
            rdbErkek.TabIndex = 29;
            rdbErkek.TabStop = true;
            rdbErkek.Text = "Erkek";
            rdbErkek.UseVisualStyleBackColor = true;
            // 
            // chkList
            // 
            chkList.FormattingEnabled = true;
            chkList.Items.AddRange(new object[] { "Futbol", "Yüzme", "Basketbol", "Tenis", "Voleybol" });
            chkList.Location = new Point(131, 304);
            chkList.Name = "chkList";
            chkList.Size = new Size(120, 76);
            chkList.TabIndex = 28;
            // 
            // chkWeb
            // 
            chkWeb.AutoSize = true;
            chkWeb.Location = new Point(243, 251);
            chkWeb.Name = "chkWeb";
            chkWeb.Size = new Size(50, 19);
            chkWeb.TabIndex = 27;
            chkWeb.Text = "Web";
            chkWeb.UseVisualStyleBackColor = true;
            // 
            // chkSql
            // 
            chkSql.AutoSize = true;
            chkSql.Location = new Point(185, 251);
            chkSql.Name = "chkSql";
            chkSql.Size = new Size(42, 19);
            chkSql.TabIndex = 26;
            chkSql.Text = "Sql";
            chkSql.UseVisualStyleBackColor = true;
            // 
            // chkCsharp
            // 
            chkCsharp.AutoSize = true;
            chkCsharp.Location = new Point(131, 251);
            chkCsharp.Name = "chkCsharp";
            chkCsharp.Size = new Size(41, 19);
            chkCsharp.TabIndex = 25;
            chkCsharp.Text = "C#";
            chkCsharp.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label11.Location = new Point(580, 484);
            label11.Name = "label11";
            label11.Size = new Size(31, 17);
            label11.TabIndex = 24;
            label11.Text = "boy";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(582, 412);
            label10.Name = "label10";
            label10.Size = new Size(38, 17);
            label10.TabIndex = 23;
            label10.Text = "Saati";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(582, 323);
            label9.Name = "label9";
            label9.Size = new Size(93, 17);
            label9.TabIndex = 22;
            label9.Text = "Doğum Tarihi";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(589, 249);
            label8.Name = "label8";
            label8.Size = new Size(29, 17);
            label8.TabIndex = 21;
            label8.Text = "İlçe";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label12.Location = new Point(969, 103);
            label12.Name = "label12";
            label12.Size = new Size(83, 17);
            label12.TabIndex = 20;
            label12.Text = "Fotoğrafınız";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(580, 110);
            label7.Name = "label7";
            label7.Size = new Size(83, 17);
            label7.TabIndex = 19;
            label7.Text = "Yaşadığını il";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(58, 460);
            label6.Name = "label6";
            label6.Size = new Size(76, 17);
            label6.TabIndex = 18;
            label6.Text = "Telefon No";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(58, 304);
            label4.Name = "label4";
            label4.Size = new Size(54, 17);
            label4.TabIndex = 17;
            label4.Text = "Hobiler";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(58, 397);
            label5.Name = "label5";
            label5.Size = new Size(57, 17);
            label5.TabIndex = 16;
            label5.Text = "Cinsiyet";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(58, 249);
            label3.Name = "label3";
            label3.Size = new Size(52, 17);
            label3.TabIndex = 15;
            label3.Text = "Dersler";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(97, 143);
            button1.Name = "button1";
            button1.Size = new Size(172, 45);
            button1.TabIndex = 38;
            button1.Text = "test";
            button1.UseVisualStyleBackColor = false;
            // 
            // Anasayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 604);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(nmrBoy);
            Controls.Add(dtpSaat);
            Controls.Add(dtpDogum);
            Controls.Add(cmbIlce);
            Controls.Add(lstIller);
            Controls.Add(mtxtTelefon);
            Controls.Add(rdbKadin);
            Controls.Add(rdbErkek);
            Controls.Add(chkList);
            Controls.Add(chkWeb);
            Controls.Add(chkSql);
            Controls.Add(chkCsharp);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label12);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Name = "Anasayfa";
            Text = "Anasayfa";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmrBoy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private NumericUpDown nmrBoy;
        private DateTimePicker dtpSaat;
        private DateTimePicker dtpDogum;
        private ComboBox cmbIlce;
        private ListBox lstIller;
        private MaskedTextBox mtxtTelefon;
        private RadioButton rdbKadin;
        private RadioButton rdbErkek;
        private CheckedListBox chkList;
        private CheckBox chkWeb;
        private CheckBox chkSql;
        private CheckBox chkCsharp;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label12;
        private Label label7;
        private Label label6;
        private Label label4;
        private Label label5;
        private Label label3;
        private Button button1;
    }
}