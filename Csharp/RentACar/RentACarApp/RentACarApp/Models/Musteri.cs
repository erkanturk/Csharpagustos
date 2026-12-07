using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Models
{
    public class Musteri:BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Password { get; set; }
        public double Bakiye { get; set; }
        public ICollection<Kiralama> Kiralamalar { get; set; }
        public Musteri()
        {
            Kiralamalar = new List<Kiralama>();
        }
    }
}
