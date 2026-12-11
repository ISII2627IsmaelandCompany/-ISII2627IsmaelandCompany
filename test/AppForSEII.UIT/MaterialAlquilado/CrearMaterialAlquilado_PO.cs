using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit.Abstractions;

namespace AppForSEII.UIT.AlquilarMaterial
{
    public class CrearMaterialAlquilado_PO : PageObject
    {
        // Localizadores de datos del cliente
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        // Localizadores de tabla de materiales y total
        private By _tablaMaterialesSeleccionadosBy = By.Id("tablaMaterialesSeleccionados");
        private By _precioTotalBy = By.Id("precioTotal");

        // Localizadores de datos del alquiler
        private By _fechaAlquilerBy = By.Id("fechaAlquiler");
        private By _metodoPagoBy = By.Id("metodoPago");
        private By _descripcionBy = By.Id("descripcion");

        // Localizadores de botones y avisos
        private By _modificarMaterialesBy = By.Id("modificarMateriales");
        private By _finalizarAlquilerBy = By.Id("finalizarAlquiler");
        private By _volverSeleccionBy = By.Id("volverSeleccion");
        private By _carritoVacioBy = By.Id("carritoVacio");
        private By _mensajeErrorBy = By.Id("mensajeError");
        private By _erroresValidacionBy = By.Id("erroresValidacion");

        public CrearMaterialAlquilado_PO(IWebDriver driver, ITestOutputHelper output)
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

        private void ClickConReintento(By locator)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var btn = d.FindElement(locator);
                if (!btn.Displayed || !btn.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", btn);
                System.Threading.Thread.Sleep(250);
                btn.Click();
                return true;
            });
        }

        public void EsperarCargaFormulario()
        {
            ObtenerTextoConReintento(_nombreBy);
        }

        public bool ComprobarDatosCliente(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono)
        {
            EsperarCargaFormulario();

            return ObtenerTextoConReintento(_nombreBy) == nombre
                && ObtenerTextoConReintento(_apellidosBy) == apellidos
                && ObtenerTextoConReintento(_dniBy) == dni
                && ObtenerTextoConReintento(_emailBy) == email
                && ObtenerTextoConReintento(_telefonoBy) == telefono;
        }

        public bool ComprobarMaterialesSeleccionados(List<string[]> materialesEsperados)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var filas = d.FindElement(_tablaMaterialesSeleccionadosBy)
                             .FindElements(By.CssSelector("tbody tr"));

                if (filas.Count != materialesEsperados.Count)
                    return false;

                for (int i = 0; i < materialesEsperados.Count; i++)
                {
                    var celdas = filas[i].FindElements(By.TagName("td"));
                    if (celdas.Count < 6) return false;

                    string cantidadActual = new SelectElement(celdas[4].FindElement(By.TagName("select")))
                        .SelectedOption.Text.Trim();

                    string[] filaActual = new string[]
                    {
                        celdas[0].Text.Trim(), // Nombre
                        celdas[1].Text.Trim(), // Tipo de material
                        celdas[2].Text.Trim(), // Deporte
                        celdas[3].Text.Trim().Replace('\u00A0', ' '), // Precio unitario
                        cantidadActual,        // Cantidad seleccionada
                        celdas[5].Text.Trim().Replace('\u00A0', ' ')  // Subtotal
                    };

                    if (!filaActual.SequenceEqual(materialesEsperados[i]))
                        return false;
                }

                return true;
            });
        }

        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            string actual = ObtenerTextoConReintento(_precioTotalBy).Replace('\u00A0', ' ');
            return actual.Equals(precioEsperado, StringComparison.OrdinalIgnoreCase);
        }

        public void RellenarFechaAlquiler(DateTime fecha)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var input = d.FindElement(_fechaAlquilerBy);
                if (!input.Displayed || !input.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", input);
                input.SendKeys(fecha.ToString("ddMMyyyy"));
                return true;
            });
            System.Threading.Thread.Sleep(300);
        }

        public void RellenarDatosAlquiler(string metodoPagoTexto, string descripcion)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var selectEl = d.FindElement(_metodoPagoBy);
                if (!selectEl.Displayed || !selectEl.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", selectEl);
                var selector = new SelectElement(selectEl);
                selector.SelectByText(metodoPagoTexto);
                return true;
            });

            wait.Until(d =>
            {
                var descEl = d.FindElement(_descripcionBy);
                if (!descEl.Displayed || !descEl.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", descEl);
                descEl.Clear();
                if (!string.IsNullOrEmpty(descripcion))
                {
                    descEl.SendKeys(descripcion);
                }
                return true;
            });

            System.Threading.Thread.Sleep(300);
        }

        public void CambiarCantidadEnCreate(int materialId, int nuevaCantidad)
        {
            var selectBy = By.Id($"cantidad_{materialId}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var el = d.FindElement(selectBy);
                if (!el.Displayed || !el.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
                var selectElement = new SelectElement(el);
                selectElement.SelectByValue(nuevaCantidad.ToString());
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].dispatchEvent(new Event('change', { bubbles: true }));", el);
                return true;
            });
            System.Threading.Thread.Sleep(500);
        }

                public void EliminarMaterialEnCreate(int materialId)
        {
            var deleteBy = By.Id($"eliminarMaterial_{materialId}");
            ClickConReintento(deleteBy);
            System.Threading.Thread.Sleep(500);
        }


        public void PulsarModificarMateriales()
        {
            ClickConReintento(_modificarMaterialesBy);
            System.Threading.Thread.Sleep(1000);
        }

        public void PulsarFinalizarAlquiler()
        {
            ClickConReintento(_finalizarAlquilerBy);
        }

        public bool ComprobarDatosAlquilerConservados(string metodoPagoEsperado, string descripcionEsperada)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var selector = new SelectElement(d.FindElement(_metodoPagoBy));
                string descActual = d.FindElement(_descripcionBy).GetAttribute("value") ?? string.Empty;
                return selector.SelectedOption.Text.Trim() == metodoPagoEsperado
                    && descActual == descripcionEsperada;
            });
        }

        public string GetMensajeError()
        {
            return ObtenerTextoConReintento(_mensajeErrorBy);
        }

        public string GetMensajeCarritoVacio()
        {
            return ObtenerTextoConReintento(_carritoVacioBy);
        }

        public string GetErrorValidacion()
        {
            return ObtenerTextoConReintento(_erroresValidacionBy);
        }

        public bool ComprobarAlquilerCreado()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
            {
                var url = new Uri(driver.Url);
                return url.AbsolutePath.Equals("/materialalquilado/detalles", StringComparison.OrdinalIgnoreCase)
                    && url.Query.StartsWith("?id=", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(url.Query.Substring(4), out int id)
                    && id > 0;
            });
        }
    }
}
