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
    public partial class Form18 : Form
    {
        // Dikdortgen ve Cember sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillEllipse
        // , DrawEllipse ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Dikdortgen dikdortgen1 = new Dikdortgen();
        Cember cember1 = new Cember();

        Rectangle birinciSekil;
        Rectangle ikinciSekil;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form18()
        {
            InitializeComponent();
        }

        private void Form18_Load(object sender, EventArgs e)
        {
            dikdortgen1.Nokta.X = 100;
            dikdortgen1.Nokta.Y = 100;
            dikdortgen1.En = 200;
            dikdortgen1.Boy = 100;

            birinciSekil = new Rectangle(dikdortgen1.Nokta.X, dikdortgen1.Nokta.Y, 200, 100);
            merkez1 = new Rectangle(dikdortgen1.Nokta.X + 100, dikdortgen1.Nokta.Y + 50, 4, 4);
        }

        private void Form18_MouseMove(object sender, MouseEventArgs e)
        {
            cember1.Nokta.X = e.X - 50;
            cember1.Nokta.Y = e.Y - 50;
            cember1.Yaricap = 100;

            ikinciSekil = new Rectangle(cember1.Nokta.X, cember1.Nokta.Y, 100, 100);
            merkez2 = new Rectangle((cember1.Nokta.X + 50), (cember1.Nokta.Y + 50), 4, 4);

            Carpismalar.DikdortgenCember(dikdortgen1, cember1);
            Invalidate();
        }

        private void Form18_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinciSekil);
            e.Graphics.DrawEllipse(Pens.Blue, ikinciSekil);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}