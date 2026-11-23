namespace _31_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Interface
             * Bir arayüzdür sınıf değildir
             * içerisinde gövdesiz methodlar tanımlanabilir
             * Property tanımı yapılabilir
             * .Net 8+ ile gövdeli methodlarda tanımlanabilir(default implementasyon)
             * Constructor tanımlanamaz
             * Instance nesne oluşturulamaz
             * Bir sınıf birden fazla interface yapısını implemente edebilir.
             * Interface isimleri I ile başlar (IRepostory ITasit IEnumarable IList) gibi 
             * Arayüzler soyut yapılardır inheritance edilmez implemente edilir
             * Daima arayüzler public olarak tanımlanırlar
             * 
             * Neden kullanılır
             * Büyük projelerde yol gösterici olurlar
             * Sınıfların hangi özellikleri barındırması gerektiğini belirtirler
             * Loose coupling (gevşek bağlantı) sağlarlar
             * Test edilebilirliği arttırr
             * Hata payını minimize eder
             * Yapıların soyutlandırılabilmesini sağlar.
             */

            ElektirikliAraba elektirikli = new ElektirikliAraba();
            //
        }
    }
    public abstract class Tasit//:IArac fakat abstract dahi olsa bir sınıf bir interface yapısını implemente edebilir.
    {
        public abstract string UretimYili { get; set; }
        public abstract string YakitTipi { get; set; }

    }
    public interface IArac //: Tasit interface bir sınıftan miras alamaz
    {
        //interface public olduğu için içerisinde bulunan öğeler otomatik public olur
        public string Marka { get; set; }
        string Model { get; set; }
        void Calistir();
        string Durdur();
    }
    public interface ISarjEdilebilir
    {
        int BataryaKapasitesi { get; set; }
        void SarjEt();
    }
    public interface IPilli : ISarjEdilebilir
    {
        int Mah { get; set; }
        void Doldur();
    }
    public class Araba : Tasit, IArac
    {
        public string Marka { get ; set ; }
        public string Model { get ; set ; }
        public override string UretimYili { get ; set ; }
        public override string YakitTipi { get ; set ; }

        public void Calistir()
        {
            Console.WriteLine("Araç çalıştı");
        }

        public string Durdur()
        {
            return "Araç durdu";
        }
    }
    public class ElektirikliAraba : Tasit, IArac, IPilli
    {
        public override string UretimYili { get ; set ; }
        public override string YakitTipi { get ; set ; }
        public string Marka { get ; set ; }
        public string Model { get ; set ; }
        public int Mah { get ; set ; }
        public int BataryaKapasitesi { get ; set ; }
        public bool TeslaEkran { get; set; }

        public void Calistir()
        {
            Console.WriteLine("Araç çalıştı");
        }

        public string Durdur()
        {
            return "Araç durdu";
        }

        public void Doldur()
        {
            Console.WriteLine("Şarj ediliyor");
        }

        public void SarjEt()
        {
            Console.WriteLine("Şarj istasyonu aranıyor");
        }
    }
    //public class ElektirikliTren : Tasit, IPilli, IArac
    //{

    //}
}
