using System;
using System.Collections.Generic;
using System.Text;

namespace _33_Generic_mimari
{
    //where koşul ifadesidir bu T type yapısını zorunlu olarak sınıf tipi alacağını int string vb tipler alamayacağını belirtir.
    internal interface IPersonel<T>where T: class
    {
        void Insert(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll();

    }
}
