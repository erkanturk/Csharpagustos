using Microsoft.EntityFrameworkCore;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACarApp.Data
{
    public class DataContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=204-HOCAPC1;Database=RentACarAppDb;uid=sa;pwd=1;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Araba>()
                 .HasOne(a => a.Marka)
                 .WithMany(m => m.Arabalar)
                 .HasForeignKey(a => a.MarkaId);
            modelBuilder.Entity<Kiralama>()
                .HasOne(k => k.Musteri)
                .WithMany(m => m.Kiralamalar)
                .HasForeignKey(k => k.MusteriId);
            modelBuilder.Entity<Kiralama>()
                .HasOne(k => k.Araba)
                .WithMany(a => a.Kiralamalar)
                .HasForeignKey(k => k.ArabaId);
            modelBuilder.Entity<Bildirim>()
                .HasOne(b => b.Kiralama)
                .WithMany()
                .HasForeignKey(b => b.KiralamaId);
        }
        public DbSet<Araba> Arabalar { get; set; }
        public DbSet<Marka> Markalar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Kiralama> Kiralamalar { get; set; }
        public DbSet<MusteriBilgileri> MusteriBilgileri { get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }
        public DbSet<Admin> Adminler { get; set; }
    }
}
