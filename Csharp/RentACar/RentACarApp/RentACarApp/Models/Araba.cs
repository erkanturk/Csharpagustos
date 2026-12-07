using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Models
{
    public class Araba : BaseEntity
    {
        public int MarkaId { get; set; }//Yabancı anahtar ilişkisi için MarkaId özelliği
        public string Model { get; set; }
        public string Plaka { get; set; }
        public int Yil { get; set; }
        public double SaatlikUcret { get; set; }
        public bool Aktif { get; set; } 
        public  Marka Marka { get; set; }//Foreign Key ilişkisi için Marka sınıfına referans Navigation property
        public ICollection<Kiralama> Kiralamalar { get; set; }
        public Araba()
        {
            Kiralamalar=new List<Kiralama>();
        }
    }
}
