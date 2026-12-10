using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.AlquilarMaterial
{
    public class DetallesMaterialAlquilado_PO : PageObject
    {
        // Localizadores de datos personales
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        // Localizadores de datos generales del alquiler
        private By _idAlquilerBy = By.Id("idAlquiler");
        private By _fechaAlquilerBy = By.Id("fechaAlquiler");
        private By _metodoPagoBy = By.Id("metodoPago");

        // Localizadores de tabla, totales y mensaje de error
        private By _tablaMaterialesAlquiladosBy = By.Id("tablaMaterialesAlquilados");
        private By _totalCantidadBy = By.Id("totalCantidad");
        private By _precioTotalBy = By.Id("precioTotal");
        private By _mensajeErrorBy = By.Id("mensajeError");

        public DetallesMaterialAlquilado_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        private string ObtenerTextoConReintento(By locator)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || string.IsNullOrWhiteSpace(el.Text))
                {
                    return null;
                }
                return el.Text.Trim();
            });
        }

        public bool ComprobarDetallesAlquiler(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono,
            int idAlquiler,
            DateTime fechaAlquiler,
            string metodoPago,
            int totalCantidad,
            string precioTotal)
        {
            // Esperamos a que cargue el resumen del alquiler en el DOM
            ObtenerTextoConReintento(_precioTotalBy);

            bool result = true;
            result = result && ObtenerTextoConReintento(_nombreBy).Contains(nombre);
            result = result && ObtenerTextoConReintento(_apellidosBy).Contains(apellidos);
            result = result && ObtenerTextoConReintento(_dniBy).Contains(dni);
            result = result && ObtenerTextoConReintento(_emailBy).Contains(email);
            result = result && ObtenerTextoConReintento(_telefonoBy).Contains(telefono);

            result = result && ObtenerTextoConReintento(_idAlquilerBy).Equals(idAlquiler.ToString());
            result = result && ObtenerTextoConReintento(_fechaAlquilerBy).Equals(fechaAlquiler.ToString("dd/MM/yyyy"));
            result = result && ObtenerTextoConReintento(_metodoPagoBy).Contains(metodoPago);

            result = result && ObtenerTextoConReintento(_totalCantidadBy).Equals(totalCantidad.ToString());

            string precioActual = ObtenerTextoConReintento(_precioTotalBy).Replace('\u00A0', ' ');
            result = result && precioActual.Contains(precioTotal);

            return result;
        }

        public bool ComprobarMaterialesAlquilados(List<string[]> expectedMateriales)
        {
            return CheckBodyTable(expectedMateriales, _tablaMaterialesAlquiladosBy);
        }

        public string GetMensajeError()
        {
            return ObtenerTextoConReintento(_mensajeErrorBy);
        }
    }
}
