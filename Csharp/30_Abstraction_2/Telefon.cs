using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction_2
{
    internal class Telefon : Sarjli
    {
        public Telefon(int sayi,string x, string y) : base(x, y)
        {
            Console.WriteLine($"{sayi} {x} {y}");
        }

        public override int Mah { get; set; } 
        public override double AlisFiyati { get ; set ; }
        public override double KarYuzdesi { get ; set ; }
        
        public override double FiyatHesapla()
        {
           return AlisFiyati* KarYuzdesi;
        }
    }
}
