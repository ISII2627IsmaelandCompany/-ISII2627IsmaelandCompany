
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.InscripcionDTOs;
using AppForSEII.UT;

public class CrearInscripcion_test : AppForSEII4SqliteUT
{
    public CrearInscripcion_test()
    {
        // Preparamos el usuario y las competiciones de prueba.
        var usuario = new ApplicationUser(
            "1",
            "Jose",
            "Garcia",
            "jose.garcia@uclm.es"
        )
        {
            DNI = "12345678A",
            Age = 25,
            PhoneNumber = "123456789",
            EmailConfirmed = true
        };

        var competicion = new Competicion(
            DateTime.Now,
            "Albacete",
            "Torneo de Voley",
            100,
            15m
        );

        var competicionSinPlazas = new Competicion(
            DateTime.Now,
            "Albacete",
            "Torneo de Voley",
            0,
            20m
        );

        // Guardamos el usuario y las competiciones en la base de datos.
        _context.Users.Add(usuario);
        _context.Competiciones.Add(competicion);
        _context.Competiciones.Add(competicionSinPlazas);
        _context.SaveChanges();
    }

    // Devuelve los casos de prueba para el método CrearInscripcion.
    public static IEnumerable<object[]> CasosTestPara_CrearInscripcion()
    {
        // Caso 1: no se seleccionan competiciones.
        var SinCompeticiones = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>()
        };

        // Caso 2: se selecciona dos veces la misma competición.
        var CompeticionDuplicada = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 1, ProblemasFisicos = "Ninguno" },
                new InscripcionItemDTO { IdCompeticion = 1, ProblemasFisicos = "Ninguno" }
            }
        };

        // Caso 3: se selecciona una competición inexistente.
        var CompeticionInexistente = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 999, ProblemasFisicos = "Ninguno" }
            }
        };

        // Caso 4: se selecciona una competición sin plazas disponibles.
        var CompeticionSinPlazas = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 2, ProblemasFisicos = "Ninguno" }
            }
        };
        // Caso 5: no se envía la lista de competiciones.
        var CompeticionesNull = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = null
        };
        var TodasLasInscripciones = new List<object[]>
        {
            new object[] { SinCompeticiones, "Debe seleccionar al menos una competición." },
            new object[] { CompeticionDuplicada, "No se puede seleccionar una misma competición varias veces." },
            new object[] { CompeticionInexistente, "Una o varias competiciones no existen." },
            new object[] { CompeticionSinPlazas, "No quedan plazas disponibles para la competición Torneo de Voley." },
            new object[] { CompeticionesNull, "Debe seleccionar al menos una competición." }
        };

        return TodasLasInscripciones;
    }

    [Theory]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    [MemberData(nameof(CasosTestPara_CrearInscripcion))]
    public async Task CrearInscripcion_CasosDeError(
        CrearInscripcionDTO crearInscripcionDTO,
        string errorEsperado)
    {
        // Arrange
        var mock = new Mock<ILogger<InscripcionesController>>();
        ILogger<InscripcionesController> logger = mock.Object;
        var controller = new InscripcionesController(_context, logger);

        // Act
        var result = await controller.CrearInscripcion(crearInscripcionDTO);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var detallesError = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
        var errorActual = detallesError.Errors.FirstOrDefault().Value.FirstOrDefault();

        Assert.StartsWith(errorEsperado, errorActual);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task CrearInscripcion_ClienteNoExiste_test()
    {
        // Arrange
        var crearInscripcionDTO = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "usuario.inexistente@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO
                {
                    IdCompeticion = 1,
                    ProblemasFisicos = "Ninguno"
                }
            }
        };

        var mock = new Mock<ILogger<InscripcionesController>>();
        ILogger<InscripcionesController> logger = mock.Object;
        var controller = new InscripcionesController(_context, logger);

        // Act
        var result = await controller.CrearInscripcion(crearInscripcionDTO);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task CrearInscripcion_InscripcionCorrecta_test()
    {
        // Arrange
        var crearInscripcionDTO = new CrearInscripcionDTO
        {
            NombreUsuarioCliente = "jose.garcia@uclm.es",
            MetodoPago = MetodoPago.Bizum,
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO
                {
                    IdCompeticion = 1,
                    ProblemasFisicos = "Ninguno"
                }
            }
        };

        var mock = new Mock<ILogger<InscripcionesController>>();
        ILogger<InscripcionesController> logger = mock.Object;
        var controller = new InscripcionesController(_context, logger);

        // Act
        var result = await controller.CrearInscripcion(crearInscripcionDTO);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);

        Assert.Equal(nameof(InscripcionesController.GetInscripcion), createdResult.ActionName);

        var inscripcionDetail = Assert.IsType<InscripcionDetailDTO>(createdResult.Value);

        // Creamos la competición esperada con sus seis propiedades.
        var competicionesEsperadas = new List<InscripcionItemDTO>
        {
            new InscripcionItemDTO(
                1,
                "Torneo de Voley",
                "Albacete",
                _context.Competiciones.First().Fecha,
                15m,
                "Ninguno"
            )
        };

        var inscripcionEsperada = new InscripcionDetailDTO(
            inscripcionDetail.Id,
            "Jose",
            "Garcia",
            "12345678A",
            "jose.garcia@uclm.es",
            "123456789",
            inscripcionDetail.FechaInscripcion,
            15m,
            MetodoPago.Bizum,
            competicionesEsperadas
        );

        Assert.Equal(inscripcionEsperada, inscripcionDetail);
    }
}
