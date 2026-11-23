using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction_2
{
    internal abstract class Elektirikli:Elektronik
    {
        public double voltaj { get; set; }

        public abstract int Watt { get; set; }

        protected Elektirikli()
        {
            Console.WriteLine("Elektrikli sınıfı");
        }
    }
}
