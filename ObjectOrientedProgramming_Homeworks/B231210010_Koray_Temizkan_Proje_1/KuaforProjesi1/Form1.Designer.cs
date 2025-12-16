namespace KuaforProjesi1
{
    partial class Form1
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
            this.label3_hosGeldiniz = new System.Windows.Forms.Label();
            this.checkBox1_sifreGizleyici = new System.Windows.Forms.CheckBox();
            this.button1_girisYap = new System.Windows.Forms.Button();
            this.textBox2_sifre = new System.Windows.Forms.TextBox();
            this.textBox1_kullaniciAdi = new System.Windows.Forms.TextBox();
            this.label2_sifre = new System.Windows.Forms.Label();
            this.label1_kullaniciAdi = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label3_hosGeldiniz
            // 
            this.label3_hosGeldiniz.AutoSize = true;
            this.label3_hosGeldiniz.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3_hosGeldiniz.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3_hosGeldiniz.Location = new System.Drawing.Point(37, 75);
            this.label3_hosGeldiniz.Name = "label3_hosGeldiniz";
            this.label3_hosGeldiniz.Size = new System.Drawing.Size(292, 38);
            this.label3_hosGeldiniz.TabIndex = 13;
            this.label3_hosGeldiniz.Text = "HOS GELDINIZ";
            // 
            // checkBox1_sifreGizleyici
            // 
            this.checkBox1_sifreGizleyici.AutoSize = true;
            this.checkBox1_sifreGizleyici.Location = new System.Drawing.Point(335, 174);
            this.checkBox1_sifreGizleyici.Name = "checkBox1_sifreGizleyici";
            this.checkBox1_sifreGizleyici.Size = new System.Drawing.Size(18, 17);
            this.checkBox1_sifreGizleyici.TabIndex = 12;
            this.checkBox1_sifreGizleyici.UseVisualStyleBackColor = true;
            // 
            // button1_girisYap
            // 
            this.button1_girisYap.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1_girisYap.Location = new System.Drawing.Point(132, 215);
            this.button1_girisYap.Name = "button1_girisYap";
            this.button1_girisYap.Size = new System.Drawing.Size(148, 34);
            this.button1_girisYap.TabIndex = 2;
            this.button1_girisYap.Text = "Giris Yap";
            this.button1_girisYap.UseVisualStyleBackColor = false;
            this.button1_girisYap.Click += new System.EventHandler(this.button1_girisYap_Click_1);
            // 
            // textBox2_sifre
            // 
            this.textBox2_sifre.Location = new System.Drawing.Point(186, 169);
            this.textBox2_sifre.Name = "textBox2_sifre";
            this.textBox2_sifre.PasswordChar = '*';
            this.textBox2_sifre.Size = new System.Drawing.Size(143, 22);
            this.textBox2_sifre.TabIndex = 1;
            // 
            // textBox1_kullaniciAdi
            // 
            this.textBox1_kullaniciAdi.Location = new System.Drawing.Point(186, 132);
            this.textBox1_kullaniciAdi.Name = "textBox1_kullaniciAdi";
            this.textBox1_kullaniciAdi.Size = new System.Drawing.Size(143, 22);
            this.textBox1_kullaniciAdi.TabIndex = 0;
            // 
            // label2_sifre
            // 
            this.label2_sifre.AutoSize = true;
            this.label2_sifre.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2_sifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2_sifre.Location = new System.Drawing.Point(39, 169);
            this.label2_sifre.Name = "label2_sifre";
            this.label2_sifre.Size = new System.Drawing.Size(123, 25);
            this.label2_sifre.TabIndex = 8;
            this.label2_sifre.Text = "Sifre             :";
            // 
            // label1_kullaniciAdi
            // 
            this.label1_kullaniciAdi.AutoSize = true;
            this.label1_kullaniciAdi.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1_kullaniciAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1_kullaniciAdi.ForeColor = System.Drawing.Color.Black;
            this.label1_kullaniciAdi.Location = new System.Drawing.Point(39, 132);
            this.label1_kullaniciAdi.Name = "label1_kullaniciAdi";
            this.label1_kullaniciAdi.Size = new System.Drawing.Size(127, 25);
            this.label1_kullaniciAdi.TabIndex = 7;
            this.label1_kullaniciAdi.Text = "Kullanici adi :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(41, 328);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(299, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "Ad : admin , Şifre : 1923 ; olarak giriş yapabilirsiniz";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(382, 353);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3_hosGeldiniz);
            this.Controls.Add(this.checkBox1_sifreGizleyici);
            this.Controls.Add(this.button1_girisYap);
            this.Controls.Add(this.textBox2_sifre);
            this.Controls.Add(this.textBox1_kullaniciAdi);
            this.Controls.Add(this.label2_sifre);
            this.Controls.Add(this.label1_kullaniciAdi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yönetim Giris Ekrani";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3_hosGeldiniz;
        private System.Windows.Forms.CheckBox checkBox1_sifreGizleyici;
        private System.Windows.Forms.Button button1_girisYap;
        private System.Windows.Forms.TextBox textBox2_sifre;
        private System.Windows.Forms.TextBox textBox1_kullaniciAdi;
        private System.Windows.Forms.Label label2_sifre;
        private System.Windows.Forms.Label label1_kullaniciAdi;
        private System.Windows.Forms.Label label1;
    }
}

