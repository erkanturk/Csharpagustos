using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace _37_ManavOtomasyon.Models;

public class Manav
{
    //Attribute Propertilere verilen özelliklerdir
    //bu propertynin veri tabanında hangi tipte olacağını belirler
    //veya gerekli validasyonları yapmamızı sağlar
    //Data Annotations kullanarak propertylerimize özellikler verebiliriz
    //key attribute vermesek de entity framework otomatik olarak Id veya
    //<class name>Id isimli propertyleri primary key olarak algılar
    //idler auto increment olur 1 den başlar 1 er 1 er artarak devam eder.
    //id ler unique alanlardı kullanıcı tarafından verilemez ve değiştirilemezler.
    [Key]//bu propertynin veri tabanında primary key olduğunu belirtir
    public int Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3,ErrorMessage = "Ad alanı 3-50 karakter arasında olmalıdır.")]
    public string Ad { get; set; }
    public string Kategori { get; set; }
    [Required]
    [Range(1, double.MaxValue, ErrorMessage = "Stok alanı 1 ve üzeri olmalıdır.")]
    public double Stok { get; set; }

}
