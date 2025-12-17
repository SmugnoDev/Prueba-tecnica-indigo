using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces
{
    public interface IPrestamoRepository
    {
        Task AddAsync(Prestamo prestamo);
        Task<Prestamo?> GetByIdAsync(Guid id);
        Task<int> GetCantidadPrestamosActivosPorUsuarioAsync(
            string identificacionUsuario);
    }
}
