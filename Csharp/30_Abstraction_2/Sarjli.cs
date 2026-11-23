using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction_2
{
    internal abstract class Sarjli:Elektronik
    {
        public abstract int Mah { get; set; }
        protected Sarjli(string test,string test2)
        {
            Console.WriteLine(test+" "+test2);
        }
    }
}
