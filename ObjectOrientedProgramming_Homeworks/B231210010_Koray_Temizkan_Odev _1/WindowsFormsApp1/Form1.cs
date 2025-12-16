/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**	
**				ÖDEV NUMARASI..........: Koray
**				ÖĞRENCİ ADI............: Temizkan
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
using System.IO;


namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string dosyaYolu = "";

        public Form1()
        {
            InitializeComponent();
        }

        //****************************************************************************************************
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void toolStripMenuItem7_Click(object sender, EventArgs e) { }

        //****************************************************************************************************

        private void yeniSayfaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void yeniPencereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Application.ProductName);
        }

        private void dosyaAcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Metin dosyasi seciniz";
            openFileDialog1.Filter = "Metin Dosyasi(*.txt)|*.txt";
            openFileDialog1.ShowDialog();
            string dosyaYolu = openFileDialog1.FileName;
            FileInfo seciliDosya = new FileInfo(dosyaYolu);
            StreamReader dosyaIcerik = seciliDosya.OpenText();
            richTextBox1.Text = dosyaIcerik.ReadToEnd();
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(dosyaYolu))
            {
                DialogResult result = MessageBox.Show("Dosya daha önce kaydedilmiş. Üzerine yazmak istiyor musunuz?", "Kaydet", MessageBoxButtons.YesNoCancel);

                if (result == DialogResult.Yes)
                {
                    richTextBox1.SaveFile(dosyaYolu, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Dosya başarıyla kaydedildi.");
                }

                else
                {
                    MessageBox.Show("Kaydetme islemi iptal edildi!");
                }
            }

            else
            {
                saveFileDialog1.Title = "TXT olarak kaydet";
                saveFileDialog1.FileName = "Adsiz";
                saveFileDialog1.Filter = "Metin Dosyasi(*.txt)|*.txt";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    dosyaYolu = saveFileDialog1.FileName;
                    MessageBox.Show("Dosya başarıyla kaydedildi!");
                }
            }
        }

        private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show("Programi kapatmak istediginize emin misiniz  , kaydedilmemis dosyalar olabilir!", "Cikis", MessageBoxButtons.YesNo);
            if (secim == DialogResult.Yes)
            {
                Application.Exit();
            }

            else
            {
                MessageBox.Show("Cikis iptal edildi !");
            }
        }

        private void geriAlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapistirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectedText = "";
        }

        private void kesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapistirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(Console.NumberLock==true)
            {
                labelNumLock.Text = "NumLock acik!";
                labelNumLock.ForeColor= Color.Green;
            }

            else
            {
                labelNumLock.Text = "NumLock kapali!";
                labelNumLock.ForeColor = Color.Red;
            }

            if(Console.CapsLock==false)
            {
                labelCapsLock.Text = "CapsLock acik!";
                labelCapsLock.ForeColor = Color.Green;
            }

            else
            {
                labelCapsLock.Text = "CapsLock kapali!";
                labelCapsLock.ForeColor = Color.Red;
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            labelCharacterLength.Text = "Uzunluk : " + richTextBox1.TextLength.ToString();
        }

        private void yaziTipiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = fontDialog1.Font;
                }

                else
                {
                    richTextBox1.Font = fontDialog1.Font;
                }
            }
        }

        private void arkaPlanRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionBackColor = colorDialog1.Color;
                }
                else
                {
                    richTextBox1.BackColor = colorDialog1.Color;
                }
            }
        }

        private void yaziRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionColor = colorDialog1.Color;
                }
                else
                {
                    richTextBox1.ForeColor = colorDialog1.Color;
                }
            }
        }


        private void saatTarihToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string tarih = DateTime.Now.ToString("dd.MM.yyyy");
            richTextBox1.AppendText("\nTarih: " + tarih);
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
           
        }

        private void notDefteriHakkindaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("\nYapimci : Koray Temizkan , bu yaziyi silmek icin CTRL+Z ya da GERİ AL yapabilirsiniz");
        }

        private void farkliKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "TXT olarak kaydet";
            saveFileDialog1.FileName = "Adsiz";
            saveFileDialog1.Filter = "Metin Dosyasi(*.txt)|*.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                MessageBox.Show("Kaydetme islemi basarili!");
            }

            else
            {
                MessageBox.Show("Kaydetme islemi iptal edildi!");
            }
        }

        private void yardimToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Sayfa sifirlanacak ve C şablonu yazılacaktır , emin misiniz?", "Kaydet", MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Yes)
            {
                richTextBox1.Clear();
                MessageBox.Show("C sablonu yazilmistir.");
            }

            richTextBox1.AppendText("#include <stdio.h>\r\n\r\nint main()\r\n{\r\n   printf(\"Hello, World!\");\r\n   return 0;\r\n}");
        }

        private void cToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Sayfa sifirlanacak ve C++ şablonu yazılacaktır , emin misiniz?", "Kaydet", MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Yes)
            {
                richTextBox1.Clear();
                MessageBox.Show("C++ sablonu yazilmistir.");
            }


            richTextBox1.AppendText("#include <iostream>\r\n\r\nint main() {\r\n    std::cout << \"Hello World!\";\r\n    return 0;\r\n}\r\n");
        }

        private void cToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Sayfa sifirlanacak ve C# şablonu yazılacaktır , emin misiniz?", "Kaydet", MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Yes)
            {
                richTextBox1.Clear();
                MessageBox.Show("C# sablonu yazilmistir.");
            }

            richTextBox1.AppendText("using System; \r\n\r\nnamespace HelloWorldApp\r\n{ \r\n    \r\n    class Geeks\r\n    { \r\n        static void Main(string[] args)\r\n       { \r\n            Console.WriteLine(\"Hello World!\"); \r\n  \r\n            Console.ReadKey(); \r\n        } \r\n    } \r\n}");
        }

        private void kaydetToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(dosyaYolu))
            {
                DialogResult result = MessageBox.Show("Dosya daha önce kaydedilmiş. Üzerine yazmak istiyor musunuz?", "Kaydet", MessageBoxButtons.YesNoCancel);

                if (result == DialogResult.Yes)
                {
                    richTextBox1.SaveFile(dosyaYolu, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Dosya başarıyla kaydedildi.");
                }

                else
                {
                    MessageBox.Show("Kaydetme islemi iptal edildi!");
                }
            }

            else
            {
                saveFileDialog1.Title = "C olarak kaydet";
                saveFileDialog1.FileName = "Adsiz";
                saveFileDialog1.Filter = "C Dosyası(*.c)|*.c";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    dosyaYolu = saveFileDialog1.FileName;
                    MessageBox.Show("Dosya başarıyla kaydedildi!");
                }
            }
        }

        private void kaydetToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(dosyaYolu))
            {
                DialogResult result = MessageBox.Show("Dosya daha önce kaydedilmiş. Üzerine yazmak istiyor musunuz?", "Kaydet", MessageBoxButtons.YesNoCancel);

                if (result == DialogResult.Yes)
                {
                    richTextBox1.SaveFile(dosyaYolu, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Dosya başarıyla kaydedildi.");
                }

                else
                {
                    MessageBox.Show("Kaydetme islemi iptal edildi!");
                }
            }

            else
            {
                saveFileDialog1.Title = "CPP olarak kaydet";
                saveFileDialog1.FileName = "Adsiz";
                saveFileDialog1.Filter = "C++ Dosyasi(*.cpp)|*.cpp";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    dosyaYolu = saveFileDialog1.FileName;
                    MessageBox.Show("Dosya başarıyla kaydedildi!");
                }
            }
        }

        private void kaydetToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(dosyaYolu))
            {
                DialogResult result = MessageBox.Show("Dosya daha önce kaydedilmiş. Üzerine yazmak istiyor musunuz?", "Kaydet", MessageBoxButtons.YesNoCancel);

                if (result == DialogResult.Yes)
                {
                    richTextBox1.SaveFile(dosyaYolu, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Dosya başarıyla kaydedildi.");
                }

                else
                {
                    MessageBox.Show("Kaydetme islemi iptal edildi!");
                }
            }

            else
            {
                saveFileDialog1.Title = "CS olarak kaydet";
                saveFileDialog1.FileName = "Adsiz";
                saveFileDialog1.Filter = "Cs Dosyasi(*.cs)|*.cs";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    dosyaYolu = saveFileDialog1.FileName;
                    MessageBox.Show("Dosya başarıyla kaydedildi!");
                }
            }
        }

        private void tumunuSecToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }
    }
}
