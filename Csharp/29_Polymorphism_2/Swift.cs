using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism_2
{
    internal class Swift: HesapIslemleri
    {
        public override void ParaTransferi(int tutar)
        {
            const double komisyon = 0.15;
            Console.WriteLine($" {tutar - (tutar * komisyon)} swift yapıdı");
        }
    
    }
}
