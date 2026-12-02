using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _37_ManavOtomasyon.Models
{
    public class Urun
    {
        [Key]//bu propertynin veri tabanında primary key olduğunu belirtir
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Ad alanı 3-50 karakter arasında olmalıdır.")]
        public string Ad { get; set; }
        public string Kategori { get; set; }
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Stok alanı 1 ve üzeri olmalıdır.")]
        public double Stok { get; set; }
    }
}
