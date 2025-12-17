using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Enums;

namespace Biblioteca.Application.Services
{
    public class PrestamoService(IPrestamoRepository prestamoRepository) : IPrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository = prestamoRepository;

        public async Task<Prestamo> CrearPrestamoAsync(string isbn,string identificacionUsuario,int tipoUsuario)
        {
            ValidarEntrada(isbn, identificacionUsuario, tipoUsuario);

            var tipo = (TipoUsuario)tipoUsuario;

            if (tipo == TipoUsuario.Invitado)
            {
                var cantidad = await _prestamoRepository
                    .GetCantidadPrestamosActivosPorUsuarioAsync(
                        identificacionUsuario);

                if (cantidad > 0)
                {
                    throw new InvalidOperationException(
                        "El usuario ya tiene un libro prestado");
                }
            }

            var fechaMaximaDevolucion = CalcularFechaDevolucion(tipo);

            var prestamo = new Prestamo
            {
                Id = Guid.NewGuid(),
                Isbn = isbn,
                IdentificacionUsuario = identificacionUsuario,
                TipoUsuario = tipo,
                FechaMaximaDevolucion = fechaMaximaDevolucion
            };

            await _prestamoRepository.AddAsync(prestamo);

            return prestamo;
        }

        public async Task<Prestamo> ObtenerPrestamoAsync(Guid id)
        {
            var prestamo = await _prestamoRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException(
                    "El préstamo no existe");
            return prestamo;
        }

        private static void ValidarEntrada(string isbn, string identificacionUsuario, int tipoUsuario)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN inválido");

            if (string.IsNullOrWhiteSpace(identificacionUsuario)
                || identificacionUsuario.Length > 10)
                throw new ArgumentException(
                    "Identificación de usuario inválida");

            if (!Enum.IsDefined(typeof(TipoUsuario), tipoUsuario))
                throw new ArgumentException("Tipo de usuario inválido");
        }

        private static DateTime CalcularFechaDevolucion(TipoUsuario tipoUsuario)
        {
            var diasHabiles = tipoUsuario switch
            {
                TipoUsuario.Afiliado => 10,
                TipoUsuario.Empleado => 8,
                TipoUsuario.Invitado => 7,
                _ => throw new ArgumentOutOfRangeException()
            };

            var fecha = DateTime.Today;

            while (diasHabiles > 0)
            {
                fecha = fecha.AddDays(1);

                if (fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday)
                {
                    diasHabiles--;
                }
            }

            return fecha;
        }
    }
}