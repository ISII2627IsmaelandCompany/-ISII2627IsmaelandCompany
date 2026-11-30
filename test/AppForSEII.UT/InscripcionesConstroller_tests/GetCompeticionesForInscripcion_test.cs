using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.InscripcionDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppForSEII.UT.Inscripciones_Test
{
    public class GetCompeticionesForInscripcion_test : AppForSEII4SqliteUT
    {
        public GetCompeticionesForInscripcion_test()
        {
            // Arrange -> crear una competición
            var competicion = new Competicion(
                new DateTime(2026, 11, 10),
                "Albacete",
                "Carrera Popular",
                100,
                15m
            );
            // Modificamos la fecha de la competición para que sea posterior a la fecha actual
            competicion.Fecha = new DateTime(2026, 11, 10);

            _context.Add(competicion);
            _context.SaveChanges();
        }


        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetCompeticionesForInscripcion_OK_test()
        {
            // Arrange
            // Creamos un mock del logger.
            var mock = new Mock<ILogger<InscripcionesController>>();
            ILogger<InscripcionesController> logger = mock.Object;

            // Creamos el controlador.
            var controller = new InscripcionesController(_context, logger);

            // Creamos la competición esperada.
            // Como no hemos asignado un tipo de deporte, será una cadena vacía.
            var expectedCompeticion = new CompeticionForInscripcionDTO(
                1,
                "Carrera Popular",
                "Albacete",
                string.Empty,
                new DateTime(2026, 11, 10),
                100,
                15m
            );

            // Act
            // Obtenemos las competiciones sin aplicar ningún filtro.
            var result = await controller.GetCompeticionesForInscripcion(
                null,
                null
            );

            // Assert
            // Comprobamos que la respuesta sea 200 OK.
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Comprobamos que se devuelve una lista de DTOs.
            var competicionesActuales =
                Assert.IsType<List<CompeticionForInscripcionDTO>>(okResult.Value);

            // Comprobamos que solo se devuelve una competición.
            Assert.Single(competicionesActuales);

            // Comprobamos que sus datos coinciden con los esperados.
            Assert.Equal(expectedCompeticion, competicionesActuales[0]);
        }


        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetCompeticionesForInscripcion_BadRequest_test()
        {
            // Arrange
            var mock = new Mock<ILogger<InscripcionesController>>();
            ILogger<InscripcionesController> logger = mock.Object;

            var controller = new InscripcionesController(_context, logger);

            // Eliminamos la competición creada en el constructor.
            _context.Competiciones.RemoveRange(_context.Competiciones);
            _context.SaveChanges();

            // Act
            // Intentamos obtener competiciones cuando no existe ninguna.
            var result = await controller.GetCompeticionesForInscripcion(
                null,
                null
            );

            // Assert
            // Comprobamos que devuelve un error 400.
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // Comprobamos que el error es de tipo ValidationProblemDetails.
            var validationProblem =
                Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Comprobamos que el error indica que no hay plazas disponibles.
            Assert.Contains("Plazas", validationProblem.Errors.Keys);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetCompeticionesForInscripcion_NoPlazasDisponibles_test()
        {
            // Arrange
            var mock = new Mock<ILogger<InscripcionesController>>();
            ILogger<InscripcionesController> logger = mock.Object;

            // Creamos el controlador.
            var controller = new InscripcionesController(_context, logger);

            // Modificamos la competición para que no tenga plazas disponibles.
            var competicion = _context.Competiciones.First();
            competicion.Plazas = 0;
            _context.SaveChanges();

            // Act
            // Intentamos obtener competiciones sin plazas disponibles.
            var result = await controller.GetCompeticionesForInscripcion(
                null,
                null
            );

            // Assert
            // Comprobamos que devuelve un error 400.
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // Comprobamos que el error es de tipo ValidationProblemDetails.
            var validationProblem =
                Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Comprobamos que el error indica que no hay plazas disponibles.
            Assert.Contains("Plazas", validationProblem.Errors.Keys);
        }
    }
}