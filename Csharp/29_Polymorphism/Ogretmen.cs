using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism
{
    internal class Ogretmen:Insan
    {
        public string Brans { get; set; }
        public int DersSayisi { get; set; }

        public override void Kaydet()
        {
            base.Kaydet();
            Console.WriteLine("Brans:");
            Brans = Console.ReadLine();
            Console.WriteLine("Ders Sayisi:");
            DersSayisi = int.Parse(Console.ReadLine());
            Console.WriteLine($"Ad: {Ad}, Soyad: {Soyad}, Yas: {Yas}, Brans: {Brans}, Ders Sayisi: {DersSayisi}");
        }
    }
}
