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
    public partial class Form11 : Form
    {
        // Cember ve Cember sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve
        // ve FillEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Cember cember1 = new Cember();
        Cember cember2 = new Cember();

        Rectangle birinciCember;
        Rectangle ikinciCember;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form11()
        {
            InitializeComponent();
        }

        private void Form11_Load(object sender, EventArgs e)
        {
            cember1.Nokta.X = 100;
            cember1.Nokta.Y = 100;
            cember1.Yaricap = 100;

            birinciCember = new Rectangle(cember1.Nokta.X, cember1.Nokta.Y, 100, 100);
            merkez1 = new Rectangle((cember1.Nokta.X + 50), (cember1.Nokta.Y + 50), 4, 4);
        }

        private void Form11_MouseMove(object sender, MouseEventArgs e)
        {
            cember2.Nokta.X = e.X - 50;
            cember2.Nokta.Y = e.Y - 50;

            ikinciCember = new Rectangle(cember2.Nokta.X, cember2.Nokta.Y, 100, 100);
            merkez2 = new Rectangle((cember2.Nokta.X+50), (cember2.Nokta.Y+50),4,4);

            Carpismalar.CemberCember(cember1, cember2);
            Invalidate();
        }

        private void Form11_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillEllipse(Brushes.Red, birinciCember);
            e.Graphics.FillEllipse(Brushes.Blue, ikinciCember);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
            e.Graphics.FillEllipse(Brushes.Yellow, merkez2);
        }

    }
}
