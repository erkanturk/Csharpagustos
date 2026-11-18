using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism_2
{
    internal class Eft:HesapIslemleri
    {
        public override void ParaTransferi(int tutar)
        {
            const double komisyon = 0.10;
            Console.WriteLine($" {tutar - (tutar * komisyon)} eft yapıdı");
        }
    }
}
