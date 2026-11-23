using System;
using System.Collections.Generic;
using System.Text;

namespace _31_Interface_2
{
    internal class Kus : Canli, IUcanNesne, IYuzenNesne, IYuruyenNesne
    {
        public override void HareketEt()
        {
            Console.WriteLine("kuş uçuyor");
        }

        public void Uc()
        {
            Console.WriteLine("kuş uçuyor");
        }

        public void Yuru()
        {
            Console.WriteLine("kuş yürüyor");
        }

        public void Yuz()
        {
            Console.WriteLine("kuş yüzüyor");
        }
    }
}
