using Biblioteca.Application.Interfaces;
using Biblioteca.Application.Services;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Enums;
using Moq;

namespace Biblioteca.Tests.Services
{
    public class PrestamoServiceTests
    {
        private readonly Mock<IPrestamoRepository> _prestamoRepositoryMock;
        private readonly PrestamoService _prestamoService;

        public PrestamoServiceTests()
        {
            _prestamoRepositoryMock = new Mock<IPrestamoRepository>();
            _prestamoService = new PrestamoService(
                _prestamoRepositoryMock.Object);
        }
        [Fact]
        public async Task CrearPrestamo_Afiliado_DebeCrearPrestamo()
        {
            // Arrange
            _prestamoRepositoryMock
                .Setup(r => r.GetCantidadPrestamosActivosPorUsuarioAsync(
                    It.IsAny<string>()))
                .ReturnsAsync(0);

            // Act
            var prestamo = await _prestamoService.CrearPrestamoAsync(
                "ISBN-123",
                "123456",
                (int)TipoUsuario.Afiliado);

            // Assert
            Assert.NotNull(prestamo);
            Assert.Equal(TipoUsuario.Afiliado, prestamo.TipoUsuario);
            Assert.True(prestamo.FechaMaximaDevolucion > DateTime.Today);
        }
        [Fact]
        public async Task CrearPrestamo_Invitado_ConPrestamoActivo_DebeLanzarError()
        {
            // Arrange
            _prestamoRepositoryMock
                .Setup(r => r.GetCantidadPrestamosActivosPorUsuarioAsync(
                    It.IsAny<string>()))
                .ReturnsAsync(1);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _prestamoService.CrearPrestamoAsync(
                    "ISBN-123",
                    "999999",
                    (int)TipoUsuario.Invitado));

            Assert.Equal(
                "El usuario ya tiene un libro prestado",
                exception.Message);
        }
        [Fact]
        public async Task CrearPrestamo_TipoUsuarioInvalido_DebeLanzarError()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _prestamoService.CrearPrestamoAsync(
                    "ISBN-123",
                    "123456",
                    99));
        }
        [Fact]
        public async Task CrearPrestamo_IdentificacionInvalida_DebeLanzarError()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _prestamoService.CrearPrestamoAsync(
                    "ISBN-123",
                    "12345678901", // más de 10
                    (int)TipoUsuario.Afiliado));
        }
        [Fact]
        public async Task ObtenerPrestamo_NoExiste_DebeLanzarError()
        {
            // Arrange
            _prestamoRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Prestamo?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _prestamoService.ObtenerPrestamoAsync(Guid.NewGuid()));

            Assert.Equal(
                "El préstamo no existe",
                exception.Message);
        }
    }
}