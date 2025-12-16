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
    public partial class Form8 : Form
    {
        // Nokta sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve e.graphics.DrawRectangle
        // ile cisim nesnesi çizdirilir. İki dikdörtgen ve çizgiler ile prizma tamamlanır

        Nokta nokta1 = new Nokta();
        Nokta nokta2 = new Nokta();

        Rectangle dikdortgen1;
        Rectangle dikdortgen2;

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            nokta1.X = 100;
            nokta1.Y = 100;

            nokta2.X = 170;
            nokta2.Y = 60;

            dikdortgen1 = new Rectangle(nokta1.X, nokta1.Y, 60, 200);
            dikdortgen2 = new Rectangle(nokta2.X, nokta2.Y, 60, 200);

        }

        private void Form8_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, dikdortgen1);
            e.Graphics.DrawRectangle(Pens.Red, dikdortgen2);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 60, nokta1.Y, nokta2.X + 60, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 60, nokta1.Y+200, nokta2.X + 60, nokta2.Y+200);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y + 200, nokta2.X, nokta2.Y+200);
        }
    }
}
