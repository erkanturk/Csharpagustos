namespace _32_Generic_Type_2_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChildClass child = new ChildClass();
            child.Deger = 'A';
            child.Value = "string";

            ChildClass2<bool> childClass2 = new ChildClass2<bool>();
            childClass2.Value = true;
            childClass2.Test = false;
            ChildClass2<double> childClass3 = new ChildClass2<double>();
            childClass3.Value = 123.45;
            childClass3.Test = 654.321;

            ChildClass3<DateTime> time = new ChildClass3<DateTime>();
            time.Value = 2022;
            time.Tester = DateTime.Now;

            Urun<int, string> urun = new Urun<int, string>();
            urun.Value = 123;
            urun.Val = "1123";
            Urun<char, bool> urun2 = new Urun<char, bool>();
            urun2.Value = 'A';
            urun2.Val = true;

        
        }
    }
    class BaseClass<T>
    {
        public T Value { get; set; } 
    }
    class ChildClass : BaseClass<string>
    {
        public char Deger { get; set; }
    }
    class ChildClass2<T> : BaseClass<T>
    {
        public T Test { get; set; }
    }
    class ChildClass3<T> : BaseClass<int>
    {
        public T Tester { get; set; }
    }
    class Urun<Erkan, Turk>//T Type manasında kullanılır
    {
        public Erkan Value { get; set; }
        public Turk Val { get; set; }

    }
}
