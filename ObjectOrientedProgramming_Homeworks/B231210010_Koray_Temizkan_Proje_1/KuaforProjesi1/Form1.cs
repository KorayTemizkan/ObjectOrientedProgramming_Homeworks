using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KuaforProjesi1
{
    public partial class Form1 : Form
    {
        AnaMenu anaMenu = new AnaMenu();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_sifreGizleyici_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1_sifreGizleyici.Checked)
            {
                textBox2_sifre.PasswordChar = '\0';
            }

            else
            {
                textBox2_sifre.PasswordChar = '*';
            }
        }

        private void button1_girisYap_Click_1(object sender, EventArgs e)
        {
            if (textBox1_kullaniciAdi.Text == "admin" && textBox2_sifre.Text == "1923")
            {
                MessageBox.Show("Yonetici girisi basarili !", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information); ;
                anaMenu.ShowDialog();
            }

            else if (textBox1_kullaniciAdi.Text == "calisan1" && textBox2_sifre.Text == "1922")
            {
                MessageBox.Show("1. Calisan girisi basarili !", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information); ;
                anaMenu.ShowDialog();
            }

            else if (textBox1_kullaniciAdi.Text == "calisan2" && textBox2_sifre.Text == "1921")
            {
                MessageBox.Show("1. Calisan girisi basarili !", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information); ;
                anaMenu.ShowDialog();
            }

            else
            {
                MessageBox.Show("Kullanici bulunamadi , yeniden deneyiniz !", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
