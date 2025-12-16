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
    public partial class Form4 : Form
    {
        // Nokta sınıfından nesne oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve e.graphics.DrawRectangle
        // ile cisim nesnesi çizdirilir

        Nokta nokta = new Nokta();
        Rectangle cisim;

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            nokta.X = 100;
            nokta.Y = 100;
            cisim = new Rectangle(nokta.X, nokta.Y, 60, 200);
        }

        private void Form4_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, cisim);
        }
    }
}
