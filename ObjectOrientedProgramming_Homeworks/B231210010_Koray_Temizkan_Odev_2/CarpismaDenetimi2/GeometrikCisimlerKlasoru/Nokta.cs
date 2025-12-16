using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Nokta : GeometrikCisimler
    {
        // x ve y'ye property üzerinden değer ataması yapılarak daha güvenli bir atama sağlar. Kurucu fonksiyonlar ile
        // çizimlerde ve çarpışmalarda değer ataması yapılır.

        private int x;
        private int y;

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }

        public Nokta()
        {
            X = 0;
            Y = 0;
        }

        public Nokta(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}