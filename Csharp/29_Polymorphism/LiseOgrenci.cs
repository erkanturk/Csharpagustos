using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism
{
    internal class LiseOgrenci:Ogrenci
    {
        public override void Kaydet()
        {
            Ad = "Erkan";
            Soyad = "Türk";
            Yas = 32;
            Numara = 1907;

            Console.WriteLine($"Ad: {Ad}, Soyad: {Soyad}, Yas: {Yas}, Numara: {Numara}");
        }
    }
}
