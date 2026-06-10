using ApiConciertos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiConciertos.Data
{
    public class ConciertosContext : DbContext
    {
        public ConciertosContext(DbContextOptions<ConciertosContext> options)
            : base(options)
        {
        }

        public DbSet<CategoriaEvento> Categorias { get; set; } = null!;
        public DbSet<Evento> Eventos { get; set; } = null!;
    }
}
