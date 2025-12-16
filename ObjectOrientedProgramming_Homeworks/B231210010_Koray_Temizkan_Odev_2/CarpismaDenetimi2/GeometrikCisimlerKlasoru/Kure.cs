using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Kure : GeometrikCisimler
    {
        // Nokta3d sınıfından nesne oluşturularak x ,y ve z'ye erişim sağlanır .

        private Nokta3D nokta3D;
        private int yaricap;

        public Nokta3D Nokta3D { get => nokta3D; set => nokta3D = value; }
        public int Yaricap { get => yaricap; set => yaricap = value; }

        public Kure()
        {
            Nokta3D = new Nokta3D();
            Yaricap = 0;
        }

        public Kure(Nokta3D nokta3D, int yaricap)
        {
            Nokta3D = nokta3D;
            Yaricap = yaricap;
        }
    }
}
