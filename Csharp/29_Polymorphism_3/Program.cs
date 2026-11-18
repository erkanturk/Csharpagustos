namespace _29_Polymorphism_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Canli canli = new Balik();
            canli.HareketEt();
            Canli canli2 = new Kus();
            canli2.HareketEt();
            Canli canli3 = new Insan();
            canli3.HareketEt();
            Canli canli4 = new Yilan();
            canli4.HareketEt();
        }
    }
}
