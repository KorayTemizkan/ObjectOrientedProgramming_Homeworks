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
    public partial class Form7 : Form
    {
        // Yuzey sınıfından nesne oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve e.graphics.FillRectangle
        // ile cisim nesnesi çizdirilir. Ayrıca görsellik için bir merkez noktası da çizdirilir

        Yuzey yuzey1 = new Yuzey();

        Rectangle birinciSekil;
        Rectangle merkez1;

        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
                yuzey1.Nokta3D.X = 100;
                yuzey1.Nokta3D.Y = 100;
                yuzey1.Nokta3D.Z = 0;

                yuzey1.En = 200;
                yuzey1.Boy = 100;

                birinciSekil = new Rectangle(yuzey1.Nokta3D.X, yuzey1.Nokta3D.Y, 200, 100);
                merkez1 = new Rectangle(yuzey1.Nokta3D.X + 100, yuzey1.Nokta3D.Y + 50, 4, 4);
        }

        private void Form7_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, birinciSekil);

            e.Graphics.FillEllipse(Brushes.Yellow, merkez1);
        }
    }
}
