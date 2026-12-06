using AppForSEII.API.DTOs.MaterialDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaterialesController> _logger;

        public MaterialesController(ApplicationDbContext context, ILogger<MaterialesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Obtiene la lista de materiales para alquilar, filtrando por precio máximo y nombre del tipo de material
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<MaterialDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IList<MaterialDTO>>> GetMateriales(decimal? precioMax, string? tipoMaterial)
        {
            if (precioMax.HasValue && precioMax.Value < 0)
            {
                ModelState.AddModelError("precioMax", "El precio máximo no puede ser negativo.");
                _logger.LogError($"{DateTime.Now} Error: precioMax inválido ({precioMax}).");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            IList<MaterialDTO> listaMateriales = await _context.Materials
                .Where(m => (!precioMax.HasValue || m.Precio <= precioMax.Value) &&
                            (string.IsNullOrEmpty(tipoMaterial) || m.TipoMaterial.NombreTipoMaterial.Contains(tipoMaterial)))
                .OrderBy(m => m.Nombre)
                .Select(m => new MaterialDTO(
                    m.IdMaterial,
                    m.Nombre,
                    m.TipoMaterial.NombreTipoMaterial,
                    m.TipoDeporte.Nombre,
                    m.Precio,
                    m.Cantidad
                ))
                .ToListAsync();

            return Ok(listaMateriales);
        }
    }
}