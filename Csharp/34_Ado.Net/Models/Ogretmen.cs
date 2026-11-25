using System;
using System.Collections.Generic;
using System.Text;

namespace _34_Ado.Net.Models
{
    internal class Ogretmen
    {
        //öğretmen tarafı veritabanında benim tablom 
        //Propertyler ise sütunlarım
        public int Id { get; set; }
        public string Ad {  get; set; }
        public string Soyad { get; set; }
        public int Yas {  get; set; }
        public string Brans { get; set; }
    }
}
