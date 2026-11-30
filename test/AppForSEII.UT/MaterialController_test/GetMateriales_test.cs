using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.MaterialDTOs;

namespace AppForSEII.UT.MaterialesController_test
{
    public class GetMateriales_test : AppForSEII4SqliteUT
    {
        public GetMateriales_test()
        {
            var tiposDeporte = new List<TipoDeporte>()
            {
                new TipoDeporte("Baloncesto"), // posicion 0
                new TipoDeporte("Futbol"),     // posicion 1
                new TipoDeporte("Tenis")       // posicion 2
            };

            var tiposMaterial = new List<TipoMaterial>()
            {
                new TipoMaterial(1, "Balones"),      // id 1
                new TipoMaterial(2, "Raquetas"),     // id 2
                new TipoMaterial(3, "Protecciones")  // id 3
            };

            var materiales = new List<Material>()
            {
                new Material(10, 1, "Balon de baloncesto", 15.00m)
                    { TipoDeporte = tiposDeporte[0], TipoMaterial = tiposMaterial[0] },
                new Material(8, 2, "Balon de futbol", 12.00m)
                    { TipoDeporte = tiposDeporte[1], TipoMaterial = tiposMaterial[0] },
                new Material(5, 3, "Raqueta de tenis", 45.50m)
                    { TipoDeporte = tiposDeporte[2], TipoMaterial = tiposMaterial[1] },
                new Material(30, 4, "Pelota de tenis", 3.00m)
                    { TipoDeporte = tiposDeporte[2], TipoMaterial = tiposMaterial[0] },
                new Material(12, 5, "Espinillera", 8.00m)
                    { TipoDeporte = tiposDeporte[1], TipoMaterial = tiposMaterial[2] }
            };

            _context.AddRange(tiposDeporte);
            _context.AddRange(tiposMaterial);
            _context.AddRange(materiales);
            _context.SaveChanges();
        }

        // CASOS OK
        public static IEnumerable<object?[]> TestCasesFor_GetMateriales_OK()
        {
            var dtos = new List<MaterialDTO>()
            {
                new MaterialDTO(1, "Balon de baloncesto", "Balones", "Baloncesto", 15.00m, 10), // 0
                new MaterialDTO(2, "Balon de futbol", "Balones", "Futbol", 12.00m, 8),          // 1
                new MaterialDTO(3, "Raqueta de tenis", "Raquetas", "Tenis", 45.50m, 5),         // 2
                new MaterialDTO(4, "Pelota de tenis", "Balones", "Tenis", 3.00m, 30),           // 3
                new MaterialDTO(5, "Espinillera", "Protecciones", "Futbol", 8.00m, 12)          // 4
            };

            // Ordenados por Nombre:
            // Balon de baloncesto, Balon de futbol, Espinillera, Pelota de tenis, Raqueta de tenis
            var todos = new List<MaterialDTO>() { dtos[0], dtos[1], dtos[4], dtos[3], dtos[2] };

            // Orden de parametros: precioMax, tipoMaterial, lista esperada
            return new List<object?[]>
            {
                // 1 Sin filtros -> todos
                new object?[] { null, null, todos },

                // 2 TipoMaterial vacio -> todos
                new object?[] { null, "", todos },

                // 3 Solo por precioMax (12.00 incluye el limite: balon futbol, espinillera, pelota)
                new object?[] { 12.00m, null, new List<MaterialDTO>() { dtos[1], dtos[4], dtos[3] } },

                // 4 Solo por tipo de material ("Balones")
                new object?[] { null, "Balones", new List<MaterialDTO>() { dtos[0], dtos[1], dtos[3] } },

                // 5 Combinacion precioMax + tipoMaterial (Balon de futbol y Pelota de tenis)
                new object?[] { 12.00m, "Balones", new List<MaterialDTO>() { dtos[1], dtos[3] } },

                // 6 Sin coincidencias por tipoMaterial -> Ok con lista vacia
                new object?[] { null, "Redes", new List<MaterialDTO>() },

                // 7 Sin coincidencias por precio (ninguno cuesta 0) -> lista vacia
                new object?[] { 0m, null, new List<MaterialDTO>() }
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetMateriales_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetMateriales_OK_test(
            decimal? precioMax,
            string? tipoMaterial,
            IList<MaterialDTO> expectedMateriales)
        {
            var mock = new Mock<ILogger<MaterialesController>>();
            ILogger<MaterialesController> logger = mock.Object;
            var controller = new MaterialesController(_context, logger);

            var result = await controller.GetMateriales(precioMax, tipoMaterial);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var actuales = Assert.IsType<List<MaterialDTO>>(okResult.Value);

            Assert.Equal(expectedMateriales, actuales);
        }

        // CASOS BADREQUEST
        public static IEnumerable<object?[]> TestCasesFor_GetMateriales_BadRequest()
        {
            // Orden de parametros: precioMax, tipoMaterial, clave del error, mensaje esperado
            return new List<object?[]>
            {
                // precioMax negativo
                new object?[] { -0.01m, null,
                    "precioMax", "El precio máximo no puede ser negativo." },

                // precioMax negativo con tipoMaterial informado, la m es para que lo pille decimal
                new object?[] { -1m, "Balones",
                    "precioMax", "El precio máximo no puede ser negativo." }
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetMateriales_BadRequest))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetMateriales_BadRequest_test(
            decimal? precioMax,
            string? tipoMaterial,
            string claveEsperada,
            string mensajeEsperado)
        {
            var mock = new Mock<ILogger<MaterialesController>>();
            ILogger<MaterialesController> logger = mock.Object;
            var controller = new MaterialesController(_context, logger);

            var result = await controller.GetMateriales(precioMax, tipoMaterial);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            Assert.Single(problemDetails.Errors);
            Assert.Equal(claveEsperada, problemDetails.Errors.First().Key);
            Assert.Equal(mensajeEsperado, problemDetails.Errors.First().Value[0]);
        }
    }
}