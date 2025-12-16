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
    public partial class Form12 : Form
    {
        // Kure ve Kure sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve
        // ve DrawEllipse ile cisim nesnesleri çizdirilir. Ayrıca görsellik için merkez noktaları da çizdirilir.
        // MouseMove fonksiyonu ile anlık koordinat güncellemesi yapılarak şekil yeniden çizdirilir ve çarpışmalar klasörüne
        // nesnelerimiz çarpışma için gönderilir

        Kure kure1 = new Kure();
        Kure kure2 = new Kure();

        Rectangle birinciCember;
        Rectangle ikinciCember;

        Rectangle ucuncuCember;
        Rectangle dorduncuCember;

        Rectangle merkez1;
        Rectangle merkez2;

        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            kure1.Nokta3D.X = 100;
            kure1.Nokta3D.Y = 100;
            kure1.Nokta3D.Z = 0;
            kure1.Yaricap = 100;

            birinciCember = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y, 100,100);
            ikinciCember = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y+40, 100, 30);
            merkez1 = new Rectangle((kure1.Nokta3D.X+50),(kure1.Nokta3D.Y+50),4,4);
        }

        private void Form12_MouseMove(object sender, MouseEventArgs e)
        {
            kure2.Nokta3D.X = e.X - 50;
            kure2.Nokta3D.Y = e.Y - 50;
            kure2.Nokta3D.Z = 0;

            ucuncuCember = new Rectangle(kure2.Nokta3D.X, kure2.Nokta3D.Y, 100, 100);
            dorduncuCember = new Rectangle(kure2.Nokta3D.X, kure2.Nokta3D.Y+40, 100, 30);
            merkez2 = new Rectangle((kure2.Nokta3D.X + 50), (kure2.Nokta3D.Y + 50), 4, 4);
           
            Carpismalar.KureKure(kure1, kure2);
            Invalidate();
        }

        private void Form12_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, birinciCember);
            e.Graphics.DrawEllipse(Pens.Red, ikinciCember);

            e.Graphics.DrawEllipse(Pens.Blue, ucuncuCember);
            e.Graphics.DrawEllipse(Pens.Blue, dorduncuCember);

            e.Graphics.DrawEllipse(Pens.Yellow, merkez1);
            e.Graphics.DrawEllipse(Pens.Yellow, merkez2);
        }
    }
}
