namespace _30_Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Abstract Nedir ?
             * Abstract class'lar oluşturulması istenen class'ların sadece base class olarak davranması
             * ve üzerinden bir instance(örneklem/nesneleme) oluşturulamamasını istediğimiz durumlarda kullanılır
             * C# da bu fonksiyonaliteyi sağlamak için abstract keywordü kullanmamız yeterlidir.
             * Abstract sınıflar içerisinde gövdesiz ve gövdeli methodlar tanımlayabiliriz.
             * bu (gövdesiz) methodlar base classtan miras alan  sınıflarda mutlaka gövdeleri doldurulmalıdır.
             * Abstract sınıflar alt sınıflara abstract olan yapıları kullanmaya zorlar
             * Bu işleme biz implementasyon deriz
             * Abstract olarak işaretlenen yapılar override edilebilir.
             * Sadece methodlar değil propertyler de abstract olark işaretlenir ve override edilir.
             * 
             * Abstract sınıf abstract sınıfa miras verebilir ve abstract olarak işaretlenmiş değerleri implemente etmez.
             * 
             */

            Ogrenci ogrenci = new Ogrenci();
            //Insan insan = new Insan();//Abstract sınıfın nesnesi alınmaz
            ogrenci.Create(12454777563);
            ogrenci.List();
        }
    }
}
