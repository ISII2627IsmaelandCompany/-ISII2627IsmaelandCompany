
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
            "Torneo de Voley Local",
            100,
            15m
        );

        var competicionSinPlazas = new Competicion(
            DateTime.Now,
            "Albacete",
            "Torneo de Voley Regional",
            0,
            20m
        );
        var competicionErronea = new Competicion(
            DateTime.Now,
            "Albacete",
            "Torneo de Voley",
            100,
            15m
        );

        // Guardamos el usuario y las competiciones en la base de datos.
        _context.Users.Add(usuario);
        _context.Competiciones.Add(competicion);
        _context.Competiciones.Add(competicionSinPlazas);
        _context.Competiciones.Add(competicionErronea);
        _context.SaveChanges();
    }

    // Crea un DTO con los datos válidos del cliente para reutilizarlo.
    private static CrearInscripcionDTO CrearDTO(
        string nombreUsuario,
        IList<InscripcionItemDTO>? competiciones)
    {
        return new CrearInscripcionDTO
        {
            NombreUsuarioCliente = nombreUsuario,
            Nombre = "Jose",
            Apellidos = "Garcia",
            DNI = "12345678A",
            Email = "jose.garcia@uclm.es",
            Telefono = "123456789",
            MetodoPago = MetodoPago.Bizum,
            DatosPago = "123456789",
            CompeticionesSeleccionadas = competiciones!
        };
    }

    // Devuelve los casos de prueba para el método CrearInscripcion.
    public static IEnumerable<object[]> CasosTestPara_CrearInscripcion()
    {
        // Caso 1: no se seleccionan competiciones.
        var SinCompeticiones = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>()
        );

        // Caso 2: se selecciona dos veces la misma competición.
        var CompeticionDuplicada = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 1, ProblemasFisicos = "Ninguno" },
                new InscripcionItemDTO { IdCompeticion = 1, ProblemasFisicos = "Ninguno" }
            }
        );

        // Caso 3: se selecciona una competición inexistente.
        var CompeticionInexistente = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 999, ProblemasFisicos = "Ninguno" }
            }
        );

        // Caso 4: se selecciona una competición sin plazas disponibles.
        var CompeticionSinPlazas = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 2, ProblemasFisicos = "Ninguno" }
            }
        );

        // Caso 5: no se envía la lista de competiciones.
        var CompeticionesNull = CrearDTO(
            "jose.garcia@uclm.es",
            null
        );
        // Caso 6: se indica un método de pago no válido.
        var MetodoPagoInvalido = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
        new InscripcionItemDTO { IdCompeticion = 1 }
            }
        );
        MetodoPagoInvalido.MetodoPago = (MetodoPago)99;

        // Caso 7: no se introducen los datos necesarios para realizar el pago.
        var DatosPagoVacios = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
        new InscripcionItemDTO { IdCompeticion = 1 }
            }
        );
        DatosPagoVacios.DatosPago = "";

        // Caso 8: los datos personales no coinciden con el perfil del cliente.
        var DatosPersonalesIncorrectos = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
        new InscripcionItemDTO { IdCompeticion = 1 }
            }
        );
        DatosPersonalesIncorrectos.Nombre = "Pedro";

        var CompeticionErronea = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO { IdCompeticion = 3, ProblemasFisicos = "Ninguno" },
            }
        );

        var TodasLasInscripciones = new List<object[]>
{
    new object[] { SinCompeticiones, "Debe seleccionar al menos una competición." },
    new object[] { CompeticionDuplicada, "No se puede seleccionar una misma competición varias veces." },
    new object[] { CompeticionInexistente, "Una o varias competiciones no existen." },
    new object[] { CompeticionSinPlazas, "No quedan plazas disponibles para la competición Torneo de Voley Regional." },
    new object[] { CompeticionesNull, "Debe seleccionar al menos una competición." },
    new object[] { MetodoPagoInvalido, "Debe seleccionar un método de pago válido." },
    new object[] { DatosPagoVacios, "Debe introducir los datos necesarios para realizar el pago." },
    new object[] { DatosPersonalesIncorrectos, "Los datos personales no coinciden con el perfil del cliente." },
    new object[] { CompeticionErronea, "Error: los tipos de competiciones indicados no se celebrarán temporalmente" }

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
        var crearInscripcionDTO = CrearDTO(
            "usuario.inexistente@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO
                {
                    IdCompeticion = 1,
                    ProblemasFisicos = "Ninguno"
                }
            }
        );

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
        var crearInscripcionDTO = CrearDTO(
            "jose.garcia@uclm.es",
            new List<InscripcionItemDTO>
            {
                new InscripcionItemDTO
                {
                    IdCompeticion = 1,
                    ProblemasFisicos = "Ninguno"
                }
            }
        );

        var mock = new Mock<ILogger<InscripcionesController>>();
        ILogger<InscripcionesController> logger = mock.Object;
        var controller = new InscripcionesController(_context, logger);

        // Act
        var result = await controller.CrearInscripcion(crearInscripcionDTO);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);

        Assert.Equal(
            nameof(InscripcionesController.GetInscripcion),
            createdResult.ActionName
        );

        var inscripcionDetail = Assert.IsType<InscripcionDetailDTO>(createdResult.Value);

        // Creamos la competición esperada.
        var competicionesEsperadas = new List<InscripcionItemDTO>
        {
            new InscripcionItemDTO(
                1,
                "Torneo de Voley Local",
                "Albacete",
                _context.Competiciones.First(c => c.Id == 1).Fecha,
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

        // Comprobamos que los datos de pago también se han guardado.
        // Comprobamos que los datos de pago se han guardado.
        var inscripcionGuardada = _context.Inscripciones.First();

        Assert.Equal("123456789", inscripcionGuardada.DatosPago);

        // Comprobamos que se ha guardado la competición asociada.
        Assert.Single(inscripcionGuardada.CompeticionInscripciones);

        var relacionGuardada = inscripcionGuardada.CompeticionInscripciones.First();

        Assert.Equal(1, relacionGuardada.CompeticionId);
        Assert.Equal("Ninguno", relacionGuardada.ProblemasFisicos);
    }
}
