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
    // Kure - Dikdörtgen Prizma
    public partial class Form19 : Form
    {
        // Kure ve DikdortgenPrizma sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawRectangle
        // ,DrawEllipse DrawLİNE ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Kure kure1 = new Kure();
        DikdortgenPrizma dikdortgenPrizma1 = new DikdortgenPrizma();

        Nokta3D nokta1 = new Nokta3D();
        Nokta3D nokta2 = new Nokta3D();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;

        Rectangle birinciCember;
        Rectangle ikinciCember;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form19()
        {
            InitializeComponent();
        }

        private void Form19_Load(object sender, EventArgs e)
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

        private void Form19_MouseMove(object sender, MouseEventArgs e)
        {
            kure1.Nokta3D.X = e.X - 50;
            kure1.Nokta3D.Y = e.Y - 50;
            kure1.Nokta3D.Z = 0;

            birinciCember = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y, 100, 100);
            ikinciCember = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y + 40, 100, 30);
            merkez2 = new Rectangle((kure1.Nokta3D.X + 50), (kure1.Nokta3D.Y + 50), 4, 4);

            Carpismalar.KureDikdortgenPrizma(kure1, dikdortgenPrizma1);
            Invalidate();
        }

        private void Form19_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, birinciSekil);
            e.Graphics.DrawRectangle(Pens.Red, ikinciSekil);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y, nokta2.X, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y, nokta2.X + 50, nokta2.Y);
            e.Graphics.DrawLine(Pens.Red, nokta1.X + 50, nokta1.Y + 100, nokta2.X + 50, nokta2.Y + 100);
            e.Graphics.DrawLine(Pens.Red, nokta1.X, nokta1.Y + 100, nokta2.X, nokta2.Y + 100);

            e.Graphics.DrawEllipse(Pens.Red, birinciCember);
            e.Graphics.DrawEllipse(Pens.Red, ikinciCember);

            e.Graphics.DrawEllipse(Pens.Yellow, merkez1);
            e.Graphics.DrawEllipse(Pens.Yellow, merkez2);
        }
    }
}
