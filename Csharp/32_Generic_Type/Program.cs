namespace _32_Generic_Type
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Generic mimari
             * Aynı tasarımda farklı tiplerle çalışan yapılar için kullanılır
             * Kod tekrarını önler
             * Tip güvenliğini sağlar
             * LINQ yapısının temelini oluşturur
             * <T> parametresini kullanarak tip belirtiriz.
             */

            Urun<int> urun = new Urun<int>(10,20);
            Console.WriteLine(urun.Value+" "+urun.Value2);
            Urun<char> urun2 = new Urun<char>('A','B');
            Console.WriteLine(urun2.Value + " " + urun2.Value2);
            Urun<string> urun3 = new Urun<string>("Merhaba","Generic");
            Console.WriteLine(urun3.Value + " " + urun3.Value2);

            Test<double> test = new Test<double>();
            Test<string> test2 = new Test<string>();

           // test.NonGeneric = 123.45;
            test.GenericField = 123.45;
            test2.GenericField = "123.45";
        }
    }
}
