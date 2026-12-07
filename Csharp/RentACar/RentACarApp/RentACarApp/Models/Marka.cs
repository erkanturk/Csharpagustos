using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Models
{
    public class Marka:BaseEntity
    {
        public string Ad { get; set; }
        public ICollection<Araba> Arabalar { get; set; }
        public Marka()
        {
            Arabalar = new List<Araba>();
        }
    }
}
