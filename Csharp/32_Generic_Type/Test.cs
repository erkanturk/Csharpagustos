using System;
using System.Collections.Generic;
using System.Text;

namespace _32_Generic_Type
{
    /* <T> Type yapısı ile herhangi bir tip alınabilir
     * Kullanım şekli
     * 
     * Test sınıfına verilen <T> aslında burada bir veri tipi kullanacağını fakat bu veri tipinin 
     * Tanımlanırken ne olacağını  daha belirtmemiş olduğunu belirtiyor
     * T değeri int string double hatta class değeri bile olabilir.
     */
    internal class Test<T>
    {
        public int NonGeneric { get; set; }
        public T GenericField { get; set; }
    }
}
