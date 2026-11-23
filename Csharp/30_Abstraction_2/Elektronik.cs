using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction_2
{
    internal abstract class Elektronik
    {
        protected Elektronik()//sadece miras alınması durumunda çalışır
        {
            Console.WriteLine("Kalıtımla çalışan ctor");
        }
        public abstract double AlisFiyati { get; set; }
        public abstract double KarYuzdesi { get; set; }
        public abstract double FiyatHesapla();
    }
}
