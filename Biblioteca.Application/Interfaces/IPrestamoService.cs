using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces
{
    public interface IPrestamoService
    {
        Task<Prestamo> CrearPrestamoAsync(
            string isbn,
            string identificacionUsuario,
            int tipoUsuario); // Recibimos tipoUsuario como int porque viene del request HTTP.
        Task<Prestamo> ObtenerPrestamoAsync(Guid id);
    }
}
