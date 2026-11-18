using System;
using System.Collections.Generic;
using System.Text;

namespace _29_Polymorphism
{
    internal class Insan
    {//init sadece constructor veya property initializer ile set edilebilir. readonly gibi davranır.
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int Yas { get; set; }

        public virtual void Kaydet()
        {
            Console.WriteLine("Ad:");
            Ad = Console.ReadLine();
            Console.WriteLine("Soyad:");
            Soyad = Console.ReadLine();
            Console.WriteLine("Yas:");
            Yas = int.Parse(Console.ReadLine());
          
        }
    }
}
