using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.AlquilarMaterial
{
    public class UCAlquilarMaterial_UIT : UC_UIT
    {
        // Datos reales actuales en la BD (dbo.Materials)
        private const int materialId1 = 1;
        private const string materialNombre1 = "Balon de baloncesto";
        private const string materialTipo1 = "Balones";
        private const string materialPrecio1 = "3,00 €";
        private const string materialStock1 = "10";

        private const int materialId2 = 2;
        private const string materialNombre2 = "Balon de futbol";
        private const string materialTipo2 = "Balones";
        private const string materialPrecio2 = "4,00 €";
        private const string materialStock2 = "12";

        private const int materialId3 = 3;
        private const string materialNombre3 = "Raqueta de tenis";
        private const string materialTipo3 = "Raquetas";
        private const string materialPrecio3 = "5,00 €";
        private const string materialStock3 = "8";

        private ListarMaterialesParaAlquilar_PO listMateriales;
        private DetallesMaterialAlquilado_PO detallesAlquiler;

        public UCAlquilarMaterial_UIT(ITestOutputHelper output) : base(output)
        {
            listMateriales = new ListarMaterialesParaAlquilar_PO(_driver, _output);
            detallesAlquiler = new DetallesMaterialAlquilado_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            // Usuario con rol Customer en SeedData.cs
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void EsperarAutenticacionCliente()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);
        }

        private void InitialStepsForAlquilarMaterial_UIT()
        {
            Precondition_perform_login();
            EsperarAutenticacionCliente();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            _driver.Navigate().GoToUrl(_URI + "materialalquilado/listarmaterialesparaalquilar");

            wait.Until(driver =>
                driver.FindElement(By.Id("precioMax")).Displayed);

            // Margen para que SignalR estabilice el circuito inicial antes de interactuar
            System.Threading.Thread.Sleep(1500);
        }


        // PRUEBAS FUNCIONALES DEL SELECT


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_FiltradoPorPrecioMax()
        {
            // Arrange: filtrando por precioMax = 3 solo debe salir el Balon de baloncesto 3€
            var expectedMateriales = new List<string[]>
            {
                new string[] { materialNombre1, materialPrecio1, materialStock1 }
            };

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("3", "");

            // Assert
            Assert.True(listMateriales.CheckListaMateriales(expectedMateriales));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_FiltradoPorTipoMaterial()
        {
            // Arrange: filtrando por "Raquetas" solo sale la Raqueta de tenis
            var expectedMateriales = new List<string[]>
            {
                new string[] { materialNombre3, materialPrecio3, materialStock3 }
            };

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("", materialTipo3);

            // Assert
            Assert.True(listMateriales.CheckListaMateriales(expectedMateriales));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_ListadoSinFiltros()
        {
            // Arrange: El controlador ordena por Nombre ascendente
            var expectedMateriales = new List<string[]>
            {
                new string[] { materialNombre1, materialPrecio1, materialStock1 },
                new string[] { materialNombre2, materialPrecio2, materialStock2 },
                new string[] { materialNombre3, materialPrecio3, materialStock3 }
            };

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("", "");

            // Assert
            Assert.True(listMateriales.CheckListaMateriales(expectedMateriales));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_ErrorPrecioMaximoNegativo()
        {
            // Arrange
            var expectedError = "El precio máximo no puede ser negativo.";

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("-5", "");

            // Assert
            string actualMessage = listMateriales.GetMensajeError();
            Assert.Equal(expectedError, actualMessage, ignoreCase: true);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF1_NoHayMaterialesConCriterios()
        {
            // Arrange
            var expectedMessage = "No hay materiales disponibles.";

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("", "MaterialInexistente");

            // Assert
            Assert.True(listMateriales.CheckMensajeSinMateriales(expectedMessage));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        [Trait("DatabaseState", "NoAvailableMaterials")]
        public void UC_AF1_MaterialSinStockNoDisponible()
        {
            // Arrange: antes de ejecutar la prueba utilizamos el script
            // dbo.Materials.Cantidad0.sql se ejecuta y se pone a 0 el stock

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("", "");

            // Assert
            Assert.True(listMateriales.CheckBotonAnadirDeshabilitado(materialId1),
                "El botón Añadir debería estar deshabilitado cuando el stock es 0.");

            // Después de ejecutar esta prueba debemos volver a preparar
            // los datos mediante el script dbo.Materials.CantidadRestaurar.sql vuelve a ponerse a 10
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF3_BotonAlquilarDeshabilitadoSinMateriales()
        {
            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.SeleccionarMateriales(new List<int> { materialId1 });
            listMateriales.EliminarMaterialDelCarrito(materialId1);

            // Assert
            Assert.True(listMateriales.CheckBotonAlquilarDeshabilitado(),
                "El botón Alquilar debería estar deshabilitado cuando el carrito está vacío.");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF4_ModificarCarritoYActualizarPrecio()
        {
            // Arrange: 2 Balones de baloncesto 2 x 3€ = 6€ + 1 Raqueta 5€, eliminamos Raqueta y entonces el total: 6€
            string precioTotalEsperado = "6,00 €";

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.SeleccionarMateriales(new List<int> { materialId1, materialId3 });
            listMateriales.CambiarCantidadEnCarrito(materialId1, 2);
            listMateriales.EliminarMaterialDelCarrito(materialId3);

            // Assert
            Assert.True(listMateriales.CheckPrecioTotalCarrito(precioTotalEsperado),
                $"El precio total del carrito debería haberse actualizado a {precioTotalEsperado}.");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_FiltradoCombinadoPrecioYTipo()
        {
            // Arrange: filtrando por precioMax = 4 y tipo = "Balones" deben salir los dos balones
            var expectedMateriales = new List<string[]>
            {
                new string[] { materialNombre1, materialPrecio1, materialStock1 },
                new string[] { materialNombre2, materialPrecio2, materialStock2 }
            };

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("4", materialTipo1);

            // Assert
            Assert.True(listMateriales.CheckListaMateriales(expectedMateriales));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_FB_AgregarMaterialAlCarrito()
        {
            // Arrange
            string precioEsperado = "3,00 €";

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.SeleccionarMateriales(new List<int> { materialId1 });

            // Assert: comprobamos que el precio total del carrito se actualiza a 3€
            Assert.True(listMateriales.CheckPrecioTotalCarrito(precioEsperado),
                $"El precio total del carrito debería ser {precioEsperado} tras añadir el material.");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF3_VaciarCarrito()
        {
            // Act: añadimos dos materiales y pulsamos Vaciar carrito
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.SeleccionarMateriales(new List<int> { materialId1, materialId3 });
            listMateriales.VaciarCarrito();

            // Assert: el botón Alquilar debe volver a quedar deshabilitado
            Assert.True(listMateriales.CheckBotonAlquilarDeshabilitado(),
                "El botón Alquilar debería estar deshabilitado tras vaciar el carrito.");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Select_UsuarioNoAutenticado()
        {
            // Act: intentamos acceder al Select sin iniciar sesión
            _driver.Navigate().GoToUrl(_URI + "materialalquilado/listarmaterialesparaalquilar");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            // Assert: redirige al login
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase)));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Select_UsuarioNoCliente()
        {
            // Arrange: iniciamos sesión como administrador (sin rol Customer)
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            // Act: intentamos acceder directamente al Select
            _driver.Navigate().GoToUrl(_URI + "materialalquilado/listarmaterialesparaalquilar");

            // Assert: se deniega el acceso
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }
        

        // PRUEBAS FUNCIONALES DEL DETAILS
        
        
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_FB_DetallesAlquiler()
        {
            // Arrange: Datos reales del alquiler con idalquiler = 1 en la db
            int idAlquiler = 1;
            var materialesEsperados = new List<string[]>
            {
                new string[]
                {
                    "Balon de baloncesto",
                    "Balones",
                    "Baloncesto",
                    "2",
                    "6,00 €"
                },
                new string[]
                {
                    "Raqueta de tenis",
                    "Raquetas",
                    "Tenis",
                    "1",
                    "5,00 €"
                }
            };

            // Act
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            wait.Until(driver => driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + $"materialalquilado/detalles?id={idAlquiler}");
            System.Threading.Thread.Sleep(1500);

            // Assert
            Assert.True(
                detallesAlquiler.ComprobarDetallesAlquiler(
                    "Peter",
                    "Jackson",
                    "00000001R",
                    "peter@uclm.es",
                    "600000003",
                    idAlquiler,
                    new DateTime(2026, 11, 10),
                    "Tarjeta",
                    3,
                    "11,00 €"),
                "Los datos generales o del cliente en el detalle del alquiler no coinciden.");

            Assert.True(
                detallesAlquiler.ComprobarMaterialesAlquilados(materialesEsperados),
                "Los materiales mostrados en el detalle del alquiler no coinciden.");
        }



        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Details_IdInvalido()
        {
            // Arrange
            string errorEsperado = "El identificador del alquiler no es válido.";

            // Act
            Precondition_perform_login();
            EsperarAutenticacionCliente();

            _driver.Navigate().GoToUrl(_URI + "materialalquilado/detalles?id=0");
            System.Threading.Thread.Sleep(1000);

            // Assert
            Assert.Equal(errorEsperado, detallesAlquiler.GetMensajeError());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Details_AlquilerNoExiste()
        {
            // Arrange
            string errorEsperado = "No existe el alquiler o no tienes autorización para consultarlo.";

            // Act
            Precondition_perform_login();
            EsperarAutenticacionCliente();

            _driver.Navigate().GoToUrl(_URI + "materialalquilado/detalles?id=9999");
            System.Threading.Thread.Sleep(1000);

            // Assert
            Assert.Equal(errorEsperado, detallesAlquiler.GetMensajeError());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Details_UsuarioNoAutenticado()
        {
            // Act: intentamos acceder sin iniciar sesion
            _driver.Navigate().GoToUrl(_URI + "materialalquilado/detalles?id=1");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            // Assert: redirige al login
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase)));
        }
        
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Details_SinParametroId()
        {
            // Arrange
            string errorEsperado = "El identificador del alquiler no es válido.";

            // Act: accedemos a /materialalquilado/detalles sin ?id=...
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            wait.Until(driver => driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "materialalquilado/detalles");
            System.Threading.Thread.Sleep(1000);

            // Assert
            Assert.Equal(errorEsperado, detallesAlquiler.GetMensajeError());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Details_UsuarioNoCliente()
        {
            // Arrange: iniciamos sesion como administrador (sin rol Customer)
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            wait.Until(driver => driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            // Act: intentamos acceder al Details de un alquiler
            _driver.Navigate().GoToUrl(_URI + "materialalquilado/detalles?id=1");
            System.Threading.Thread.Sleep(1000);

            // Assert: si la pagina solo exige [Authorize], mostrara el error de propietario;
            // si restringe por rol Customer, envia a AccessDenied.
            bool denegadoPorRol = new Uri(_driver.Url).AbsolutePath.Equals("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase);
            bool denegadoPorPropietario = _driver.PageSource.Contains("No existe el alquiler o no tienes autorización para consultarlo.");

            Assert.True(denegadoPorRol || denegadoPorPropietario,
                "Un usuario sin rol Customer o no propietario no debería poder ver los detalles del alquiler.");
        }

    }
}
