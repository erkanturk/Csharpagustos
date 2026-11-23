using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction_2
{
    internal class Buzdolabi : Elektirikli
    {
        public override int Watt { get ; set ; }
        public override double AlisFiyati { get  ; set  ; }
        public override double KarYuzdesi { get  ; set  ; }

        public override double FiyatHesapla()
        {
            return AlisFiyati * KarYuzdesi;
        }
        public Buzdolabi()
        {
            Console.WriteLine( "buzdolabı ctor");
        }
    }
}
