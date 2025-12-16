using CarpismaDenetimi2.CarpismalarKlasoru;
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
    public partial class Form22 : Form
    {
        // Yuzey ve DikdortgenPrizma sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawEllipse
        // ,DrawRectangle ve DrawLine ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Yuzey yuzey1 = new Yuzey();
        DikdortgenPrizma dikdortgenPrizma1 = new DikdortgenPrizma();

        Nokta3D nokta1 = new Nokta3D();
        Nokta3D nokta2 = new Nokta3D();

        Rectangle birinciSekil;

        Rectangle ikinciSekil;
        Rectangle ucuncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form22()
        {
            InitializeComponent();
        }

        private void Form22_Load(object sender, EventArgs e)
        {
            yuzey1.Nokta3D.X = 100;
            yuzey1.Nokta3D.Y = 100;
            yuzey1.Nokta3D.Z = 0;

            yuzey1.En = 200;
            yuzey1.Boy = 100;

            birinciSekil = new Rectangle(yuzey1.Nokta3D.X, yuzey1.Nokta3D.Y, 200, 100);
            merkez1 = new Rectangle(yuzey1.Nokta3D.X + 100, yuzey1.Nokta3D.Y + 50, 4, 4);
        }

        private void Form22_MouseMove(object sender, MouseEventArgs e)
        {
            dikdortgenPrizma1.Nokta.X = e.X-100;
            dikdortgenPrizma1.Nokta.Y = e.Y-100;
            dikdortgenPrizma1.Nokta.Z = 0;


            dikdortgenPrizma1.En = 50;
            dikdortgenPrizma1.Boy = 100;
            dikdortgenPrizma1.Derinlik = 50;

            nokta1.X = e.X-100;
            nokta1.Y = e.Y-100;

            nokta2.X = e.X-170;
            nokta2.Y = e.Y-60;

            ikinciSekil = new Rectangle(nokta1.X, nokta1.Y, 50, 100);
            ucuncuSekil = new Rectangle(nokta2.X, nokta2.Y, 50, 100);

            Carpismalar.YuzeyDikdortgenPrizma(yuzey1, dikdortgenPrizma1);
            Invalidate();
        }

        private void Form22_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinciSekil);

            e.Graphics.DrawRectangle(Pens.Red, ikinciSekil);
            e.Graphics.DrawRectangle(Pens.Red, ucuncuSekil);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y, nokta2.X + 50, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y + 100, nokta2.X + 50, nokta2.Y + 100);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y + 100, nokta2.X, nokta2.Y + 100);

            e.Graphics.DrawEllipse(Pens.Yellow, merkez1);
            e.Graphics.DrawEllipse(Pens.Yellow, merkez2);
        }
    }
}
