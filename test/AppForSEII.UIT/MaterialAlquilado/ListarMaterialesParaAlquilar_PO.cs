using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.AlquilarMaterial
{
    public class ListarMaterialesParaAlquilar_PO : PageObject
    {
        // localizadores de filtros y botones principales
        private By _precioMaxBy = By.Id("precioMax");
        private By _tipoMaterialBy = By.Id("tipoMaterial");
        private By _buscarMaterialesBy = By.Id("buscarMateriales");
        private By _alquilarButtonBy = By.Id("alquilar");
        private By _vaciarCarritoBy = By.Id("vaciarCarrito");

        // localizadores de tablas y mensajes
        private By _tablaMaterialesBy = By.Id("tablaMateriales");
        private By _tablaCarritoBy = By.Id("tablaCarrito");
        private By _mensajeErrorBy = By.Id("mensajeError");

        public ListarMaterialesParaAlquilar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // metodos auxiliares internos resistentes a rerenderizados de blazor y scroll automatico
        private void EscribirConReintento(By locator, string texto)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
                el.Clear();
                if (!string.IsNullOrEmpty(texto))
                {
                    el.SendKeys(texto);
                }
                return true;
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

        // acciones de la vista
        public void FiltrarMateriales(string precioMaxFiltro, string tipoMaterialFiltro)
        {
            EscribirConReintento(_precioMaxBy, precioMaxFiltro);
            EscribirConReintento(_tipoMaterialBy, tipoMaterialFiltro);
            ClickConReintento(_buscarMaterialesBy);

            // espera para que blazor recargue la vista tras llamar a la api
            System.Threading.Thread.Sleep(2000);
        }

        public void SeleccionarMateriales(List<int> materialIds)
        {
            foreach (var id in materialIds)
            {
                ClickConReintento(By.Id($"anadirMaterial_{id}"));
                System.Threading.Thread.Sleep(600);
            }
        }

        public void CambiarCantidadEnCarrito(int materialId, int nuevaCantidad)
        {
            var selectBy = By.Id($"cantidad_{materialId}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException),
                typeof(NoSuchElementException));

            wait.Until(d =>
            {
                var el = d.FindElement(selectBy);
                if (!el.Displayed || !el.Enabled) return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
                SelectElement selectElement = new SelectElement(el);
                selectElement.SelectByValue(nuevaCantidad.ToString());
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].dispatchEvent(new Event('change', { bubbles: true }));", el);
                return true;
            });
            System.Threading.Thread.Sleep(600);
        }

        public void EliminarMaterialDelCarrito(int materialId)
        {
            ClickConReintento(By.Id($"eliminarMaterial_{materialId}"));
            System.Threading.Thread.Sleep(600);
        }

        public void VaciarCarrito()
        {
            ClickConReintento(_vaciarCarritoBy);
            System.Threading.Thread.Sleep(600);
        }

        public void PulsarAlquilar()
        {
            ClickConReintento(_alquilarButtonBy);
        }

        // metodos de comprobacion (Asserts)
        public bool CheckListaMateriales(List<string[]> expectedMateriales)
        {
            return CheckBodyTable(expectedMateriales, _tablaMaterialesBy);
        }

        public bool CheckTablaCarrito(List<string[]> expectedCarrito)
        {
            return CheckBodyTable(expectedCarrito, _tablaCarritoBy);
        }

        public bool CheckBotonAlquilarDeshabilitado()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var btn = d.FindElement(_alquilarButtonBy);
                return btn.Displayed && !btn.Enabled;
            });
        }

        public bool CheckBotonAnadirDeshabilitado(int materialId)
        {
            var btnBy = By.Id($"anadirMaterial_{materialId}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var btn = d.FindElement(btnBy);
                return btn.Displayed && !btn.Enabled;
            });
        }

        public bool CheckPrecioTotalCarrito(string precioEsperado)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            try
            {
                return wait.Until(d =>
                {
                    string bodyText = d.FindElement(By.TagName("body")).Text;
                    string normalizedText = bodyText.Replace('\u00A0', ' ');
                    return normalizedText.Contains($"Precio total: {precioEsperado}", StringComparison.OrdinalIgnoreCase)
                        || normalizedText.Contains($"Total: {precioEsperado}", StringComparison.OrdinalIgnoreCase)
                        || (normalizedText.Contains("total", StringComparison.OrdinalIgnoreCase) && normalizedText.Contains(precioEsperado));
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine("Texto visible en pantalla al comprobar precio:\n" + _driver.FindElement(By.TagName("body")).Text);
                return false;
            }
        }

        public bool CheckMensajeSinMateriales(string mensajeEsperado)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            try
            {
                return wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains(mensajeEsperado));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public string GetMensajeError()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var el = d.FindElement(_mensajeErrorBy);
                if (!el.Displayed || string.IsNullOrWhiteSpace(el.Text))
                {
                    return null;
                }
                return el.Text;
            });
        }
    }
}
