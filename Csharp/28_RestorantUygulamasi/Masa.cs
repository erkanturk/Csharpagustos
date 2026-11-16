using System;
using System.Collections.Generic;
using System.Text;

namespace _28_RestorantUygulamasi
{
    internal class Masa
    {
        public int Id { get; set; }
        public bool Dolu { get; set; }
        public List<Siparis> Siparisler { get; set; }
        public Masa()//constructor yapıcı method
        {
            Siparisler = new List<Siparis>();
            //Masa sınıfınından bir nesne oluşturulduğu zaman siparişler listesini oluşturacak 
        }
        public static Masa MasaDoldur(List<Masa> liste)
        {
            foreach (Masa masa in liste)
            {
                if (!masa.Dolu)
                {
                    masa.Dolu = true;
                    return masa;
                }
            }
            return null;
        }

        public static void DoluMasa(List<Masa> liste)
        {

            foreach (Masa masa in liste)
            {
                if (masa.Dolu)
                {
                    Console.WriteLine($"Dolu Masa Id:{masa.Id}");
                }
            }
        }

    }
}
