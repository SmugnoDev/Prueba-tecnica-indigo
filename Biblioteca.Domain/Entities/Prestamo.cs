using Biblioteca.Domain.Enums;
namespace Biblioteca.Domain.Entities
{
    public class Prestamo
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string IdentificacionUsuario { get; set; } = string.Empty;
        public TipoUsuario TipoUsuario { get; set; }
        public DateTime FechaMaximaDevolucion { get; set; }
    }
}