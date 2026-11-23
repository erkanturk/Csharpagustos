using System;
using System.Collections.Generic;
using System.Text;

namespace _30_Abstraction
{
    internal abstract class Insan
    {
        public abstract long TC { get; set;  }
        public abstract string Ad {  get; set; }
        public string Soyad { get; set; }

        //gövdesiz methodlar
        public abstract void Create(long tc);//crud operation create read update delete 4 temel işlem
        public abstract void Update();
        public abstract void Delete();
        public abstract void List();
        public void Find(int id)
        {
            Console.WriteLine(id);
        }
    }
}
