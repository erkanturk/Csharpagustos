using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RentACarApp.Models
{
    public class Kiralama:BaseEntity
    {
       
        public int MusteriId { get; set; }
        public int ArabaId { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public double ToplamTutar { get; set; }
        [ForeignKey("MusteriId")]
        public Musteri Musteri { get; set; }
        [ForeignKey("ArabaId")]
        public Araba Araba { get; set; }
        public ICollection<Bildirim> Bildirimler { get; set; } = new List<Bildirim>();
    }
}
