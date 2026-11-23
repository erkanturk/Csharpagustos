using System;
using System.Collections.Generic;
using System.Text;

namespace _31_Interface_2
{
    internal class Balik : Canli, IYuzenNesne
    {
        public override void HareketEt()
        {
            Console.WriteLine("Balık hareket eder");
        }

        public void Yuz()
        {
            Console.WriteLine("Balık yüzer.");
        }
    }
}
