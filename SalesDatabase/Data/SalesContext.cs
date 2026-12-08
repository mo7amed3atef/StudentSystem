using Microsoft.EntityFrameworkCore;
using SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Data
{
    internal class SalesContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Store> Stores { get; set; }

        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.; initial catalog = SalesDatabase ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                        .Property(p => p.Name)
                        .HasMaxLength(50)
                        .IsUnicode(true);


            modelBuilder.Entity<Customer>()
                        .Property(c => c.Name)
                        .HasMaxLength(100)
                        .IsUnicode(true);

            modelBuilder.Entity<Customer>()
                        .Property(c => c.Email)
                        .HasMaxLength(80)
                        .IsUnicode(false);


            modelBuilder.Entity<Store>()
                        .Property(s => s.Name)
                        .HasMaxLength(80)
                        .IsUnicode(true);


            modelBuilder.Entity<Sale>()
                        .HasOne<Product>()
                        .WithMany()
                        .HasForeignKey(s => s.ProductId);

            modelBuilder.Entity<Sale>()
                        .HasOne<Customer>()
                        .WithMany()
                        .HasForeignKey(s => s.CustomerId);

            modelBuilder.Entity<Sale>()
                        .HasOne<Store>()
                        .WithMany()
                        .HasForeignKey(s => s.StoreId);

            modelBuilder.Entity<Product>()
                        .Property(p => p.Description)
                        .HasMaxLength(250)
                        .HasDefaultValue("No description");


            modelBuilder.Entity<Sale>()
                        .Property(s => s.Date)
                        .HasDefaultValueSql("GETDATE()");

        }
    }
}
