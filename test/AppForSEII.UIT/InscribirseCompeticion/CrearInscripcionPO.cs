
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseCompeticion
{
    // PageObject de la página donde se crea una inscripción.
    public class CrearInscripcion_PO : PageObject
    {
        // Localizadores de los elementos de la página.
        private By _tablaCompeticionesBy =
            By.Id("tablaCompeticionesSeleccionadas");

        private By _metodoPagoBy = By.Id("metodoPago");
        private By _datosPagoBy = By.Id("datosPago");
        private By _guardarInscripcionBy = By.Id("guardarInscripcion");
        private By _precioTotalBy = By.Id("precioTotal");
        private By _erroresValidacionBy = By.Id("erroresValidacion");
        private By _modificarCompeticionesBy = By.Id("modificarCompeticiones");
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        public CrearInscripcion_PO(
            IWebDriver driver,
            ITestOutputHelper output) : base(driver, output)
        {
        }

        // Devuelve el contenido de la tabla de competiciones seleccionadas.
        public string ObtenerCompeticionesSeleccionadas()
        {
            WaitForBeingVisible(_tablaCompeticionesBy);

            return _driver.FindElement(_tablaCompeticionesBy).Text;
        }

        // Devuelve el precio total de la inscripción.
        public string ObtenerPrecioTotal()
        {
            WaitForBeingVisible(_precioTotalBy);

            return _driver.FindElement(_precioTotalBy).Text;
        }

        // Selecciona el método de pago indicado.
        public void SeleccionarMetodoPago(string metodoPago)
        {
            WaitForBeingVisible(_metodoPagoBy);

            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));

            selector.SelectByText(metodoPago);
        }

        // Introduce los datos correspondientes al pago.
        public void IntroducirDatosPago(string datosPago)
        {
            WaitForBeingVisible(_datosPagoBy);

            var campo = _driver.FindElement(_datosPagoBy);
            campo.Clear();
            campo.SendKeys(datosPago);
        }

        // Introduce los problemas físicos de una competición.
        public void IntroducirProblemasFisicos(
            int idCompeticion,
            string problemasFisicos)
        {
            By problemasFisicosBy =
                By.Id($"problemasFisicos_{idCompeticion}");

            WaitForBeingVisible(problemasFisicosBy);

            var campo = _driver.FindElement(problemasFisicosBy);
            campo.Clear();
            campo.SendKeys(problemasFisicos);
        }

        // Comprueba si el botón de guardar está deshabilitado.
        public bool GuardarEstaDeshabilitado()
        {
            return !_driver.FindElement(_guardarInscripcionBy).Enabled;
        }

        // Pulsa el botón para guardar la inscripción.
        // Pulsa el botón para guardar la inscripción.
        // Pulsa el botón para guardar la inscripción.

        // Pulsa el botón para guardar la inscripción.
        // Pulsa el botón para guardar la inscripción.
        public void PulsarGuardarInscripcion()
        {
            WaitForBeingVisible(_guardarInscripcionBy);

            // Desplazamos la página hacia abajo.
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "window.scrollTo(0, document.body.scrollHeight);");

            // Esperamos a que termine el desplazamiento.
            System.Threading.Thread.Sleep(500);

            // Bajamos un poco más para dejar el botón accesible.
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "window.scrollBy(0, 500);");

            // Esperamos a que se pueda pulsar.
            WaitForBeingClickable(_guardarInscripcionBy);

            // Hacemos clic en el botón.
            _driver.FindElement(_guardarInscripcionBy).Click();
        }

        // Devuelve los errores de validación que aparecen en el formulario.
        public string ObtenerErroresValidacion()
        {
            return _driver.FindElement(_erroresValidacionBy).Text;
        }

        // Devuelve el mensaje de error general del formulario.
        public string ObtenerMensajeError()
        {
            By mensajeErrorBy = By.Id("mensajeError");

            WaitForBeingVisible(mensajeErrorBy);

            return _driver.FindElement(mensajeErrorBy).Text;
        }

        // Devuelve el método de pago seleccionado.
        public string ObtenerMetodoPago()
        {
            WaitForBeingVisible(_metodoPagoBy);

            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));

            return selector.SelectedOption.Text;
        }

        // Devuelve los datos introducidos para el pago.
        public string ObtenerDatosPago()
        {
            WaitForBeingVisible(_datosPagoBy);

            return _driver.FindElement(_datosPagoBy).GetAttribute("value");
        }

        // Pulsa el botón para modificar las competiciones.
        public void PulsarModificarCompeticiones()
        {
            WaitForBeingClickable(_modificarCompeticionesBy);

            _driver.FindElement(_modificarCompeticionesBy).Click();
        }
        // Devuelve el nombre del cliente.
        // Devuelve el nombre del cliente.
        public string ObtenerNombre()
        {
            WaitForBeingVisible(_nombreBy);
            return _driver.FindElement(_nombreBy).Text;
        }

        // Devuelve los apellidos del cliente.
        public string ObtenerApellidos()
        {
            WaitForBeingVisible(_apellidosBy);
            return _driver.FindElement(_apellidosBy).Text;
        }

        public string ObtenerDNI()
        {
            WaitForBeingVisible(_dniBy);
            return _driver.FindElement(_dniBy).Text;
        }

        public string ObtenerEmail()
        {
            WaitForBeingVisible(_emailBy);
            return _driver.FindElement(_emailBy).Text;
        }

        public string ObtenerTelefono()
        {
            WaitForBeingVisible(_telefonoBy);
            return _driver.FindElement(_telefonoBy).Text;
        }


    }
}
