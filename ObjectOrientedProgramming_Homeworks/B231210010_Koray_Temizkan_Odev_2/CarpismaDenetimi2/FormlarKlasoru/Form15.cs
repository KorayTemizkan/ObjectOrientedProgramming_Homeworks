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
    public partial class Form15 : Form
    {
        // Nokta ve Kure sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawEllipse
        // ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Nokta3D nokta1 = new Nokta3D();
        Kure kure1 = new Kure();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;

        Rectangle ucuncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form15()
        {
            InitializeComponent();
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            kure1.Nokta3D.X = 100;
            kure1.Nokta3D.Y = 100;
            kure1.Yaricap = 100;
            kure1.Nokta3D.Z = 0;

            birinciSekil = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y, 100, 100);
            ikinciSekil = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y+40, 100, 30);
            merkez1 = new Rectangle(kure1.Nokta3D.X + 50, kure1.Nokta3D.Y + 50, 4, 4);
        }

        private void Form15_MouseMove(object sender, MouseEventArgs e)
        {
            nokta1.X = e.X - 5;
            nokta1.Y = e.Y - 5;
            nokta1.Z = 0;

            ucuncuSekil = new Rectangle(nokta1.X, nokta1.Y, 10, 10);
            merkez2 = new Rectangle(e.X - 2, e.Y - 2, 5, 5);

            Carpismalar.NoktaKure(nokta1, kure1);
            Invalidate();
        }

        private void Form15_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, birinciSekil);
            e.Graphics.DrawEllipse(Pens.Red, ikinciSekil);
            e.Graphics.FillEllipse(Brushes.Blue, ucuncuSekil);

            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}
