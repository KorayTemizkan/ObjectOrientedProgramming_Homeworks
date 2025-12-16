using CarpismaDenetimi2.FormlarKlasoru;
using CarpismaDenetimi2.GeometrikCisimlerKlasoru;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarpismaDenetimi2
{
    // Menümüzde her bir çizim ve çarpışma için ayrı ayrı form oluşturulur . Her bir form sınıfından yeni bir nesne
    // oluşturularak .show fonksiyonu ile görüntülemeyi sağlar . Seçimler menüStrip üzerinden yapılır
    public partial class CarpismaDenetimi : Form
    {
        public CarpismaDenetimi()
        {
            InitializeComponent();
        }

        private void noktaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Show();
        }

        private void cemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.ShowDialog();
            this.Show();
        }

        private void dortgenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.ShowDialog();
            this.Show();
        }

        private void dikdortgenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.ShowDialog();
            this.Show();
        }

        private void silindirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 form5 = new Form5();
            form5.ShowDialog();
            this.Show();
        }

        private void kureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form6 form6 = new Form6();
            form6.ShowDialog();
            this.Show();
        }

        private void yuzeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form7 form7 = new Form7();
            form7.ShowDialog();
            this.Show();
        }

        private void dikdortgenPrizmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form8 = new Form8();
            form8.ShowDialog();
            this.Show();
        }

        private void noktaDikdortgenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form9 form9 = new Form9();
            form9.ShowDialog();
            this.Show();
        }

        private void dikdortgenDikdortgenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form10 form10 = new Form10();
            form10.ShowDialog();
            this.Show();
        }

        private void cemberCemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form11 form11 = new Form11();
            form11.ShowDialog();
            this.Show();
        }

        private void kureKureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form12 form12 = new Form12();
            form12.ShowDialog();
            this.Show();
        }

        private void silindirSilindirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form13 form13 = new Form13();
            form13.ShowDialog();
            this.Show();
        }

        private void noktaCemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form14 form14 = new Form14();
            form14.ShowDialog();
            this.Show();
        }

        private void noktaKureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form15 form15 = new Form15();
            form15.ShowDialog();
            this.Show();
        }

        private void noktaSilindirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form16 form16 = new Form16();
            form16.ShowDialog();
            this.Show();
        }

        private void noktaDikdortgenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form17 form17 = new Form17();
            form17.ShowDialog();
            this.Show();
        }

        private void dikdortgenPrizmaDikdortgenPrizmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form24 form24 = new Form24();
            form24.ShowDialog();
            this.Show();
        }

        private void kureSilindirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form23 form23 = new Form23();
            form23.ShowDialog();
            this.Show();
        }

        private void dikdortgenCemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form18 form18 = new Form18();
            form18.ShowDialog();
            this.Show();
        }

        private void kureDikdortgenPrizmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form19 form19 = new Form19();
            form19.ShowDialog();
            this.Show();
        }

        private void yuzeyKureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form20 form20 = new Form20();
            form20.ShowDialog();
            this.Show();
        }

        private void yuzeySilindirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form21 form21 = new Form21();
            form21.ShowDialog();
            this.Show();
        }

        private void yuzeyDikdortgenPrizmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form22 form22 = new Form22();
            form22.ShowDialog();
            this.Show();
        }

        private void CarpismaDenetimi_Load(object sender, EventArgs e)
        {
        }
    }
}
