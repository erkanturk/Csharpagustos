using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RentACarApp.Models
{
    public class Bildirim:BaseEntity
    {
        public int KiralamaId { get; set; }
        public BildirimTipi Tipi { get; set; }
        public DateTime TalepTarihi { get; set; } = DateTime.Now;
        public DateTime? YeniBitisTarihi { get; set; }//Allow Null veri tabanında boş bırakılabilir anlamına gelir.
                                                      //Eğer kullanıcı tarih uzatma talebinde bulunursa bu alan dolu olur.
                                                      //Eğer kullanıcı tarih kısaltma talebinde bulunursa bu alan boş olur.
        public BildirimDurumu Durumu { get; set; }
        [MaxLength(500)]
        public string? AdminNotu { get; set; }
        public DateTime DegerlendirmeTarihi { get; set; }
        public Kiralama Kiralama { get; set; } = null!;//null! ile bu alanın zorunlu olduğunu belirtiyoruz.
                                                       //Bu sayede Entity Framework Core, bu alanın boş
                                                       //olamayacağını anlar ve veri tabanında bu alan için
                                                       //NOT NULL kısıtlaması oluşturur.
                                                       //eğer null olursa throw exception fırlatır.
                                                       //Bu sayede uygulama çalışırken bu alanın boş olup olmadığını kontrol edebiliriz.
    }
    public enum BildirimDurumu
    {
        Beklemede=0,
        Onaylandi=1,
        Reddedildi=2
    }
    public enum BildirimTipi
    {
        TarihUzatma  = 0,
        TarihKisaltma = 1,
        KiralamaIptal = 2
    }
}
