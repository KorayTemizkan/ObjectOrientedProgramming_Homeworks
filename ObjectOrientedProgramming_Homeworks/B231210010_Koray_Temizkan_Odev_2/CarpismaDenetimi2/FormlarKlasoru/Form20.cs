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
    public partial class Form20 : Form
    {
        // Yuzey ve Kure sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillRectangle
        // ,DrawEllipse ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Yuzey yuzey1 = new Yuzey();
        Kure kure1 = new Kure();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;
        Rectangle ucuncuSekil;

        Rectangle merkez1;
        Rectangle merkez2;
        
        public Form20()
        {
            InitializeComponent();
        }

        private void Form20_Load(object sender, EventArgs e)
        {
            yuzey1.Nokta3D.X = 100;
            yuzey1.Nokta3D.Y = 100;
            yuzey1.Nokta3D.Z = 0;

            yuzey1.En = 200;
            yuzey1.Boy = 100;

            birinciSekil = new Rectangle(yuzey1.Nokta3D.X, yuzey1.Nokta3D.Y, 200, 100);
            merkez1 = new Rectangle(yuzey1.Nokta3D.X + 100, yuzey1.Nokta3D.Y + 50, 4, 4);
        }

        private void Form20_MouseMove(object sender, MouseEventArgs e)
        {
            kure1.Nokta3D.X = e.X - 50;
            kure1.Nokta3D.Y = e.Y - 50;
            kure1.Yaricap = 100;
            kure1.Nokta3D.Z = 0;

            ikinciSekil = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y, 100, 100);
            ucuncuSekil = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y + 40, 100, 30);
            merkez2 = new Rectangle((kure1.Nokta3D.X + 50), (kure1.Nokta3D.Y + 50), 4, 4);

            Carpismalar.YuzeyKure(yuzey1, kure1);
            Invalidate();
        }

        private void Form20_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinciSekil);
            e.Graphics.DrawEllipse(Pens.Blue, ikinciSekil);
            e.Graphics.DrawEllipse(Pens.Blue, ucuncuSekil);

            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}
