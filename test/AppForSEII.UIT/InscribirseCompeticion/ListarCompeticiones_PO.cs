
using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;
namespace AppForSEII.UIT.InscribirseCompeticion
{
    // PageObject de la página donde se consultan y seleccionan competiciones.
    public class ListarCompeticiones_PO : PageObject
    {
        // Localizadores de los filtros.
        private By _lugarBy = By.Id("lugar");
        private By _tipoDeporteBy = By.Id("tipoDeporte");
        private By _buscarCompeticionesBy = By.Id("buscarCompeticiones");

        // Localizadores de los resultados.
        private By _tablaCompeticionesBy = By.Id("tablaCompeticiones");
        private By _mensajeErrorBy = By.Id("mensajeError");

        // Localizadores del carrito.
        private By _mostrarCarritoBy = By.Id("mostrarCarrito");
        private By _carritoCompeticionesBy = By.Id("carritoCompeticiones");
        private By _inscribirseBy = By.Id("inscribirse");

        public ListarCompeticiones_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Rellena los filtros y pulsa el botón de búsqueda.
        public void FiltrarCompeticiones(string lugar, string tipoDeporte)
        {
            WaitForBeingVisible(_lugarBy);
            _driver.FindElement(_lugarBy).Clear();
            _driver.FindElement(_lugarBy).SendKeys(lugar);

            _driver.FindElement(_tipoDeporteBy).Clear();
            _driver.FindElement(_tipoDeporteBy).SendKeys(tipoDeporte);

            WaitForBeingClickable(_buscarCompeticionesBy);
            _driver.FindElement(_buscarCompeticionesBy).Click();
        }

        // Comprueba las filas de la tabla mediante el método heredado.
        // Comprueba que la tabla contiene las competiciones esperadas.
        // Comprueba las filas de la tabla mediante el método heredado.
        public bool ComprobarListaCompeticiones(List<string[]> competicionesEsperadas)
        {
            return CheckBodyTable(competicionesEsperadas, _tablaCompeticionesBy);
        }

        // Comprueba que el filtro por lugar devuelve únicamente la competición esperada.
        public bool ComprobarFiltroPorLugar(string lugar, string nombreCompeticion)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
            {
                var filas = driver.FindElements(
                    By.CssSelector("#tablaCompeticiones tbody tr"));

                // Debe aparecer exactamente una competición.
                if (filas.Count != 1)
                    return false;

                var columnas = filas[0].FindElements(By.TagName("td"));

                // Columna 1: nombre. Columna 3: lugar.
                return columnas[0].Text.Trim() == nombreCompeticion
                    && columnas[2].Text.Trim() == lugar;
            });
        }

        // Comprueba que el filtro por deporte devuelve únicamente
        // la competición correspondiente al deporte seleccionado.
        public bool ComprobarFiltroPorTipoDeporte(
            string tipoDeporte,
            string nombreCompeticion)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
            {
                var filas = driver.FindElements(
                    By.CssSelector("#tablaCompeticiones tbody tr"));

                if (filas.Count != 1)
                    return false;

                var columnas = filas[0].FindElements(By.TagName("td"));

                return columnas[0].Text.Trim() == nombreCompeticion
                    && columnas[1].Text.Trim() == tipoDeporte;
            });
        }

        // Devuelve el mensaje de error mostrado en la página.
        public string ObtenerMensajeError()
        {
            WaitForBeingVisible(_mensajeErrorBy);
            return _driver.FindElement(_mensajeErrorBy).Text;
        }

        // Añade al carrito una competición identificada por su nombre.
        public void AgregarCompeticion(string nombre)
        {
            WaitForBeingVisible(_tablaCompeticionesBy);

            // Buscamos la fila que contiene el nombre de la competición.
            var filas = _driver.FindElements(
                By.CssSelector("#tablaCompeticiones tbody tr"));

            foreach (var fila in filas)
            {
                string nombreFila = fila.FindElement(By.XPath("./td[1]")).Text;

                if (nombreFila.Trim() == nombre)
                {
                    // El identificador del botón contiene el ID de la competición.
                    var boton = fila.FindElement(
                        By.CssSelector("button[id^='anadirCompeticion_']"));

                    WaitForBeingClickable(
                        By.Id(boton.GetAttribute("id")));

                    boton.Click();
                    return;
                }
            }

            throw new NoSuchElementException(
                "No se ha encontrado la competición: " + nombre);
        }

        // Abre el carrito si todavía está cerrado.
        public void MostrarCarrito()
        {
            WaitForBeingClickable(_mostrarCarritoBy);

            var boton = _driver.FindElement(_mostrarCarritoBy);

            if (boton.Text.Contains("Mostrar carrito"))
            {
                boton.Click();
                WaitForBeingVisible(_carritoCompeticionesBy);
            }
        }

        // Devuelve el texto que aparece dentro del carrito.
        public string ObtenerContenidoCarrito()
        {
            MostrarCarrito();

            return _driver.FindElement(_carritoCompeticionesBy).Text;
        }

        // Elimina del carrito una competición identificada por su nombre.
        public void EliminarCompeticion(string nombre)
        {
            MostrarCarrito();

            var elementos = _driver.FindElements(
                By.CssSelector("#carritoCompeticiones > div"));

            foreach (var elemento in elementos)
            {
                string texto = elemento.FindElement(By.TagName("span")).Text;

                if (texto.StartsWith(nombre))
                {
                    var boton = elemento.FindElement(
                        By.CssSelector("button[id^='eliminarCompeticion_']"));

                    boton.Click();
                    return;
                }
            }

            throw new NoSuchElementException(
                "No se ha encontrado en el carrito la competición: " + nombre);
        }

        // Indica si el botón de inscripción está deshabilitado.
        public bool InscribirseEstaDeshabilitado()
        {
            return !_driver.FindElement(_inscribirseBy).Enabled;
        }

        // Pulsa el botón para continuar con la inscripción.
        public void PulsarInscribirse()
        {
            WaitForBeingClickable(_inscribirseBy);
            _driver.FindElement(_inscribirseBy).Click();
        }


        // Comprueba si el botón de añadir una competición está deshabilitado.
        public bool CompeticionEstaAnadida(string nombre)
        {
            var filas = _driver.FindElements(
                By.CssSelector("#tablaCompeticiones tbody tr"));

            foreach (var fila in filas)
            {
                string nombreFila = fila.FindElement(
                    By.XPath("./td[1]")).Text.Trim();

                if (nombreFila == nombre)
                {
                    var boton = fila.FindElement(
                        By.CssSelector("button[id^='anadirCompeticion_']"));

                    return !boton.Enabled
                        && boton.Text.Trim() == "Añadida";
                }
            }

            throw new NoSuchElementException(
                "No se ha encontrado la competición: " + nombre);
        }

        // Cuenta cuántas veces aparece una competición en el carrito.
        public int ContarCompeticionEnCarrito(string nombre)
        {
            MostrarCarrito();

            var elementos = _driver.FindElements(
                By.CssSelector("#carritoCompeticiones > div"));

            return elementos.Count(elemento =>
                elemento.FindElement(By.TagName("span"))
                    .Text.StartsWith(nombre));
        }

    }
}
