using Biblioteca.Application.Interfaces;
using Biblioteca.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamoController : ControllerBase
    {
        private readonly IPrestamoService _prestamoService;

        public PrestamoController(IPrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPrestamo(
            [FromBody] PrestamoRequestDto request)
        {
            try
            {
                var prestamo = await _prestamoService.CrearPrestamoAsync(
                    request.Isbn,
                    request.IdentificacionUsuario,
                    request.TipoUsuario);

                return Ok(new PrestamoResponseDto
                {
                    Id = prestamo.Id,
                    FechaMaximaDevolucion = prestamo.FechaMaximaDevolucion
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPrestamo(Guid id)
        {
            try
            {
                var prestamo = await _prestamoService.ObtenerPrestamoAsync(id);

                return Ok(prestamo);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
