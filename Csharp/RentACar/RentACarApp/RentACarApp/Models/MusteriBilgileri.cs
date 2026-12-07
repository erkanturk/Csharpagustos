using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Models
{
    public class MusteriBilgileri: BaseEntity
    {
        public string MusteriAdi { get; set; }
        public string KartNumarasi { get; set; }
        [Precision(18, 2)]
        public decimal Tutar { get; set; }
    }
}
