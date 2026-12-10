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
        // datos reales actuales en la db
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

        public UCAlquilarMaterial_UIT(ITestOutputHelper output) : base(output)
        {
            listMateriales = new ListarMaterialesParaAlquilar_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            // usuario con rol customer
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForAlquilarMaterial_UIT()
        {
            Precondition_perform_login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // esperamos a que se complete la autenticación del cliente
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "materialalquilado/listarmaterialesparaalquilar");

            // esperamos a que el campo preciomax sea visible ignorando rerenderizados de blazor
            wait.Until(driver =>
                driver.FindElement(By.Id("precioMax")).Displayed);

            System.Threading.Thread.Sleep(1500);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF0_FiltradoPorPrecioMax()
        {
            // Arrange: filtrando por preciomax = 3 solo debe salir el Balon de baloncesto 3€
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
            // Arrange: filtrando por "Raquetas" solo sale la raqueta de tenis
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
            // Arrange: el controlador ordena por nombre ascendente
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
            // dbo.Materials.Cantidad0.sql para dejar sin stock

            // Act
            InitialStepsForAlquilarMaterial_UIT();
            listMateriales.FiltrarMateriales("", "");

            // Assert
            Assert.True(listMateriales.CheckBotonAnadirDeshabilitado(materialId1),
                "El botón Añadir debería estar deshabilitado cuando el stock es 0.");

            // después de ejecutar esta prueba debemos volver a preparar
            // los datos mediante el script dbo.Materials.CantidadRestaurar.sql para devolver el stock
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
            // Arrange: 2 Balones de baloncesto 2 x 3 = 6 € + 1 Raqueta 5€ -> eliminamos Raqueta = 6,00 €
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
    }
}
