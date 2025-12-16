using CarpismaDenetimi2.GeometrikCisimlerKlasoru;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarpismaDenetimi2.CarpismalarKlasoru
{
    public static class Carpismalar
    {
        // Her bir fonksiyon bir çarpışma çeşitini kontrol eder . Gelen nesnelerin koordinatları atılıdır , burada cisimden cisime değişmek üzere
        // genel olarak yatay ve dikey şartlar alınır . örneğin if else içerisinde çember çember çarpışmasında yarıçapları arasındaki mesafe
        // yarıçaplar toplamından küçükse MessageBox.Show() ile ekrana mesaj getirilir.

        public static bool CemberCember(Cember cember1, Cember cember2)
        {
            float anlikMesafe;
            float yaricaplarToplami;

            anlikMesafe = (float)Math.Sqrt(Math.Pow((cember1.Nokta.X - cember2.Nokta.X), 2) + Math.Pow((cember1.Nokta.Y - cember2.Nokta.Y), 2));
            yaricaplarToplami = cember1.Yaricap + cember2.Yaricap;

            if(yaricaplarToplami>anlikMesafe)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool KureKure(Kure kure1, Kure kure2)
        {
            float anlikMesafe;
            float yaricaplarToplami;

            anlikMesafe = (float)Math.Sqrt(Math.Pow((kure1.Nokta3D.X - kure2.Nokta3D.X), 2) + Math.Pow((kure1.Nokta3D.Y - kure2.Nokta3D.Y), 2) + Math.Pow((kure1.Nokta3D.Z - kure2.Nokta3D.Z),2));

            yaricaplarToplami = kure1.Yaricap + kure2.Yaricap;

            if (yaricaplarToplami > anlikMesafe)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool DikdortgenDikdortgen(Dikdortgen dikdortgen1, Dikdortgen dikdortgen2)
        {
            float dikdortgen1x;
            float dikdortgen1y;
            float dikdortgen2x;
            float dikdortgen2y;

            dikdortgen1x = dikdortgen1.Nokta.X + dikdortgen1.En / 2;
            dikdortgen1y = dikdortgen1.Nokta.Y + dikdortgen1.Boy / 2;

            dikdortgen2x = dikdortgen2.Nokta.X + dikdortgen2.En / 2;
            dikdortgen2y = dikdortgen2.Nokta.Y + dikdortgen2.Boy / 2;

            if (Math.Abs(dikdortgen1x - dikdortgen2x) < (dikdortgen1.En / 2 + dikdortgen2.En / 2) && Math.Abs(dikdortgen1y - dikdortgen2y) < (dikdortgen1.Boy / 2 + dikdortgen2.Boy / 2))
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }
        
        public static bool NoktaCember(Nokta nokta1,Cember cember1)
        {
            float anlikMesafe;
            
            anlikMesafe = (float)Math.Sqrt(Math.Pow(((cember1.Nokta.X+50)-nokta1.X),2) + Math.Pow(((cember1.Nokta.Y+50) - nokta1.Y),2));
            
            if(anlikMesafe<cember1.Yaricap)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool NoktaKure(Nokta3D nokta1,Kure kure1)
        {
            float anlikMesafe;

            anlikMesafe = (float)Math.Sqrt(Math.Pow(((kure1.Nokta3D.X+50) - nokta1.X), 2) + Math.Pow(((kure1.Nokta3D.Y+50) - nokta1.Y), 2) + Math.Pow((kure1.Nokta3D.Z - nokta1.Z), 2));

            if (anlikMesafe < kure1.Yaricap-50)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }


        
        public static bool NoktaSilindir(Nokta3D nokta5 , Silindir silindir1)
        {
            if (nokta5.X < (silindir1.Nokta3D.X + 100) && nokta5.X > silindir1.Nokta3D.X &&nokta5.Y > (silindir1.Nokta3D.Y) && nokta5.Y < (silindir1.Nokta3D.Y + 300))
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }
        

        public static bool NoktaDikdortgen(Nokta nokta1, Dikdortgen dikdortgen1)
        {
            float yataySart = dikdortgen1.Nokta.X + dikdortgen1.En;
            float duseySart = dikdortgen1.Nokta.Y + dikdortgen1.Boy;

            if (nokta1.X >= dikdortgen1.Nokta.X && nokta1.X <= yataySart && nokta1.Y >= dikdortgen1.Nokta.Y && nokta1.Y <= duseySart)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }


        public static bool DikdortgenCember(Dikdortgen dikdortgen1 , Cember cember1)
        {
            float yataySart = dikdortgen1.Nokta.X + dikdortgen1.En +50;
            float duseySart = dikdortgen1.Nokta.Y + dikdortgen1.Boy +50;

            if ((cember1.Nokta.X+50) >= dikdortgen1.Nokta.X-50 && (cember1.Nokta.X+50) <= yataySart && (cember1.Nokta.Y+50) >= dikdortgen1.Nokta.Y-50 && (cember1.Nokta.Y+50) <= duseySart)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool NoktaDikdortgenPrizma(Nokta3D nokta3,DikdortgenPrizma dikdortgenPrizma1)
        {
            float yataySart = dikdortgenPrizma1.Nokta.X + dikdortgenPrizma1.En;
            float duseySart = dikdortgenPrizma1.Nokta.Y + dikdortgenPrizma1.Boy;
            float derinlikSarti = dikdortgenPrizma1.Nokta.Z + dikdortgenPrizma1.Derinlik;

            if (nokta3.X >= dikdortgenPrizma1.Nokta.X && nokta3.X <= yataySart && nokta3.Y >= dikdortgenPrizma1.Nokta.Y && nokta3.Y <= duseySart && nokta3.Z >= dikdortgenPrizma1.Nokta.Z && nokta3.Z <= derinlikSarti)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else if (nokta3.X >= (dikdortgenPrizma1.Nokta.X + 70) && nokta3.X <= (yataySart + 70) && nokta3.Y >= (dikdortgenPrizma1.Nokta.Y - 50) && nokta3.Y <= (duseySart - 50) && nokta3.Z >= dikdortgenPrizma1.Nokta.Z && nokta3.Z <= derinlikSarti)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else if (nokta3.X >= (dikdortgenPrizma1.Nokta.X + 30) && nokta3.X <= (yataySart + 30) && nokta3.Y >= (dikdortgenPrizma1.Nokta.Y - 30) && nokta3.Y <= (duseySart - 30) && nokta3.Z >= dikdortgenPrizma1.Nokta.Z && nokta3.Z <= derinlikSarti)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool KureDikdortgenPrizma(Kure kure1, DikdortgenPrizma dikdortgenPrizma1)
        {
            float yataySart = dikdortgenPrizma1.Nokta.X + dikdortgenPrizma1.En;
            float duseySart = dikdortgenPrizma1.Nokta.Y + dikdortgenPrizma1.Boy;
            float derinlikSarti = dikdortgenPrizma1.Nokta.Z + dikdortgenPrizma1.Derinlik;

            if (kure1.Nokta3D.X + 50 >= dikdortgenPrizma1.Nokta.X-50 && kure1.Nokta3D.X+50 <= yataySart+50 && kure1.Nokta3D.Y+50 >= dikdortgenPrizma1.Nokta.Y-50&& kure1.Nokta3D.Y+50 <= duseySart+50 && kure1.Nokta3D.Z >= dikdortgenPrizma1.Nokta.Z && kure1.Nokta3D.Z <= derinlikSarti)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }
            
            if (kure1.Nokta3D.X -20  >= dikdortgenPrizma1.Nokta.X - 50 && kure1.Nokta3D.X -20<= yataySart + 50 && kure1.Nokta3D.Y + 20 >= dikdortgenPrizma1.Nokta.Y -105 && kure1.Nokta3D.Y + 20 <= duseySart - 10 && kure1.Nokta3D.Z >= dikdortgenPrizma1.Nokta.Z && kure1.Nokta3D.Z <= derinlikSarti)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool YuzeyKure(Yuzey yuzey1 , Kure kure1)
        {
            float yataySart = yuzey1.Nokta3D.X + yuzey1.En +50;
            float duseySart = yuzey1.Nokta3D.Y + yuzey1.Boy +50;

            if ((kure1.Nokta3D.X+50) >= (yuzey1.Nokta3D.X-50) && (kure1.Nokta3D.X+50) <= yataySart && (kure1.Nokta3D.Y + 50) >= yuzey1.Nokta3D.Y-50 && (kure1.Nokta3D.Y + 50) <= duseySart && kure1.Nokta3D.Z >= yuzey1.Nokta3D.Z && kure1.Nokta3D.Z <= yuzey1.Nokta3D.Z+50)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool YuzeySilindir(Yuzey yuzey1, Silindir silindir1)
        {
            float yataySart = yuzey1.Nokta3D.X + yuzey1.En + 50;
            float duseySart = yuzey1.Nokta3D.Y + yuzey1.Boy + 50;

            if ((silindir1.Nokta3D.X + 50) >= (yuzey1.Nokta3D.X - 50) && (silindir1.Nokta3D.X + 50) <= yataySart && (silindir1.Nokta3D.Y + 50) >= yuzey1.Nokta3D.Y - 300 && (silindir1.Nokta3D.Y + 50) <= duseySart && silindir1.Nokta3D.Z >= yuzey1.Nokta3D.Z && silindir1.Nokta3D.Z <= yuzey1.Nokta3D.Z + 50)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool YuzeyDikdortgenPrizma(Yuzey yuzey1, DikdortgenPrizma dikdortgenPrizma1)
        {
            float yataySart = yuzey1.Nokta3D.X + yuzey1.En + 50;
            float duseySart = yuzey1.Nokta3D.Y + yuzey1.Boy + 50;

            if ((dikdortgenPrizma1.Nokta.X -10) >= (yuzey1.Nokta3D.X - 50) && (dikdortgenPrizma1.Nokta.X -20) <= yataySart && (dikdortgenPrizma1.Nokta.Y + 80) >= yuzey1.Nokta3D.Y - 50 && (dikdortgenPrizma1.Nokta.Y +70) <= duseySart+20 && dikdortgenPrizma1.Nokta.Z >= yuzey1.Nokta3D.Z && dikdortgenPrizma1.Nokta.Z <= yuzey1.Nokta3D.Z + 50)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool KureSilindir(Kure kure1, Silindir silindir1)
        {
            if (kure1.Nokta3D.X < (silindir1.Nokta3D.X + 100) && (kure1.Nokta3D.X+100) > silindir1.Nokta3D.X && (kure1.Nokta3D.Y+100) > (silindir1.Nokta3D.Y) && kure1.Nokta3D.Y < (silindir1.Nokta3D.Y + 300))
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool SilindirSilindir(Silindir silindir1, Silindir silindir2)
        {
            if (silindir2.Nokta3D.X < (silindir1.Nokta3D.X + 100) && (silindir2.Nokta3D.X + 100) > silindir1.Nokta3D.X && (silindir2.Nokta3D.Y+400) > (silindir1.Nokta3D.Y) && silindir2.Nokta3D.Y < (silindir1.Nokta3D.Y + 300))
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }
        

        public static bool DikdortgenPrizmaDikdortgenPrizma(DikdortgenPrizma dikdortgenPrizma1, DikdortgenPrizma dikdortgenPrizma2)
        {
            if ((dikdortgenPrizma2.Nokta.X+50) > dikdortgenPrizma1.Nokta.X && dikdortgenPrizma2.Nokta.X < (dikdortgenPrizma1.Nokta.X+130) && dikdortgenPrizma2.Nokta.Y > dikdortgenPrizma1.Nokta.Y && dikdortgenPrizma2.Nokta.Y < (dikdortgenPrizma1.Nokta.Y+100) && dikdortgenPrizma2.Nokta.Z >= dikdortgenPrizma1.Nokta.Z)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else if (dikdortgenPrizma2.Nokta.X > dikdortgenPrizma1.Nokta.X && dikdortgenPrizma2.Nokta.X < (dikdortgenPrizma1.Nokta.X+190) && dikdortgenPrizma2.Nokta.Y > (dikdortgenPrizma1.Nokta.Y-200) && dikdortgenPrizma2.Nokta.Y < (dikdortgenPrizma1.Nokta.Y+30) && dikdortgenPrizma2.Nokta.Z >= dikdortgenPrizma1.Nokta.Z)
            {
                MessageBox.Show("Carpisma gerceklesti!");
                return true;
            }

            else
            {
                return false;
            }
        }
    }
}
