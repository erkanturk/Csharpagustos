using Microsoft.EntityFrameworkCore;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Data
{
    public static class SeedAdmin
    {
        public static void Seed()
        {
            using var context = new DataContext();
            context.Database.Migrate();

            if (!context.Adminler.Any())
            {
                var admin = new Admin()
                {
                    KullaniciAdi = "admin",
                    Sifre="1453",
                    AdSoyad="Erkan Türk"
                };
                context.Adminler.Add(admin);
                context.SaveChanges();
            }


        }
    }
}
