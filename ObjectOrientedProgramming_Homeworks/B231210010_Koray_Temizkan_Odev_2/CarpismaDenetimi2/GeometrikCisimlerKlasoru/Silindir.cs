using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarpismaDenetimi2.GeometrikCisimlerKlasoru
{
    public class Silindir : GeometrikCisimler
    {
        // Nokta3D sınıfından nesne oluşturularak x ,y ve z'Ye erişim sağlanır . Yarıçap ve yükseklik de atanır

        private Nokta3D nokta3D;
        private int yaricap;
        private int yukseklik;

        public Nokta3D Nokta3D { get => nokta3D; set => nokta3D = value; }
        public int Yaricap { get => yaricap; set => yaricap = value; }
        public int Yukseklik { get => yukseklik; set => yukseklik = value; }


        public Silindir()
        {
            Nokta3D = new Nokta3D();
            Yaricap = 0;
            Yukseklik = 0;
        }

        public Silindir(Nokta3D nokta3D, int yaricap,int yukseklik)
        {
            Nokta3D = nokta3D;
            Yaricap = yaricap;
            Yukseklik = yukseklik;
        }
    }
}
