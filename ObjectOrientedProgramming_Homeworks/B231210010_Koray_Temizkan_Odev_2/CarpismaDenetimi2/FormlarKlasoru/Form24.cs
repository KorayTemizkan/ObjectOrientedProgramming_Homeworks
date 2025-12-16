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
    public partial class Form24 : Form
    {
        // Dikdortgenprizma ve DikdortgenPrizma sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawLine
        // ve DrawRectangle ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        DikdortgenPrizma dikdortgenPrizma1 = new DikdortgenPrizma();
        DikdortgenPrizma dikdortgenPrizma2 = new DikdortgenPrizma();

        Nokta3D nokta1 = new Nokta3D();
        Nokta3D nokta2 = new Nokta3D();
        Nokta3D nokta3 = new Nokta3D();
        Nokta3D nokta4 = new Nokta3D();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;
        Rectangle ucuncuSekil;
        Rectangle dorduncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form24()
        {
            InitializeComponent();
        }

        private void Form24_Load(object sender, EventArgs e)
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

            birinciSekil = new Rectangle(nokta1.X, nokta1.Y, 50, 100);
            ikinciSekil = new Rectangle(nokta2.X, nokta2.Y, 50, 100);
            merkez1 = new Rectangle(nokta1.X + 50, nokta1.Y + 50, 4, 4);
        }

        private void Form24_MouseMove(object sender, MouseEventArgs e)
        {
            dikdortgenPrizma2.Nokta.X = e.X - 100;
            dikdortgenPrizma2.Nokta.Y = e.Y - 100;
            dikdortgenPrizma2.Nokta.Z = 0;


            dikdortgenPrizma2.En = 50;
            dikdortgenPrizma2.Boy = 100;
            dikdortgenPrizma2.Derinlik = 50;

            nokta3.X = e.X - 100;
            nokta3.Y = e.Y - 100;

            nokta4.X = e.X - 170;
            nokta4.Y = e.Y - 60;

            ucuncuSekil = new Rectangle(nokta3.X, nokta3.Y, 50, 100);
            dorduncuSekil = new Rectangle(nokta4.X, nokta4.Y, 50, 100);

            Carpismalar.DikdortgenPrizmaDikdortgenPrizma(dikdortgenPrizma1, dikdortgenPrizma2);
            Invalidate();
        }

        private void Form24_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, birinciSekil);
            e.Graphics.DrawRectangle(Pens.Red, ikinciSekil);
            e.Graphics.DrawLine(Pens.Red, nokta3.X, nokta3.Y, nokta4.X, nokta4.Y);
            e.Graphics.DrawLine(Pens.Red, nokta3.X + 50, nokta3.Y, nokta4.X + 50, nokta4.Y);
            e.Graphics.DrawLine(Pens.Red, nokta3.X + 50, nokta3.Y + 100, nokta4.X + 50, nokta4.Y + 100);
            e.Graphics.DrawLine(Pens.Red, nokta3.X, nokta3.Y + 100, nokta4.X, nokta4.Y + 100);

            e.Graphics.DrawRectangle(Pens.Red, ucuncuSekil);
            e.Graphics.DrawRectangle(Pens.Red, dorduncuSekil);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y, nokta2.X + 50, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y + 100, nokta2.X + 50, nokta2.Y + 100);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y + 100, nokta2.X, nokta2.Y + 100);
        }
    }
}
