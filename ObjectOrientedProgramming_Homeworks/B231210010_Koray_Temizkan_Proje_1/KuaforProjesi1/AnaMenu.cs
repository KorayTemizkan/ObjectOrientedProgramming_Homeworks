/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**			     	BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				    NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2023-2024 BAHAR DÖNEMİ
**	
**				ÖDEV NUMARASI..........: 3
**				ÖĞRENCİ ADI............: Koray Temizkan
**				ÖĞRENCİ NUMARASI.......: B231210010
**              DERSİN ALINDIĞI GRUP...: 1. Öğretim A Gurubu
****************************************************************************/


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
    public partial class AnaMenu : Form
    {
        BindingList<Randevu> randevular = new BindingList<Randevu>();

        public AnaMenu()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_kaydiTamamla_Click(object sender, EventArgs e)
        {
            bool at = textBox1_mail.Text.Contains("@");
            bool nokta = textBox1_mail.Text.Contains(".");

            DateTime tarih = dateTimePicker1_tarih.Value.Date;
            DateTime minimumTarih = DateTime.Today.AddDays(1);
            DateTime maksimumTarih = DateTime.Today.AddDays(14);

            string kullaniciAdi = textBox1_kullaniciAdi.Text;
            string cinsiyet = comboBox1_cinsiyet.Text;
            string saat = comboBox3_saat.Text;
            string mail = textBox1_mail.Text;
            bool sac = checkBox1_sac.Checked;
            bool sakalBiyik = checkBox2_sakalBiyik.Checked;
            bool boyama = checkBox3_Boyama.Checked;
            int toplamTutar = 0;

            foreach (Randevu existingRandevu in randevular)
            {
                if (existingRandevu.Tarih == tarih && existingRandevu.Saat == saat)
                {
                    MessageBox.Show("Bu tarih ve saatte zaten bir randevu var. Lütfen başka bir zaman seçin.");
                    return;
                }
            }

            if (at && nokta && tarih >= minimumTarih && tarih <= maksimumTarih)
            {
                if (sac)
                {
                    toplamTutar = toplamTutar + 150;
                }

                if (sakalBiyik)
                {
                    toplamTutar = toplamTutar + 50;
                }

                if (boyama)
                {
                    toplamTutar = toplamTutar + 100;
                }

                dataGridView1.DataSource = randevular;
                Randevu randevu = new Randevu { KullaniciAdi = kullaniciAdi, Cinsiyet = cinsiyet, Tarih = tarih, Saat = saat, Mail = mail, Sac = sac, SakalBiyik = sakalBiyik, Boyama = boyama, ToplamTutar = toplamTutar };
                randevular.Add(randevu);
            }

            else
            {
                MessageBox.Show("Eksik ya da hatalı giriş !");
            }
        }

        private void button2_kayitDuzenle_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                bool sac = checkBox1_sac.Checked;
                bool sakalBiyik = checkBox2_sakalBiyik.Checked;
                bool boyama = checkBox3_Boyama.Checked;
                int toplamTutar = 0;

                if (sac)
                {
                    toplamTutar = toplamTutar + 150;
                }

                if (sakalBiyik)
                {
                    toplamTutar = toplamTutar + 50;
                }

                if (boyama)
                {
                    toplamTutar = toplamTutar + 100;
                }

                Randevu randevu = (Randevu)dataGridView1.SelectedRows[0].DataBoundItem;
                randevu.KullaniciAdi = textBox1_kullaniciAdi.Text;
                randevu.Cinsiyet = comboBox1_cinsiyet.Text;
                randevu.Tarih = dateTimePicker1_tarih.Value;
                randevu.Saat = comboBox3_saat.Text;
                randevu.Mail = textBox1_mail.Text;
                randevu.Sac = checkBox1_sac.Checked;
                randevu.SakalBiyik = checkBox2_sakalBiyik.Checked;
                randevu.Boyama = checkBox3_Boyama.Checked;

                randevu.ToplamTutar = toplamTutar;

                dataGridView1.Refresh();
            }
        }

        private void button3_kayitSil_Click_1(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                Randevu randevu = (Randevu)dataGridView1.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show(randevu.KullaniciAdi + "silinsin mi?", "Randevuyu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    randevular.Remove(randevu);
                    dataGridView1.Refresh();
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Randevu randevu = (Randevu)dataGridView1.SelectedRows[0].DataBoundItem;
                textBox1_kullaniciAdi.Text = randevu.KullaniciAdi;
                comboBox1_cinsiyet.Text = randevu.Cinsiyet;
                dateTimePicker1_tarih.Value = randevu.Tarih;
                comboBox3_saat.Text = randevu.Saat;
                textBox1_mail.Text = randevu.Mail;
                checkBox1_sac.Checked = randevu.Sac;
                checkBox2_sakalBiyik.Checked = randevu.SakalBiyik;
                checkBox3_Boyama.Checked = randevu.Boyama;
                dataGridView1.Refresh();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}