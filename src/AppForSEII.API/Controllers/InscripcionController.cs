using AppForSEII.API.Data;
using AppForSEII.API.DTOs.InscripcionDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.EntityFrameworkCore;

using AppForSEII.API.Models;
namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]//ruta base del controlador
    [ApiController]
    public class InscripcionesController : ControllerBase//controlador para manejar las inscripciones a competiciones
    {
        private readonly ApplicationDbContext _context;//contexto de la base de datos para acceder a los datos de la aplicación
        private readonly ILogger<InscripcionesController> _logger;//log para registrar información y errores en el controlador

        public InscripcionesController(ApplicationDbContext context, ILogger<InscripcionesController> logger)//constructor del controlador
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]//acción para obtener las competiciones disponibles para la inscripción
        [Route("[action]")]//ruta de la acción
        [ProducesResponseType(typeof(IList<CompeticionForInscripcionDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]//tipos de respuesta que puede devolver la acción
        public async Task<ActionResult> GetCompeticionesForInscripcion(string? lugar, string? tipoDeporte)//acción para obtener las competiciones disponibles para la inscripción, con filtros opcionales por nombre, tipo de deporte y rango de fechas
        {

            var competiciones = await _context.Competiciones//obtiene las competiciones que cumplen con los criterios de filtro
                .Where(c =>
                (lugar == null || c.Lugar.Contains(lugar)) &&
                (tipoDeporte == null ||
                (c.TipoDeporte != null &&
                c.TipoDeporte.Nombre == tipoDeporte)) &&
                c.CompeticionInscripciones.Count < c.Plazas)
                .OrderBy(c => c.Nombre)
                .ThenBy(c => c.Precio)
                // Convertimos cada competición en su DTO para mostrarla al cliente.
                .Select(c => new CompeticionForInscripcionDTO(
                    c.Id,                       // Identificador de la competición
                    c.Nombre,                   // Nombre de la competición
                    c.Lugar,                    // Lugar de celebración
                    c.TipoDeporte != null ? c.TipoDeporte.Nombre : string.Empty,// Nombre del tipo de deporte
                    c.Fecha,                    // Fecha de celebración
                    c.Plazas,                   // Número total de plazas
                    c.Precio                    // Precio de inscripción
                ))
                .ToListAsync();//convierte la lista de competiciones a una lista de DTOs para la inscripción


            if (competiciones.Count == 0)//comprueba si no hay competiciones con plazas disponibles para la inscripción
            {
                ModelState.AddModelError(
                    "Plazas",
                    "No hay plazas disponibles para la competición");

                _logger.LogError(
                    $"{DateTime.Now} Error: No hay plazas disponibles para la competición");

                return BadRequest(new ValidationProblemDetails(ModelState));//devuelve un error 400 con los detalles del error si no hay plazas disponibles para la competición
            }

            return Ok(competiciones);//devuelve un código 200 con la lista de competiciones disponibles para la inscripción
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(InscripcionDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetInscripcion(int id)
        {
            var inscripcion = await _context.Inscripciones
                .Where(i => i.Id == id)
                .Select(i => new InscripcionDetailDTO(
                    i.Id,
                    i.Cliente.Name,
                    i.Cliente.Surname,
                    i.Cliente.DNI,
                    i.Cliente.Email,
                    i.Cliente.PhoneNumber,
                    i.FechaInscripcion,
                    i.PrecioTotal,
                    i.MetodoPago,
                    i.CompeticionInscripciones
                    // Obtenemos las competiciones incluidas en la inscripción
                    .Select(ci => new InscripcionItemDTO(
                        ci.CompeticionId,          // Identificador de la competición
                        ci.Competicion.Nombre,     // Nombre de la competición
                        ci.Competicion.Lugar,      // Lugar de celebración
                        ci.Competicion.Fecha,      // Fecha de celebración
                        ci.Competicion.Precio,     // Precio de la competición
                        ci.ProblemasFisicos        // Problemas físicos indicados por el cliente
                    ))
                    .ToList()
                    ))
                .FirstOrDefaultAsync();

            if (inscripcion == null)
            {
                _logger.LogError($"Error: Inscripcion with id {id} does not exist");
                return NotFound();
            }

            return Ok(inscripcion);
        }


        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(InscripcionDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CrearInscripcion(CrearInscripcionDTO crearInscripcionDTO)
        {
            // Comprobar que se ha seleccionado al menos una competición
            if (crearInscripcionDTO.CompeticionesSeleccionadas == null ||
                crearInscripcionDTO.CompeticionesSeleccionadas.Count == 0)
            {
                ModelState.AddModelError(
                    "CompeticionesSeleccionadas",
                    "Debe seleccionar al menos una competición.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Comprobar que se ha elegido un método de pago válido
            if (!Enum.IsDefined(typeof(MetodoPago), crearInscripcionDTO.MetodoPago))
            {
                ModelState.AddModelError(
                    "MetodoPago",
                    "Debe seleccionar un método de pago válido.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Comprobar que se han introducido los datos del pago
            if (string.IsNullOrWhiteSpace(crearInscripcionDTO.DatosPago))
            {
                ModelState.AddModelError(
                    "DatosPago",
                    "Debe introducir los datos necesarios para realizar el pago.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Comprobar que no se ha seleccionado la misma competición varias veces
            var idsCompeticiones = crearInscripcionDTO.CompeticionesSeleccionadas
                .Select(c => c.IdCompeticion)
                .ToList();

            if (idsCompeticiones.Distinct().Count() != idsCompeticiones.Count)
            {
                ModelState.AddModelError(
                    "CompeticionesSeleccionadas",
                    "No se puede seleccionar una misma competición varias veces.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Buscar al cliente por su nombre de usuario
            var cliente = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.UserName == crearInscripcionDTO.NombreUsuarioCliente);

            if (cliente == null)
            {
                _logger.LogError(
                    $"No existe el cliente {crearInscripcionDTO.NombreUsuarioCliente}");

                return BadRequest();
            }

            // Comprobar que los datos personales recibidos coinciden con el perfil del cliente
            if (cliente.Name != crearInscripcionDTO.Nombre ||
                cliente.Surname != crearInscripcionDTO.Apellidos ||
                cliente.DNI != crearInscripcionDTO.DNI ||
                !string.Equals(cliente.Email, crearInscripcionDTO.Email, StringComparison.OrdinalIgnoreCase) ||
                cliente.PhoneNumber != crearInscripcionDTO.Telefono)
            {
                ModelState.AddModelError(
                    "Cliente",
                    "Los datos personales no coinciden con el perfil del cliente.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Obtener las competiciones seleccionadas desde la base de datos
            var competiciones = await _context.Competiciones
                .Where(c => idsCompeticiones.Contains(c.Id))
                .ToListAsync();

            // Comprobar que existen todas las competiciones solicitadas
            if (competiciones.Count != idsCompeticiones.Count)
            {
                ModelState.AddModelError(
                    "CompeticionesSeleccionadas",
                    "Una o varias competiciones no existen.");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // Comprobar que todas las competiciones tienen plazas disponibles
            foreach (var competicion in competiciones)
            {
            if (!competicion.Nombre.EndsWith("Regional") && !competicion.Nombre.EndsWith("Local"))
                {
                    ModelState.AddModelError(
                        "CompeticionesSeleccionadas",
                        "Error: los tipos de competiciones indicados no se celebrarán temporalmente");
                    return BadRequest(new ValidationProblemDetails(ModelState));

                }

                var plazasOcupadas = await _context.Set<CompeticionInscripcion>()
                    .CountAsync(ci => ci.CompeticionId == competicion.Id);

                if (plazasOcupadas >= competicion.Plazas)
                {
                    ModelState.AddModelError(
                        "CompeticionesSeleccionadas",
                        $"No quedan plazas disponibles para la competición {competicion.Nombre}.");

                    return BadRequest(new ValidationProblemDetails(ModelState));
                }
            }

            // Calcular el precio total usando los precios almacenados en la base de datos
            decimal precioTotal = competiciones.Sum(c => c.Precio);

            // Crear la inscripción con los datos del cliente y del pago
            var inscripcion = new Inscripcion(
                cliente,
                crearInscripcionDTO.DatosPago,
                DateTime.Now,
                crearInscripcionDTO.MetodoPago,
                precioTotal
            );

            // Asociar cada competición a la inscripción
            foreach (var competicion in competiciones)
            {
                var competicionSeleccionada = crearInscripcionDTO.CompeticionesSeleccionadas
                    .First(c => c.IdCompeticion == competicion.Id);

                var relacion = new CompeticionInscripcion
                {
                    CompeticionId = competicion.Id,
                    Competicion = competicion,
                    Inscripcion = inscripcion,
                    ProblemasFisicos = competicionSeleccionada.ProblemasFisicos
                };

                inscripcion.CompeticionInscripciones.Add(relacion);
            }

            try
            {
                // Guardar la inscripción y sus competiciones en la base de datos
                _context.Inscripciones.Add(inscripcion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error al guardar la inscripción.");

                return Conflict();
            }

            // Preparar los datos de la inscripción creada
            var inscripcionDetail = new InscripcionDetailDTO(
                inscripcion.Id,
                cliente.Name,
                cliente.Surname,
                cliente.DNI,
                cliente.Email,
                cliente.PhoneNumber,
                inscripcion.FechaInscripcion,
                inscripcion.PrecioTotal,
                inscripcion.MetodoPago,
                inscripcion.CompeticionInscripciones
                    .Select(ci => new InscripcionItemDTO(
                        ci.CompeticionId,
                        ci.Competicion.Nombre,
                        ci.Competicion.Lugar,
                        ci.Competicion.Fecha,
                        ci.Competicion.Precio,
                        ci.ProblemasFisicos
                    ))
                    .ToList()
            );

            // Devolver la inscripción creada
            return CreatedAtAction(
                nameof(GetInscripcion),
                new { id = inscripcion.Id },
                inscripcionDetail
            );
        }


    }
}

