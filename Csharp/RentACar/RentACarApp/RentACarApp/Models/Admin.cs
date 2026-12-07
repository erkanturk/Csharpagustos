using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RentACarApp.Models
{
    public class Admin : BaseEntity
    {
        [Required]
        [MaxLength(50,ErrorMessage ="Kullanıcı adı en fazla 50 karakter olabilir.")]
        public required string KullaniciAdi { get; set; }
        [Required]
        [MinLength(6,ErrorMessage ="Şifre en az 6 karakter olabilir.")]
        public required string Sifre { get; set; }
        [Required]
        public required string AdSoyad { get; set; }
        public bool Aktif { get; set; } = true;

    }
}
