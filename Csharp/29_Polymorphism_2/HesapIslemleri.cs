using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism_2
{
    internal class HesapIslemleri
    {
        public virtual void ParaTransferi(int tutar)
        {
            const double komisyon = 0.05;
            Console.WriteLine($" {tutar - (tutar * komisyon)} havale yapıdı");
        }
    }
}
