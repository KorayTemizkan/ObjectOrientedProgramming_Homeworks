using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Nokta3D : Nokta
    {
        // Nokta sınıfından nesne oluşturularak kod kalabalığından kurtulunur , daha daha kolay erişim için de : Nokta ile miras alınmış 
        // x y ve z'ye property üzerinden değer ataması yapılarak daha güvenli bir atama sağlar. Kurucu fonksiyonlar ile
        // çizimlerde ve çarpışmalarda değer ataması yapılır.
        public Nokta nokta;

        private int z;
        public int Z { get => z; set => z = value; }

        public Nokta3D()
        {
            Z = 0;
        }

        public Nokta3D(int x, int y, int z)
        {
            Z = z;
        }
    }
}