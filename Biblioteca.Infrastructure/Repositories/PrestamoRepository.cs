using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories
{
    public class PrestamoRepository(BibliotecaDbContext context) : IPrestamoRepository
    {
        private readonly BibliotecaDbContext _context = context;

        public async Task AddAsync(Prestamo prestamo)
        {
            await _context.Prestamos.AddAsync(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task<Prestamo?> GetByIdAsync(Guid id)
        {
            return await _context.Prestamos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> GetCantidadPrestamosActivosPorUsuarioAsync(string identificacionUsuario)
        {
            return await _context.Prestamos
                .CountAsync(p =>
                    p.IdentificacionUsuario == identificacionUsuario);
        }
    }
}
