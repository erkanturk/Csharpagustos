namespace _29_Polymorphism_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Havale havale = new Havale();
            havale.ParaTransferi(1000);
            Eft eft = new Eft();
            eft.ParaTransferi(1000);
            Swift swift = new Swift();
            swift.ParaTransferi(1000);
        }
    }
}
