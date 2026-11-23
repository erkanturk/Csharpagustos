namespace _31_Interface_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Insan insan = new Insan();
            insan.Yuru();
            insan.Yuz();
            insan.HareketEt();

            Kus kus = new Kus();
            kus.Yuru();
            kus.Yuz();
            kus.HareketEt();
            kus.Uc();

            //IUcanNesne ucan = new Balik();
            //IYuzenNesne yuzen = new Kus();
            //yuzen.
            

        }
    }
}
