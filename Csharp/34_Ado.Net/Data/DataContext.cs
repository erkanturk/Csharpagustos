using _34_Ado.Net.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace _34_Ado.Net.Data
{
    //managementnuget kısmında  Microsoft.Data.SqlClient paketi indirmemiz gerekiyor.
    //tools nuget packet tarafından managementnuget yapısına tıklayıp projeyi seçip Microsoft.Data.SqlClient paketi kuruyoruz
    internal class DataContext
    {
        private readonly SqlConnection _con;

        public DataContext()
        {
            _con = new SqlConnection(@"Server=204-HOCAPC1;Database=OkulDb;uid=sa;pwd=1;TrustServerCertificate=true");
        }

        public int OgretmenEkle()
        {
           
            var eks = 0;
            try
            {
                const string query = $"insert into Ogretmen Values('Erkan','Türk','32','Yazılım')";
                using var command = new SqlCommand(query, _con);
                _con.Open();
                eks = command.ExecuteNonQuery();//Create Update Delete
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Hata:{ex.Message}");
            }
            finally
            {
                _con.Close();
            }
            return eks;
        }
        public void OgretmenEkle(Ogretmen ogretmen)
        {
            SqlCommand cmd = new SqlCommand($"Insert into Ogretmen (Ad,Soyad,Yas,Brans)" +
                $"values('{ogretmen.Ad}','{ogretmen.Soyad}','{ogretmen.Yas}','{ogretmen.Brans}')",_con);
            _con.Open();
            cmd.ExecuteNonQuery();
            _con.Close();
        }
        public SqlDataReader Listele()
        {
            _con.Close();
            using var cmd = new SqlCommand("Select * from Ogretmen", _con);
            _con.Open();
            SqlDataReader reader= cmd.ExecuteReader();
            return reader;
        }
        public void Delete(int id)
        {
            _con.Close();
            SqlCommand cmd = new SqlCommand();
            if (id==null)
            {
                Console.WriteLine("Bir Id parametresi girin");
                return;
            }
            else
            {
                cmd = new SqlCommand($"Delete from ogretmen where Id='{id}'", _con);
            }
            _con.Open();
            cmd.ExecuteNonQuery();
        }
        public void Update(Ogretmen ogretmen)
        {
            _con.Close();
            const string query = $"Update Ogretmen set Ad=@Ad,Soyad=@Soyad,Yas=@Yas,Brans=@Brans where Id=@Id";
            using var cmd = new SqlCommand(query, _con);

            cmd.Parameters.AddWithValue("@Ad",ogretmen.Ad);
            cmd.Parameters.AddWithValue("@Soyad", ogretmen.Soyad);
            cmd.Parameters.AddWithValue("@Yas", ogretmen.Yas);
            cmd.Parameters.AddWithValue("@Brans", ogretmen.Brans);
            cmd.Parameters.AddWithValue("@Id", ogretmen.Id);
           
            _con.Open();
           
            cmd.ExecuteNonQuery();

             

        }
    }
}
