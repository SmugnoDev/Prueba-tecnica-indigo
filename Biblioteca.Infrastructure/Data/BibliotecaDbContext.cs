using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Data
{
    public class BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : DbContext(options)
    {
        public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    }
}
