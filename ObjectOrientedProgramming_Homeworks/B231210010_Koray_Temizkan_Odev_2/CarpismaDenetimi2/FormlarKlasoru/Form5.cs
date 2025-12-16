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
    public partial class Form5 : Form
    {
        // Silindir sınıfından nesneler oluşturulur , koordinat ataması yapılır, e.graphics.DrawLine ve e.graphics.DrawEllipse
        // ile iki elips nesnesi çizdirilir , bu elipslerin köşelerinden çizgiler çekilerek silindir görseli oluşturulur

        Silindir silindir1 = new Silindir();
        Silindir silindir2 = new Silindir();

        Rectangle dikdortgen1;
        Rectangle dikdortgen2;

        Nokta nokta1 = new Nokta();
        Nokta nokta2 = new Nokta();
        Nokta nokta3 = new Nokta();
        Nokta nokta4 = new Nokta();


        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            silindir1.Nokta3D.X = 100;
            silindir1.Nokta3D.Y = 130;
            silindir1.Yaricap = 50;

            silindir2.Nokta3D.X = 100;
            silindir2.Nokta3D.Y = 430;
            silindir2.Yaricap = 50;

            nokta1.X = 200;
            nokta1.Y = 150;

            nokta2.X = 100;
            nokta2.Y = 150;

            nokta3.X = 200;
            nokta3.Y = 450;

            nokta4.X = 100;
            nokta4.Y = 450;

            dikdortgen1 = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y, 100, 30);
            dikdortgen2 = new Rectangle(silindir2.Nokta3D.X, silindir2.Nokta3D.Y, 100, 30);
        }
    
        private void Form5_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, dikdortgen1);
            e.Graphics.DrawEllipse(Pens.Red, dikdortgen2);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta3.X, nokta3.Y);
            e.Graphics.DrawLine(Pens.Red, nokta2.X, nokta2.Y, nokta4.X, nokta4.Y);
        }
    }
}
