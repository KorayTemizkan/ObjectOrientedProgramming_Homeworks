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
    public partial class Form17 : Form
    {
        // DikdortgenPrizma ve Nokta sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawRectangle
        // ,DrawLine FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        DikdortgenPrizma dikdortgenPrizma1 = new DikdortgenPrizma();

        Nokta3D nokta1 = new Nokta3D();
        Nokta3D nokta2 = new Nokta3D();

        Nokta3D nokta3 = new Nokta3D();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;
        Rectangle ucuncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form17()
        {
            InitializeComponent();
        }

        private void Form17_Load(object sender, EventArgs e)
        {
            dikdortgenPrizma1.Nokta.X = 100;
            dikdortgenPrizma1.Nokta.Y = 100;
            dikdortgenPrizma1.Nokta.Z = 0;
            dikdortgenPrizma1.En = 50;
            dikdortgenPrizma1.Boy = 100;
            dikdortgenPrizma1.Derinlik = 50;

            nokta1.X = 100;
            nokta1.Y = 100;

            nokta2.X = 170;
            nokta2.Y = 60;

            birinciSekil = new Rectangle(nokta1.X, nokta1.Y, 50,100);
            ikinciSekil = new Rectangle(nokta2.X, nokta2.Y, 50, 100);
            merkez1 = new Rectangle(nokta1.X+50,nokta1.Y+50, 4, 4);
        }

        private void Form17_MouseMove(object sender, MouseEventArgs e)
        {
            nokta3.X = e.X - 5;
            nokta3.Y = e.Y - 5;
            nokta3.Z = 0;

            ucuncuSekil = new Rectangle(nokta3.X, nokta3.Y, 10, 10);
            merkez2 = new Rectangle(e.X - 2, e.Y - 2, 5, 5);

            Carpismalar.NoktaDikdortgenPrizma(nokta3,dikdortgenPrizma1);
            Invalidate();
        }

        private void Form17_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, birinciSekil);
            e.Graphics.DrawRectangle(Pens.Red, ikinciSekil);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y, nokta2.X + 50, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X +50, nokta1.Y + 100, nokta2.X + 50, nokta2.Y + 100);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y + 100, nokta2.X, nokta2.Y + 100);

            e.Graphics.FillEllipse(Brushes.Blue, ucuncuSekil);
        }
    }
}
