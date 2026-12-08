
using System;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.InscribirseCompeticion
{
    // Pruebas funcionales del caso de uso CU3.
    public class CUInscribirseCompeticion_UIT : UC_UIT
    {
        private ListarCompeticiones_PO listarCompeticiones_PO;

        // Inicializamos el navegador y el PageObject del listado.
        public CUInscribirseCompeticion_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarCompeticiones_PO =
                new ListarCompeticiones_PO(_driver, _output);
        }

        // Precondición: iniciar sesión como cliente.
        private void Precondicion_Login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // UC3_10: comprobar que no se puede continuar
        // cuando el carrito está vacío.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_10_CarritoVacio_InscribirseDeshabilitado()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            // Esperamos a que termine la autenticación.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Permitimos reintentar si Blazor actualiza el DOM.
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Act: accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            // Esperamos a que aparezca la tabla.
            // Si Blazor actualiza el DOM, Selenium vuelve a buscarla.
            wait.Until(driver =>
            {
                var tabla = driver.FindElement(
                    By.Id("tablaCompeticiones"));

                return tabla.Displayed;
            });

            // Assert: sin competiciones seleccionadas,
            // el botón Inscribirse debe estar deshabilitado.
            Assert.True(
                listarCompeticiones_PO.InscribirseEstaDeshabilitado(),
                "El botón Inscribirse debería estar deshabilitado " +
                "cuando el carrito está vacío.");
        }
        // UC3_7: filtrar competiciones por lugar.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_7_FiltrarPorLugar()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Act: filtramos por el Pabellón Universitario.
            listarCompeticiones_PO.FiltrarCompeticiones(
                "Pabellón Universitario", "");

            // Assert: solo debe aparecer el torneo de baloncesto
            // y debe pertenecer al lugar seleccionado.
            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorLugar(
                    "Pabellón Universitario",
                    "Torneo de Baloncesto UCLM"),
                "El filtro por lugar no ha devuelto únicamente la competición esperada.");
        }
        // UC3_8: comprobar el filtro por tipo de deporte.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_8_FiltrarPorTipoDeporte()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Buscamos las competiciones del deporte Baloncesto.
            listarCompeticiones_PO.FiltrarCompeticiones("", "Baloncesto");

            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorTipoDeporte(
                    "Baloncesto",
                    "Torneo de Baloncesto UCLM"),
                "El filtro por tipo de deporte no ha devuelto únicamente la competición esperada.");
        }

        // UC3_9: comprobar que se puede eliminar una competición
        // del carrito sin eliminar las demás.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_9_EliminarCompeticionDelCarrito()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Comprobamos que las dos están inicialmente en el carrito.
            string carritoInicial =
                listarCompeticiones_PO.ObtenerContenidoCarrito();

            Assert.Contains("Torneo de Baloncesto UCLM", carritoInicial);
            Assert.Contains("Torneo de Futbol UCLM", carritoInicial);

            // Eliminamos únicamente la competición de baloncesto.
            listarCompeticiones_PO.EliminarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Comprobamos que baloncesto ha desaparecido
            // y fútbol continúa en el carrito.
            string carritoFinal =
                listarCompeticiones_PO.ObtenerContenidoCarrito();

            Assert.DoesNotContain("Torneo de Baloncesto UCLM", carritoFinal);
            Assert.Contains("Torneo de Futbol UCLM", carritoFinal);
        }

        // UC3_6: comprobar el comportamiento cuando no hay
        // competiciones disponibles con los criterios indicados.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_6_NingunaCompeticionDisponible()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Buscamos un lugar que no existe para obtener cero resultados.
            listarCompeticiones_PO.FiltrarCompeticiones(
                "Lugar inexistente para la prueba",
                "");

            // Comprobamos que aparece el mensaje de que no hay resultados.
            Assert.Equal(
                "No hay competiciones disponibles con esos criterios.",
                listarCompeticiones_PO.ObtenerMensajeError());
        }


    }
}
