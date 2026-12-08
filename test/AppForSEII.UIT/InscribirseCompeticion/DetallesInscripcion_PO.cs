
using System;
using OpenQA.Selenium;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseCompeticion
{
    // PageObject de la página donde se consultan los detalles de una inscripción.
    public class DetallesInscripcion_PO : PageObject
    {
        // Localizadores de los datos personales.
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        // Localizadores de los datos de la inscripción.
        private By _idInscripcionBy = By.Id("idInscripcion");
        private By _fechaInscripcionBy = By.Id("fechaInscripcion");
        private By _metodoPagoBy = By.Id("metodoPago");

        // Localizadores de las competiciones y el precio.
        private By _tablaCompeticionesBy = By.Id("tablaCompeticionesInscritas");
        private By _precioTotalBy = By.Id("precioTotal");

        // Localizador del mensaje de error.
        private By _mensajeErrorBy = By.Id("mensajeError");

        public DetallesInscripcion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Devuelve el nombre del cliente.
        public string ObtenerNombre()
        {
            WaitForBeingVisible(_nombreBy);
            return _driver.FindElement(_nombreBy).Text;
        }

        // Devuelve los apellidos del cliente.
        public string ObtenerApellidos()
        {
            return _driver.FindElement(_apellidosBy).Text;
        }

        // Devuelve el DNI del cliente.
        public string ObtenerDNI()
        {
            return _driver.FindElement(_dniBy).Text;
        }

        // Devuelve el correo electrónico del cliente.
        public string ObtenerEmail()
        {
            return _driver.FindElement(_emailBy).Text;
        }

        // Devuelve el teléfono del cliente.
        public string ObtenerTelefono()
        {
            return _driver.FindElement(_telefonoBy).Text;
        }

        // Devuelve el número de inscripción.
        public string ObtenerIdInscripcion()
        {
            return _driver.FindElement(_idInscripcionBy).Text;
        }

        // Devuelve la fecha de inscripción.
        public string ObtenerFechaInscripcion()
        {
            return _driver.FindElement(_fechaInscripcionBy).Text;
        }

        // Devuelve el método de pago.
        public string ObtenerMetodoPago()
        {
            return _driver.FindElement(_metodoPagoBy).Text;
        }

        // Devuelve el contenido de la tabla de competiciones.
        public string ObtenerCompeticionesInscritas()
        {
            WaitForBeingVisible(_tablaCompeticionesBy);
            return _driver.FindElement(_tablaCompeticionesBy).Text;
        }
        // Devuelve el precio de la primera competición inscrita.
        public string ObtenerPrecioCompeticion()
        {
            return _driver.FindElement(
                By.XPath("//*[@id='tablaCompeticionesInscritas']/tbody/tr[1]/td[4]")
            ).Text;
        }
        
        // Devuelve el precio total de la inscripción.
        public string ObtenerPrecioTotal()
        {
            return _driver.FindElement(_precioTotalBy).Text;
        }

        // Devuelve el mensaje de error.
        public string ObtenerMensajeError()
        {
            WaitForBeingVisible(_mensajeErrorBy);
            return _driver.FindElement(_mensajeErrorBy).Text;
        }

        // Comprueba si se muestran los detalles de la inscripción.
        public bool SeMuestranLosDetalles()
        {
            return _driver.FindElements(_idInscripcionBy).Count > 0;
        }

        // Comprueba si se muestra un mensaje de error.
        public bool SeMuestraMensajeError()
        {
            return _driver.FindElements(_mensajeErrorBy).Count > 0;
        }
    }
}

