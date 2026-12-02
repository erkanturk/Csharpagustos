using _37_ManavOtomasyon.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _37_ManavOtomasyon.Data
{
    public class DataContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=204-HOCAPC1;Database=ManavDb;uid=sa;pwd=1;TrustServerCertificate=true");
        }
        public DbSet<Urun> Urunler =>Set<Urun>();   //lambda expression ile DbSet propertysi oluşturduk

        public DbSet<Satis> Satislar { get; set; }//aralarında fark yoktur. Bu şekilde de DbSet propertysi oluşturabiliriz
        public DbSet<Manav> Manavlar { get; set; }

    }
}
