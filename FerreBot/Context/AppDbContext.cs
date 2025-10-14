using FerreBot.Models;
using Microsoft.EntityFrameworkCore;

namespace FerreBot.Context
{
    public class AppDbContext : DbContext
    {
        // Constructor que recibe opciones
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Aquí definimos las tablas de la BD
        public DbSet<Product> Products { get; set; }
    }
}

