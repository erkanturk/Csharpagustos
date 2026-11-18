using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism
{
    internal class Ogrenci:Insan
    {
        public int Numara { get; set; }
        public int Vize { get; set; }
        public int Final { get; set; }
        public void NotGir()
        {
            Console.WriteLine("Vize:");
            Vize = int.Parse(Console.ReadLine());
            Console.WriteLine("Final:");
            Final = int.Parse(Console.ReadLine());
        }
        public override void Kaydet()//ezme işlemi
        {
            base.Kaydet();//Ana sınıftaki değerleri al ve üstüne kendi sınıfındaki değerleri ekle.
            Console.WriteLine("Numara");
            Numara = int.Parse(Console.ReadLine());
            Console.WriteLine($"Ad: {Ad}, Soyad: {Soyad}, Yas: {Yas}, Numara: {Numara}");
        }
    }
}
