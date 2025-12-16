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

namespace CarpismaDenetimi2.FormlarKlasoru
{
    public partial class Form3 : Form
    {
        // Nokta sınıfından nesneler oluşturulur , koordinat ataması yapılır ve  e.graphics.DrawLine
        // ile cisim nesnesi çizdirilir

        Nokta nokta1 = new Nokta();
        Nokta nokta2 = new Nokta();
        Nokta nokta3 = new Nokta();
        Nokta nokta4 = new Nokta();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            nokta1.X = 100;
            nokta1.Y = 100;

            nokta2.X = 300;
            nokta2.Y = 100;

            nokta3.X = 100;
            nokta3.Y = 200;

            nokta4.X = 300;
            nokta4.Y = 200;
        }

        private void Form3_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta3.X, nokta3.Y);
            e.Graphics.DrawLine(Pens.Red, nokta3.X, nokta3.Y, nokta4.X, nokta4.Y);
            e.Graphics.DrawLine(Pens.Red, nokta2.X, nokta2.Y, nokta4.X, nokta4.Y);
        }
    }
}
