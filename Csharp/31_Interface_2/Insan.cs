using System;
using System.Collections.Generic;
using System.Text;

namespace _31_Interface_2
{
    internal class Insan : Canli, IYuzenNesne, IYuruyenNesne
    {
        public override void HareketEt()
        {
            Console.WriteLine("Insan hareket ediyor");
        }

        public void Yuru()
        {
            Console.WriteLine("Insan yüzüyor");
        }

        public void Yuz()
        {
            Console.WriteLine("Insan Yüzer");
        }
    }
}
