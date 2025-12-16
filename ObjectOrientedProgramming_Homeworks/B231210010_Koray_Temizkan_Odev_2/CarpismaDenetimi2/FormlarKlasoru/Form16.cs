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
    public partial class Form16 : Form
    {
        // Nokta ve Silindir sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawEllipse
        // ,DrawEline ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Nokta3D nokta5 = new Nokta3D();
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

        public Form16()
        {
            InitializeComponent();
        }

        private void Form16_Load(object sender, EventArgs e)
        {
            silindir1.Nokta3D.X = 100;
            silindir1.Nokta3D.Y = 100;
            silindir1.Yaricap = 100;
            silindir1.Nokta3D.Z = 0;

            nokta1.X = 200;
            nokta1.Y = 110;

            nokta2.X = 100;
            nokta2.Y = 110;

            nokta3.X = 200;
            nokta3.Y = 410;

            nokta4.X = 100;
            nokta4.Y = 410;

            birinciSekil = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y, 100, 30);
            ikinciSekil = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y + 300, 100, 30);
            merkez1 = new Rectangle((silindir1.Nokta3D.X + 50), (silindir1.Nokta3D.Y + 150), 4, 4);
        }

        private void Form16_MouseMove(object sender, MouseEventArgs e)
        {
            nokta5.X = e.X - 5;
            nokta5.Y = e.Y - 5;
            nokta5.Z = 0;

            ucuncuSekil = new Rectangle(nokta5.X, nokta5.Y, 10, 10);
            merkez2 = new Rectangle(e.X - 2, e.Y - 2, 5, 5);

            Carpismalar.NoktaSilindir(nokta5, silindir1);
            Invalidate();
        }

        private void Form16_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, birinciSekil);
            e.Graphics.DrawEllipse(Pens.Red, ikinciSekil);

            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta3.X, nokta3.Y);
            e.Graphics.DrawLine(Pens.Red, nokta2.X, nokta2.Y, nokta4.X, nokta4.Y);

            e.Graphics.FillEllipse(Brushes.Blue, ucuncuSekil);

            e.Graphics.DrawEllipse(Pens.Yellow, merkez1);
            e.Graphics.DrawEllipse(Pens.Yellow, merkez2);
        }
    }
}
