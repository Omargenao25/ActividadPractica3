using ActividadPractica3.Models;
using System.Collections.Generic;

namespace ActividadPractica3.Data
{
    public class AplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
    }
}
