using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuaforProjesi1
{
    internal class Randevu
    {
        public string KullaniciAdi {  get; set; }
        public string Cinsiyet {  get; set; }
        public DateTime Tarih {  get; set; }
        public string Saat {  get; set; }
        public string Mail { get; set; }
        public bool Sac {  get; set; }
        public bool SakalBiyik { get; set;}
        public bool Boyama { get; set; }
        public int ToplamTutar {  get; set; }
    }
}
