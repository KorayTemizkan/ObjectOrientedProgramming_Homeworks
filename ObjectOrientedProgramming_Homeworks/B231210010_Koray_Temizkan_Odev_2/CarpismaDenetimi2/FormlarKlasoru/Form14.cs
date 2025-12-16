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
    public partial class Form14 : Form
    {
        // Nokta ve Cember sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) , e.graphics.DrawEllipse
        // ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Nokta nokta1 = new Nokta();
        Cember cember1 = new Cember();

        Rectangle birinci;
        Rectangle ikinci;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form14()
        {
            InitializeComponent();
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            cember1.Nokta.X = 100;
            cember1.Nokta.Y = 100;
            cember1.Yaricap = 50;

            birinci = new Rectangle(cember1.Nokta.X, cember1.Nokta.Y, 100, 100);
            merkez1 = new Rectangle(cember1.Nokta.X + 50, cember1.Nokta.Y + 50, 4, 4);
        }

        private void Form14_MouseMove(object sender, MouseEventArgs e)
        {
            nokta1.X = e.X - 5;
            nokta1.Y = e.Y - 5;

            ikinci = new Rectangle(nokta1.X, nokta1.Y, 10, 10);
            merkez2 = new Rectangle(e.X - 2, e.Y - 2, 5, 5);

            Carpismalar.NoktaCember(nokta1, cember1);
            Invalidate();
        }

        private void Form14_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, birinci);
            e.Graphics.FillEllipse(Brushes.Blue, ikinci);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }
    }
}
