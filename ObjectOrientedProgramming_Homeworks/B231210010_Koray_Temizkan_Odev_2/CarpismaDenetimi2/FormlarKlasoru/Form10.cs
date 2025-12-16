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
    public partial class Form10 : Form
    {
        // Dikdortgen ve Dikdortgen sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.FillRectangle
        // ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Dikdortgen dikdortgen1 = new Dikdortgen();
        Dikdortgen dikdortgen2 = new Dikdortgen();

        Rectangle birinci;
        Rectangle ikinci;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form10()
        {
            InitializeComponent();
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            dikdortgen1.Nokta.X = 100;
            dikdortgen1.Nokta.Y = 100;
            dikdortgen1.En = 200;
            dikdortgen1.Boy = 100;

            birinci = new Rectangle(dikdortgen1.Nokta.X, dikdortgen1.Nokta.Y,200,100);
            merkez1 = new Rectangle(dikdortgen1.Nokta.X+100, dikdortgen1.Nokta.Y+50, 4, 4);
        }

        private void Form10_MouseMove(object sender, MouseEventArgs e)
        {
            dikdortgen2.En = 200;
            dikdortgen2.Boy = 100;

            dikdortgen2.Nokta.X = e.X-100;
            dikdortgen2.Nokta.Y = e.Y-50;

            ikinci = new Rectangle(dikdortgen2.Nokta.X, dikdortgen2.Nokta.Y,200,100);
            merkez2 = new Rectangle(e.X,e.Y, 4, 4);

            Carpismalar.DikdortgenDikdortgen(dikdortgen1, dikdortgen2);
            Invalidate();
        }

        private void Form10_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinci);
            e.Graphics.FillRectangle(Brushes.Blue, ikinci);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}
