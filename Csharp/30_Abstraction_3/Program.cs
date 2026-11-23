namespace _30_Abstraction_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UcanNesne ucanNesne = new Kus();
            ucanNesne.Uc();
            YuzenNesne yuzen = new Balik();
            
            yuzen.Yuz();
            Insan insan = new Insan();
            insan.Yuru();
        }
    }
}
