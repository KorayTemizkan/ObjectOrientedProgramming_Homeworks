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
using System.Drawing.Drawing2D;


namespace CarpismaDenetimi2.FormlarKlasoru
{
    public partial class Form6 : Form
    {
        // Küre sınıfından nesneler oluşturulur , koordinat ataması yapılır ve new Rectangle(,,,,) ve e.graphics.DrawEllipse
        // ile bir çember ve merkeze elips cisim nesnesi çizdirilir . Küre oluşturulmuş olur

        Kure kure1 = new Kure();
        Kure kure2 = new Kure();

        Rectangle dikdortgen1;
        Rectangle dikdortgen2;

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            kure1.Nokta3D.X = 100;
            kure1.Nokta3D.Y = 100;
            kure1.Yaricap = 100;

            kure2.Nokta3D.X = 100;
            kure2.Nokta3D.Y = 140;
            kure2.Yaricap = 100;

            dikdortgen1 = new Rectangle(kure1.Nokta3D.X, kure1.Nokta3D.Y, 100,100);
            dikdortgen2 = new Rectangle(kure2.Nokta3D.X, kure2.Nokta3D.Y, 100, 30);
        }

        private void Form6_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawEllipse(Pens.Red, dikdortgen1);
            e.Graphics.DrawEllipse(Pens.Red, dikdortgen2);
        }
    }
}
