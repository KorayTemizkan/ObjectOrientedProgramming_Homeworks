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
    public partial class Form13 : Form
    {
        // Silindir ve Silindir sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillRectangle
        // , FillEllipse ve DrawLine ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Silindir silindir1 = new Silindir();
        Silindir silindir2 = new Silindir();

        Rectangle birinciCember;
        Rectangle ikinciCember;
        Rectangle ucuncuCember;
        Rectangle dorduncuCember;

        Rectangle merkez1;
        Rectangle merkez2;

        Nokta nokta1 = new Nokta();
        Nokta nokta2 = new Nokta();
        Nokta nokta3 = new Nokta();
        Nokta nokta4 = new Nokta();
        Nokta nokta5 = new Nokta();
        Nokta nokta6 = new Nokta();
        Nokta nokta7 = new Nokta();
        Nokta nokta8 = new Nokta();

        public Form13()
        {
            InitializeComponent();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            silindir1.Nokta3D.X = 100;
            silindir1.Nokta3D.Y = 130;
            silindir1.Nokta3D.Z = 0;
            silindir1.Yaricap = 50;

            nokta1.X = 200;
            nokta1.Y = 150;

            nokta2.X = 100;
            nokta2.Y = 150;

            nokta3.X = 200;
            nokta3.Y = 450;

            nokta4.X = 100;
            nokta4.Y = 450;

            birinciCember = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y, 100, 30);
            ikinciCember = new Rectangle(silindir1.Nokta3D.X, silindir1.Nokta3D.Y+300, 100, 30);
            merkez1 = new Rectangle((silindir1.Nokta3D.X + 50), (silindir1.Nokta3D.Y + 150), 4, 4);
        }

        private void Form13_MouseMove(object sender, MouseEventArgs e)
        {
            silindir2.Nokta3D.X = e.X-50;
            silindir2.Nokta3D.Y = e.Y-150;
            silindir2.Nokta3D.Z = 0;
            silindir2.Yaricap = 50;

            nokta5.X = silindir2.Nokta3D.X;
            nokta5.Y = silindir2.Nokta3D.Y+20;

            nokta6.X = silindir2.Nokta3D.X+100;
            nokta6.Y = silindir2.Nokta3D.Y+20;

            nokta7.X = silindir2.Nokta3D.X;
            nokta7.Y = silindir2.Nokta3D.Y+320;

            nokta8.X = silindir2.Nokta3D.X + 100;
            nokta8.Y = silindir2.Nokta3D.Y +320;

            ucuncuCember = new Rectangle(silindir2.Nokta3D.X, silindir2.Nokta3D.Y, 100, 30);
            dorduncuCember = new Rectangle(silindir2.Nokta3D.X, silindir2.Nokta3D.Y+300, 100, 30);
            merkez2 = new Rectangle((silindir2.Nokta3D.X + 50), (silindir2.Nokta3D.Y + 150), 4, 4);

            Carpismalar.SilindirSilindir(silindir1, silindir2);
            Invalidate();
        }

        private void Form13_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, birinciCember);
            e.Graphics.DrawEllipse(Pens.Red, ikinciCember);

            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta3.X, nokta3.Y);
            e.Graphics.DrawLine(Pens.Red, nokta2.X, nokta2.Y, nokta4.X, nokta4.Y);

            e.Graphics.DrawEllipse(Pens.Blue, ucuncuCember);
            e.Graphics.DrawEllipse(Pens.Blue, dorduncuCember);

            e.Graphics.DrawLine(Pens.Blue, nokta5.X, nokta5.Y, nokta7.X, nokta7.Y);
            e.Graphics.DrawLine(Pens.Blue, nokta6.X, nokta6.Y, nokta8.X, nokta8.Y);

            e.Graphics.DrawEllipse(Pens.Yellow, merkez1);
            e.Graphics.DrawEllipse(Pens.Yellow, merkez2);
        }
    }
}
