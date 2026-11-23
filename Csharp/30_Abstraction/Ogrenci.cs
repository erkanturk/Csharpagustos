using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction
{
    internal class Ogrenci : Insan
    {
        public override long TC { get ; set; }
        public override string Ad { get ; set ; }
        public string Bolum { get; set; }

        public override void Create(long tc)
        {
            TC = tc;
            Console.WriteLine("Bölüm");
            Bolum = Console.ReadLine();
            Console.WriteLine("Ad");
            Ad = Console.ReadLine();
            Console.WriteLine("Soyad");
            Soyad = Console.ReadLine();
        }

        public override void Delete()
        {
            throw new NotImplementedException();
        }

        public override void List()
        {
            Console.WriteLine($"Tc:{TC} Ad:{Ad} Soyad:{Soyad} Bölüm:{Bolum}");
        }

        public override void Update()
        {
            throw new NotImplementedException();
        }
    }
}
