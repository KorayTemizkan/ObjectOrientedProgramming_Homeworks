using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Yuzey : GeometrikCisimler
    {
        // Nokta3D sınıfından nesne oluşturularak x ve y'y erişim sağlanır . En ve boy değerleri de atanır.

        private Nokta3D nokta3D;
        private int en;
        private int boy;

        public Nokta3D Nokta3D { get => nokta3D; set => nokta3D = value; }
        public int En { get => en; set => en = value; }
        public int Boy { get => boy; set => boy = value; }


        public Yuzey()
        {
            Nokta3D = new Nokta3D();
            En = 0;
            Boy = 1;
        }

        public Yuzey(Nokta3D nokta3D, int en, int boy)
        {
            Nokta3D = nokta3D;
            En = en;
            Boy = boy;
        }
    }
}
