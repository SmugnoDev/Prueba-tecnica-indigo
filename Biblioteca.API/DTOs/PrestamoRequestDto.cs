namespace Biblioteca.API.DTOs
{
    public class PrestamoRequestDto
    {
        public string Isbn { get; set; } = string.Empty;
        public string IdentificacionUsuario { get; set; } = string.Empty;
        public int TipoUsuario { get; set; }
    }
}
