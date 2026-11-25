using System;
using System.Collections.Generic;
using System.Text;

namespace _32_Generic_Type
{
    internal class Urun<T>
    {
        public T Value { get; set; }
        public T Value2 { get; set; }

        public Urun(T value ,T value2)
        {
            Value = value;
            Value2= value2;
        }
    }
}
