using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurante.Datos.Entidades;
namespace Restaurante.Datos
{
    public class RestauranteDbContext:DbContext
    {

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
     @"Server=.\SQLEXPRESS;Database=RestauranteSemana5;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
