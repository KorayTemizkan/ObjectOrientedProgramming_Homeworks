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
    public partial class Form2 : Form
    {
        // Çember sınıfından nesne oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve e.graphics.DrawEllipse
        // ile cisim nesnesi çizdirilir

        Cember cember1 = new Cember();
        Rectangle cisim;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cember1.Nokta.X = 200;
            cember1.Nokta.Y = 200;
            cember1.Yaricap = 50;

            cisim = new Rectangle(cember1.Nokta.X, cember1.Nokta.Y, 100, 100);
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, cisim);
        }
    }
}
