using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{
    public class ListarClasesDeportivas_PO : PageObject
    {
        // Localizadores de los filtros de búsqueda
        private By _tipoDeporteBy = By.Id("tipoDeporte");
        private By _monitorBy = By.Id("monitor");
        private By _fechaBy = By.Id("fecha");

        // Localizadores del botón y las tablas
        private By _buscarClasesBy = By.Id("buscarClases");
        private By _tablaClasesBy = By.Id("tablaClases");
        private By _tablaCarritoBy = By.Id("tablaCarrito");

        // Localizador del mensaje de error
        private By _mensajeErrorBy = By.Id("mensajeError");
        private By _precioTotalBy = By.XPath(
    "//strong[starts-with(normalize-space(.), 'Precio total:')]");
        private By _inscribirseBy = By.Id("inscribirse");
        public ListarClasesDeportivas_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        // Filtrar las clases deportivas por deporte y monitor
        public void FiltrarClases(
            string tipoDeporte, string monitor, DateTime? fecha = null)
        {
            WaitForBeingVisible(_tipoDeporteBy);

            _driver.FindElement(_tipoDeporteBy).Clear();
            _driver.FindElement(_tipoDeporteBy).SendKeys(tipoDeporte);

            _driver.FindElement(_monitorBy).Clear();
            _driver.FindElement(_monitorBy).SendKeys(monitor);

            // Si se proporciona una fecha, rellenamos el calendario
            if (fecha.HasValue)
            {
                WaitForBeingVisible(_fechaBy);

                var calendario = _driver.FindElement(_fechaBy);

                ((IJavaScriptExecutor)_driver).ExecuteScript(
                    "arguments[0].value = arguments[1];" +
                    "arguments[0].dispatchEvent(new Event('change', {bubbles:true}));",
                    calendario,
                    fecha.Value.ToString("yyyy-MM-dd"));
            }

            WaitForBeingClickable(_buscarClasesBy);
            _driver.FindElement(_buscarClasesBy).Click();

            System.Threading.Thread.Sleep(2000);
        }
        // Comprobamos que las clases mostradas coinciden con las esperadas
        public bool ComprobarListaClases(List<string[]> clasesEsperadas)
        {
            return CheckBodyTable(clasesEsperadas, _tablaClasesBy);
        }
        // Obtenemos el mensaje mostrado cuando no hay resultados
        public string ObtenerMensajeError()
        {
            WaitForBeingVisible(_mensajeErrorBy);

            return _driver.FindElement(_mensajeErrorBy).Text;
        }
        // Añadimos una clase al carrito a partir de su descripción
        public void AgregarClase(string descripcion)
        {
            WaitForBeingVisible(_tablaClasesBy);

            // Obtenemos las filas de la tabla de clases
            var filas = _driver.FindElement(_tablaClasesBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Buscamos la fila correspondiente a la clase
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            // Pulsamos el botón de añadir de esa clase
            fila.FindElement(
                By.CssSelector("button[id^='anadirClase_']")).Click();
        }
        // Comprobamos las clases seleccionadas en el carrito
        public bool ComprobarCarrito(List<string[]> clasesEsperadas)
        {
            return CheckBodyTable(clasesEsperadas, _tablaCarritoBy);
        }
        // Modificamos el número de plazas de una clase seleccionada
        public void CambiarPlazas(string descripcion, int plazas)
        {
            WaitForBeingVisible(_tablaCarritoBy);

            // Buscamos la clase dentro del carrito
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            // Localizamos el desplegable de plazas
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='plazas_']")));

            // Seleccionamos el número de plazas
            selector.SelectByValue(plazas.ToString());
        }
        // Comprobamos el subtotal de una clase seleccionada
        public bool ComprobarSubtotal(string descripcion, string subtotalEsperado)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));

            return wait.Until(driver =>
            {
                var filas = driver.FindElement(_tablaCarritoBy)
                    .FindElements(By.CssSelector("tbody tr"));

                var fila = filas.Single(f =>
                    f.FindElement(By.TagName("td")).Text == descripcion);

                var columnas = fila.FindElements(By.TagName("td"));

                return columnas[3].Text == subtotalEsperado;
            });
        }
        // Eliminamos una clase seleccionada del carrito
        public void EliminarClase(string descripcion)
        {
            WaitForBeingVisible(_tablaCarritoBy);

            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            fila.FindElement(
                By.CssSelector("button[id^='eliminarClase_']")).Click();
        }

        // Comprobamos el precio total del carrito
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
                driver.FindElement(_precioTotalBy).Text.Trim()
                    == $"Precio total: {precioEsperado}");
        }
        // Comprobamos si el botón Inscribirse está deshabilitado
        public bool ComprobarInscribirseDeshabilitado()
        {
            WaitForBeingVisible(_inscribirseBy);

            return !_driver.FindElement(_inscribirseBy).Enabled;
        }
        // Comprobamos que no aparece la tabla de clases disponibles
        public bool ComprobarTablaClasesAusente()
        {
            return _driver.FindElements(_tablaClasesBy).Count == 0;
        }
    }
}