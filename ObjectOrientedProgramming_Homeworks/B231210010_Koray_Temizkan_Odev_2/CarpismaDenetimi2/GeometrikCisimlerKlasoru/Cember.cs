using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Cember : GeometrikCisimler
    {
        // Nokta sınıfından nesne oluşturularak x ve y'y erişim sağlanır . Yarıçap değer de atanır.
        private Nokta nokta;
        private int yaricap;

        public Nokta Nokta { get => nokta; set => nokta = value; }
        public int Yaricap { get => yaricap ; set => yaricap = value; }

        public Cember()
        {
            Nokta = new Nokta();
            Yaricap = 0;
        }

        public Cember(Nokta nokta, int yaricap)
        {
            Nokta = nokta;
            Yaricap = yaricap;
        }
    }
}
