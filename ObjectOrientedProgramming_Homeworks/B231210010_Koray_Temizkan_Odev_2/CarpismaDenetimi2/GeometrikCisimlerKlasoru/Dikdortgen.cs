using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Dikdortgen : GeometrikCisimler
    {
        // Nokta sınıfından nesne oluşturularak x ve y'y erişim sağlanır . en ve boy değerleri de atanır.
        private Nokta nokta;
        private int en;
        private int boy;

        public Nokta Nokta { get => nokta; set => nokta = value; }
        public int En { get => en; set => en = value; }
        public int Boy { get => boy; set => boy = value; }

        public Dikdortgen()
        {
            Nokta = new Nokta();
            En = 0;
            Boy = 0;
        }

        public Dikdortgen(Nokta nokta, int en, int boy)
        {
            Nokta = nokta;
            En = en;
            Boy = boy;
        }
    }
}
