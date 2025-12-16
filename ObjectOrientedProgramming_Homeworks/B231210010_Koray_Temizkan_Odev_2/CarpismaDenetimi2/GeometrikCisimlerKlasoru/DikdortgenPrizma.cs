using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class DikdortgenPrizma : GeometrikCisimler
    {
        // Nokta3d sınıfından nesne oluşturularak x ,y ve z'ye erişim sağlanır . en , boy ve derinlik değerleri de atanır

        private Nokta3D nokta;
        private int en;
        private int boy;
        private int derinlik;

        public Nokta3D Nokta { get => nokta; set => nokta = value; }
        public int En { get => en; set => en = value; }
        public int Boy { get => boy; set => boy = value; }
        public int Derinlik { get => derinlik; set => derinlik = value; }


        public DikdortgenPrizma()
        {
            Nokta = new Nokta3D();
            En = 0;
            Boy = 0;
            Derinlik = 0;
        }

        public DikdortgenPrizma(Nokta3D nokta, int en, int boy,int derinlik)
        {
            Nokta = nokta;
            En = en;
            Boy = boy;
            Derinlik = derinlik;
        }
    }
}
