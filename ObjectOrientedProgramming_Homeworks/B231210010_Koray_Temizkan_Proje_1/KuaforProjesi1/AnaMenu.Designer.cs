namespace KuaforProjesi1
{
    partial class AnaMenu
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
            this.textBox1_mail = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dateTimePicker1_tarih = new System.Windows.Forms.DateTimePicker();
            this.comboBox3_saat = new System.Windows.Forms.ComboBox();
            this.comboBox1_cinsiyet = new System.Windows.Forms.ComboBox();
            this.textBox1_kullaniciAdi = new System.Windows.Forms.TextBox();
            this.label_boyama = new System.Windows.Forms.Label();
            this.label_sakalBiyik = new System.Windows.Forms.Label();
            this.label_sac = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox2_sakalBiyik = new System.Windows.Forms.CheckBox();
            this.checkBox1_sac = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBox3_Boyama = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button3_kayitSil = new System.Windows.Forms.Button();
            this.button2_kayitDuzenle = new System.Windows.Forms.Button();
            this.button1_kaydiTamamla = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1_mail
            // 
            this.textBox1_mail.Location = new System.Drawing.Point(205, 81);
            this.textBox1_mail.Name = "textBox1_mail";
            this.textBox1_mail.Size = new System.Drawing.Size(227, 22);
            this.textBox1_mail.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(481, 16);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(769, 503);
            this.dataGridView1.TabIndex = 51;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // dateTimePicker1_tarih
            // 
            this.dateTimePicker1_tarih.Location = new System.Drawing.Point(205, 187);
            this.dateTimePicker1_tarih.Name = "dateTimePicker1_tarih";
            this.dateTimePicker1_tarih.Size = new System.Drawing.Size(227, 22);
            this.dateTimePicker1_tarih.TabIndex = 3;
            // 
            // comboBox3_saat
            // 
            this.comboBox3_saat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox3_saat.FormattingEnabled = true;
            this.comboBox3_saat.Items.AddRange(new object[] {
            "09.00",
            "10.00",
            "11.00",
            "12.00",
            "14.00",
            "15.00",
            "16.00"});
            this.comboBox3_saat.Location = new System.Drawing.Point(205, 235);
            this.comboBox3_saat.Name = "comboBox3_saat";
            this.comboBox3_saat.Size = new System.Drawing.Size(227, 24);
            this.comboBox3_saat.TabIndex = 4;
            // 
            // comboBox1_cinsiyet
            // 
            this.comboBox1_cinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1_cinsiyet.FormattingEnabled = true;
            this.comboBox1_cinsiyet.Items.AddRange(new object[] {
            "Erkek",
            "Kadın"});
            this.comboBox1_cinsiyet.Location = new System.Drawing.Point(205, 133);
            this.comboBox1_cinsiyet.Name = "comboBox1_cinsiyet";
            this.comboBox1_cinsiyet.Size = new System.Drawing.Size(227, 24);
            this.comboBox1_cinsiyet.TabIndex = 2;
            // 
            // textBox1_kullaniciAdi
            // 
            this.textBox1_kullaniciAdi.Location = new System.Drawing.Point(205, 34);
            this.textBox1_kullaniciAdi.Name = "textBox1_kullaniciAdi";
            this.textBox1_kullaniciAdi.Size = new System.Drawing.Size(227, 22);
            this.textBox1_kullaniciAdi.TabIndex = 0;
            // 
            // label_boyama
            // 
            this.label_boyama.AutoSize = true;
            this.label_boyama.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label_boyama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_boyama.Location = new System.Drawing.Point(222, 442);
            this.label_boyama.Name = "label_boyama";
            this.label_boyama.Size = new System.Drawing.Size(74, 25);
            this.label_boyama.TabIndex = 47;
            this.label_boyama.Text = "100 TL";
            // 
            // label_sakalBiyik
            // 
            this.label_sakalBiyik.AutoSize = true;
            this.label_sakalBiyik.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label_sakalBiyik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_sakalBiyik.Location = new System.Drawing.Point(222, 396);
            this.label_sakalBiyik.Name = "label_sakalBiyik";
            this.label_sakalBiyik.Size = new System.Drawing.Size(63, 25);
            this.label_sakalBiyik.TabIndex = 46;
            this.label_sakalBiyik.Text = "50 TL";
            // 
            // label_sac
            // 
            this.label_sac.AutoSize = true;
            this.label_sac.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label_sac.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_sac.Location = new System.Drawing.Point(222, 350);
            this.label_sac.Name = "label_sac";
            this.label_sac.Size = new System.Drawing.Size(74, 25);
            this.label_sac.TabIndex = 45;
            this.label_sac.Text = "150 TL";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 32);
            this.label1.TabIndex = 31;
            this.label1.Text = "Ad :";
            // 
            // checkBox2_sakalBiyik
            // 
            this.checkBox2_sakalBiyik.AutoSize = true;
            this.checkBox2_sakalBiyik.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.checkBox2_sakalBiyik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox2_sakalBiyik.Location = new System.Drawing.Point(18, 386);
            this.checkBox2_sakalBiyik.Name = "checkBox2_sakalBiyik";
            this.checkBox2_sakalBiyik.Size = new System.Drawing.Size(183, 40);
            this.checkBox2_sakalBiyik.TabIndex = 6;
            this.checkBox2_sakalBiyik.Text = "Sakal/Bıyık";
            this.checkBox2_sakalBiyik.UseVisualStyleBackColor = false;
            // 
            // checkBox1_sac
            // 
            this.checkBox1_sac.AutoSize = true;
            this.checkBox1_sac.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.checkBox1_sac.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox1_sac.Location = new System.Drawing.Point(18, 340);
            this.checkBox1_sac.Name = "checkBox1_sac";
            this.checkBox1_sac.Size = new System.Drawing.Size(88, 40);
            this.checkBox1_sac.TabIndex = 5;
            this.checkBox1_sac.Text = "Saç";
            this.checkBox1_sac.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(12, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(358, 32);
            this.label4.TabIndex = 34;
            this.label4.Text = "Alınmak İstenen Hizmetler :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(12, 235);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 32);
            this.label7.TabIndex = 42;
            this.label7.Text = "Saat :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(12, 188);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 32);
            this.label6.TabIndex = 41;
            this.label6.Text = "Gün :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.Location = new System.Drawing.Point(201, 164);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(128, 20);
            this.label11.TabIndex = 55;
            this.label11.Text = "(1-14 gün arası)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(12, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 32);
            this.label3.TabIndex = 33;
            this.label3.Text = "Cinsiyet :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(12, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(174, 32);
            this.label2.TabIndex = 32;
            this.label2.Text = "Mail adresi : ";
            // 
            // checkBox3_Boyama
            // 
            this.checkBox3_Boyama.AutoSize = true;
            this.checkBox3_Boyama.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.checkBox3_Boyama.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox3_Boyama.Location = new System.Drawing.Point(18, 432);
            this.checkBox3_Boyama.Name = "checkBox3_Boyama";
            this.checkBox3_Boyama.Size = new System.Drawing.Size(144, 40);
            this.checkBox3_Boyama.TabIndex = 7;
            this.checkBox3_Boyama.Text = "Boyama";
            this.checkBox3_Boyama.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button2.Location = new System.Drawing.Point(717, 548);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(169, 109);
            this.button2.TabIndex = 11;
            this.button2.Text = "Personel Yönetimi";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(892, 548);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(169, 109);
            this.button1.TabIndex = 12;
            this.button1.Text = "Hizmetler Kataloğu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button3_kayitSil
            // 
            this.button3_kayitSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button3_kayitSil.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button3_kayitSil.Location = new System.Drawing.Point(333, 548);
            this.button3_kayitSil.Name = "button3_kayitSil";
            this.button3_kayitSil.Size = new System.Drawing.Size(145, 109);
            this.button3_kayitSil.TabIndex = 10;
            this.button3_kayitSil.Text = "Kayıt Sil";
            this.button3_kayitSil.UseVisualStyleBackColor = true;
            this.button3_kayitSil.Click += new System.EventHandler(this.button3_kayitSil_Click_1);
            // 
            // button2_kayitDuzenle
            // 
            this.button2_kayitDuzenle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2_kayitDuzenle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button2_kayitDuzenle.Location = new System.Drawing.Point(185, 548);
            this.button2_kayitDuzenle.Name = "button2_kayitDuzenle";
            this.button2_kayitDuzenle.Size = new System.Drawing.Size(142, 109);
            this.button2_kayitDuzenle.TabIndex = 9;
            this.button2_kayitDuzenle.Text = "Kayıt Düzenle";
            this.button2_kayitDuzenle.UseVisualStyleBackColor = true;
            this.button2_kayitDuzenle.Click += new System.EventHandler(this.button2_kayitDuzenle_Click_1);
            // 
            // button1_kaydiTamamla
            // 
            this.button1_kaydiTamamla.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1_kaydiTamamla.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1_kaydiTamamla.Location = new System.Drawing.Point(18, 548);
            this.button1_kaydiTamamla.Name = "button1_kaydiTamamla";
            this.button1_kaydiTamamla.Size = new System.Drawing.Size(161, 109);
            this.button1_kaydiTamamla.TabIndex = 8;
            this.button1_kaydiTamamla.Text = "Kaydı Tamamla";
            this.button1_kaydiTamamla.UseVisualStyleBackColor = true;
            this.button1_kaydiTamamla.Click += new System.EventHandler(this.button1_kaydiTamamla_Click);
            // 
            // AnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.textBox1_mail);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button3_kayitSil);
            this.Controls.Add(this.button2_kayitDuzenle);
            this.Controls.Add(this.dateTimePicker1_tarih);
            this.Controls.Add(this.label_boyama);
            this.Controls.Add(this.label_sakalBiyik);
            this.Controls.Add(this.label_sac);
            this.Controls.Add(this.comboBox3_saat);
            this.Controls.Add(this.comboBox1_cinsiyet);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button1_kaydiTamamla);
            this.Controls.Add(this.checkBox3_Boyama);
            this.Controls.Add(this.checkBox2_sakalBiyik);
            this.Controls.Add(this.checkBox1_sac);
            this.Controls.Add(this.textBox1_kullaniciAdi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AnaMenu";
            this.Text = "Ana Menü";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox1_mail;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button3_kayitSil;
        private System.Windows.Forms.Button button2_kayitDuzenle;
        private System.Windows.Forms.DateTimePicker dateTimePicker1_tarih;
        private System.Windows.Forms.ComboBox comboBox3_saat;
        internal System.Windows.Forms.ComboBox comboBox1_cinsiyet;
        private System.Windows.Forms.Button button1_kaydiTamamla;
        private System.Windows.Forms.TextBox textBox1_kullaniciAdi;
        private System.Windows.Forms.Label label_boyama;
        private System.Windows.Forms.Label label_sakalBiyik;
        private System.Windows.Forms.Label label_sac;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox2_sakalBiyik;
        private System.Windows.Forms.CheckBox checkBox1_sac;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox checkBox3_Boyama;
    }
}