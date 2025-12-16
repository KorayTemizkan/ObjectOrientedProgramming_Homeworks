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
    public partial class Form21 : Form
    {
        // Yuzey ve Silindir sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillRectangle
        // ,DrawLine , DrawELLİPSE FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Yuzey yuzey1 = new Yuzey();
        Silindir silindir1 = new Silindir();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;

        Rectangle ucuncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        Nokta3D nokta1 = new Nokta3D();
        Nokta3D nokta2 = new Nokta3D();
        Nokta3D nokta3 = new Nokta3D();
        Nokta3D nokta4 = new Nokta3D();

        public Form21()
        {
            InitializeComponent();
        }

        private void Form21_Load(object sender, EventArgs e)
        {
            yuzey1.Nokta3D.X = 100;
            yuzey1.Nokta3D.Y = 100;
            yuzey1.Nokta3D.Z = 0;

            yuzey1.En = 200;
            yuzey1.Boy = 100;

            birinciSekil = new Rectangle(yuzey1.Nokta3D.X, yuzey1.Nokta3D.Y, 200, 100);
            merkez1 = new Rectangle(yuzey1.Nokta3D.X + 100, yuzey1.Nokta3D.Y + 50, 4, 4);
        }
        private void Form21_MouseMove(object sender, MouseEventArgs e)
        {
            silindir1.Nokta3D.X = e.X - 50;
            silindir1.Nokta3D.Y = e.Y - 150;
            silindir1.Nokta3D.Z = 0;
            silindir1.Yaricap = 50;

            nokta1.X = silindir1.Nokta3D.X;
            nokta1.Y = silindir1.Nokta3D.Y + 20;

            nokta2.X = silindir1.Nokta3D.X + 100;
            nokta2.Y = silindir1.Nokta3D.Y + 20;

            nokta3.X = silindir1.Nokta3D.X;
            nokta3.Y = silindir1.Nokta3D.Y + 320;

            nokta4.X = silindir1.Nokta3D.X + 100;
            nokta4.Y = silindir1.Nokta3D.Y + 320;

            ikinciSekil = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y, 100, 30);
            ucuncuSekil = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y + 300, 100, 30);
            merkez2 = new Rectangle((silindir1.Nokta3D.X + 50), (silindir1.Nokta3D.Y + 150), 4, 4);

            Carpismalar.YuzeySilindir(yuzey1, silindir1);
            Invalidate();
        }

        private void Form21_Paint_1(object sender, PaintEventArgs e)
        {

            e.Graphics.FillRectangle(Brushes.Red, birinciSekil);
            e.Graphics.DrawEllipse(Pens.Blue, ikinciSekil);
            e.Graphics.DrawEllipse(Pens.Blue, ucuncuSekil);

            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);

            e.Graphics.DrawLine(Pens.Blue, nokta1.X, nokta1.Y, nokta3.X, nokta3.Y);
            e.Graphics.DrawLine(Pens.Blue, nokta2.X, nokta2.Y, nokta4.X, nokta4.Y);
        }
    }
}
