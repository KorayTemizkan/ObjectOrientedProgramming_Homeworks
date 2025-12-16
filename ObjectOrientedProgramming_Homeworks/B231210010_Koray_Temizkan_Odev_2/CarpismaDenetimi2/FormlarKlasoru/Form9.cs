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
    public partial class Form9 : Form
    {
        // Nokta ve Dikdortgen sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillRectangle
        // ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Nokta nokta1 = new Nokta();
        Dikdortgen dikdortgen1 = new Dikdortgen();

        Rectangle birinci;
        Rectangle ikinci;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            dikdortgen1.Nokta.X = 100;
            dikdortgen1.Nokta.Y = 100;
            dikdortgen1.En = 200;
            dikdortgen1.Boy = 100;

            birinci = new Rectangle(dikdortgen1.Nokta.X, dikdortgen1.Nokta.Y, 200, 100);
            merkez1 = new Rectangle(dikdortgen1.Nokta.X + 100, dikdortgen1.Nokta.Y + 50, 4, 4);
        }

        private void Form9_MouseMove(object sender, MouseEventArgs e)
        {
            nokta1.X = e.X-5;
            nokta1.Y = e.Y-5;

            ikinci = new Rectangle(nokta1.X, nokta1.Y, 10, 10);
            merkez2 = new Rectangle(e.X-2, e.Y-2, 5, 5);

            Carpismalar.NoktaDikdortgen(nokta1, dikdortgen1);
            Invalidate();
        }

        private void Form9_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinci);
            e.Graphics.FillEllipse(Brushes.Blue, ikinci);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}
