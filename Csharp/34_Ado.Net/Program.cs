using _34_Ado.Net.Data;
using _34_Ado.Net.Models;
using Microsoft.Data.SqlClient;

namespace _34_Ado.Net
{
    internal class Program
    {
        static void Main(string[] args)
        {

            DataContext context= new DataContext();
            Ogretmen ogretmen = new Ogretmen();

            SqlDataReader read = context.Listele();
            while (read.Read())
            {
                Console.WriteLine($"ID:{read[0].ToString()} Ad:{read[1].ToString()}" +
                    $"Soyad:{read[2].ToString()} Yaş:{read[3].ToString()} Branş:{read[4]}");
            }
            Console.WriteLine("Ad");
            ogretmen.Ad = Console.ReadLine();
            Console.WriteLine("Soyad");
            ogretmen.Soyad = Console.ReadLine();
            Console.WriteLine("Yaş");
            ogretmen.Yas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Branş");
            ogretmen.Brans = Console.ReadLine();
            Console.WriteLine("Güncellenecek ID");
            ogretmen.Id= Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(context.OgretmenEkle());
           // context.OgretmenEkle(ogretmen);

            context.Update(ogretmen);

            //SqlDataReader read = context.Listele();
            //while (read.Read())
            //{
            //    Console.WriteLine($"ID:{read[0].ToString()} Ad:{read[1].ToString()}" +
            //        $"Soyad:{read[2].ToString()} Yaş:{read[3].ToString()} Branş:{read[4]}");
            //}
            //Console.WriteLine("Silmek istediğin id");
            //int id = Convert.ToInt32(Console.ReadLine());
            //context.Delete(id);
            //SqlDataReader read = context.Listele();
            //while (read.Read())
            //{
            //    Console.WriteLine($" Ad:{read[1].ToString()}" +
            //        $" Branş:{read[0]}");
            //}
        }
    }
}
