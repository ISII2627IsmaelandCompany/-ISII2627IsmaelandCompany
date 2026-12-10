
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarPista
{
    // Page Object encargado de interactuar con la pantalla Select del CU1.
    public class ListarPistas_PO : PageObject
    {
        // Localizadores de los filtros de búsqueda.
        private By _tipoDeporteBy = By.Id("tipoDeporte");
        private By _fechaDesdeBy = By.Id("fechaDesde");
        private By _fechaHastaBy = By.Id("fechaHasta");

        // Localizadores del botón de búsqueda y de la tabla de resultados.
        private By _buscarPistasBy = By.Id("buscarPistas");
        private By _tablaPistasBy = By.Id("tablaPistas");

        // Localizadores del mensaje de error y de la tabla del carrito.
        private By _mensajeErrorBy = By.Id("mensajeError");
        private By _tablaCarritoBy = By.Id("tablaCarrito");

        // Localizador del precio total del carrito.
        private By _precioTotalBy = By.XPath(
            "//strong[starts-with(normalize-space(.), 'Precio total:')]");

        // Localizadores de los botones del carrito.
        private By _reservarPistasBy = By.Id("reservarPistas");
        private By _vaciarCarritoBy = By.Id("vaciarCarrito");

        // Constructor que recibe el navegador y las herramientas de la clase padre.
        public ListarPistas_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Filtramos las pistas por deporte y por intervalo de fechas.
        public void FiltrarPistas(
            string tipoDeporte,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            // Esperamos a que aparezca el filtro de deporte.
            WaitForBeingVisible(_tipoDeporteBy);

            // Limpiamos el filtro anterior e introducimos el deporte.
            var deporte = _driver.FindElement(_tipoDeporteBy);
            deporte.Clear();
            deporte.SendKeys(tipoDeporte);

            // Localizamos los campos de fecha.
            var desde = _driver.FindElement(_fechaDesdeBy);
            var hasta = _driver.FindElement(_fechaHastaBy);

            // Introducimos las fechas o dejamos los campos vacíos.
            // Utilizamos JavaScript para asignar el valor a los inputs date.
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].value = arguments[1];" +
                "arguments[0].dispatchEvent(new Event('change', {bubbles:true}));",
                desde,
                fechaDesde.HasValue
                    ? fechaDesde.Value.ToString("yyyy-MM-dd")
                    : "");

            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].value = arguments[1];" +
                "arguments[0].dispatchEvent(new Event('change', {bubbles:true}));",
                hasta,
                fechaHasta.HasValue
                    ? fechaHasta.Value.ToString("yyyy-MM-dd")
                    : "");

            // Esperamos a que el botón esté disponible y buscamos las pistas.
            WaitForBeingClickable(_buscarPistasBy);
            _driver.FindElement(_buscarPistasBy).Click();

            // Damos tiempo a que la API responda y Blazor actualice la tabla.
            System.Threading.Thread.Sleep(2000);
        }

        // Comprobamos las pistas mostradas, independientemente de su orden.
        public bool ComprobarListaPistas(List<string[]> pistasEsperadas)
        {
            // Esperamos a que aparezca la tabla de resultados.
            WaitForBeingVisible(_tablaPistasBy);

            // Obtenemos las filas y el texto de sus columnas.
            var filas = _driver.FindElement(_tablaPistasBy)
                .FindElements(By.CssSelector("tbody tr"))
                .Select(f => f.FindElements(By.TagName("td"))
                    .Select(c => c.Text.Trim()).ToArray())
                .OrderBy(f => f[0])
                .ToList();

            // Ordenamos también las pistas esperadas por nombre.
            var esperadas = pistasEsperadas
                .OrderBy(f => f[0])
                .ToList();

            // Comprobamos que coincida el número de pistas.
            if (filas.Count != esperadas.Count)
                return false;

            // Comprobamos los datos esperados de cada fila.
            for (int i = 0; i < esperadas.Count; i++)
            {
                if (!filas[i].Take(esperadas[i].Length)
                    .SequenceEqual(esperadas[i]))
                    return false;
            }

            return true;
        }

        // Obtenemos el mensaje mostrado cuando la búsqueda no devuelve resultados.
        public string ObtenerMensajeError()
        {
            WaitForBeingVisible(_mensajeErrorBy);

            return _driver.FindElement(_mensajeErrorBy).Text;
        }

        // Añadimos una pista al carrito utilizando su nombre.
        public void AgregarPista(string nombrePista)
        {
            // Esperamos a que aparezca la tabla de pistas.
            WaitForBeingVisible(_tablaPistasBy);

            // Obtenemos las filas de la tabla.
            var filas = _driver.FindElement(_tablaPistasBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Buscamos la fila cuya primera columna contiene el nombre de la pista.
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // Pulsamos el botón Añadir de esa pista.
            fila.FindElement(
                By.CssSelector("button[id^='anadirPista_']")).Click();
        }

        // Comprobamos que las pistas del carrito coinciden con las esperadas.
        public bool ComprobarCarrito(List<string[]> pistasEsperadas)
        {
            return CheckBodyTable(pistasEsperadas, _tablaCarritoBy);
        }

        // Modificamos la cantidad de personas de una pista del carrito.
        public void CambiarCantidad(string nombrePista, int cantidad)
        {
            // Esperamos a que aparezca la tabla del carrito.
            WaitForBeingVisible(_tablaCarritoBy);

            // Obtenemos las filas del carrito.
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Localizamos la pista que queremos modificar.
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // Localizamos el desplegable correspondiente a esa pista.
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='cantidad_']")));

            // Seleccionamos el número de personas.
            selector.SelectByValue(cantidad.ToString());
        }

        // Comprobamos que la cantidad de personas de una pista coincide con la cantidad seleccionada.
        public bool ComprobarCantidad(
            string nombrePista, int cantidadEsperada)
        {
            // Esperamos a que aparezca la tabla del carrito.
            WaitForBeingVisible(_tablaCarritoBy);

            // Obtenemos las filas del carrito.
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Localizamos la pista que queremos comprobar.
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // Localizamos el desplegable de cantidad.
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='cantidad_']")));

            // Comprobamos que el valor seleccionado es el esperado.
            return selector.SelectedOption.GetAttribute("value")
                == cantidadEsperada.ToString();
        }
        // Comprobamos las opciones disponibles en el desplegable de personas.
        public bool ComprobarOpcionesCantidad(
            string nombrePista, int aforoMaximoEsperado)
        {
            // Esperamos a que aparezca la tabla del carrito.
            WaitForBeingVisible(_tablaCarritoBy);

            // Obtenemos las filas del carrito.
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Localizamos la pista seleccionada.
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // Localizamos su desplegable de cantidad.
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='cantidad_']")));

            // Obtenemos los valores de las opciones.
            var opciones = selector.Options
                .Select(o => o.GetAttribute("value"))
                .ToList();

            // Generamos las opciones esperadas desde 1 hasta el aforo.
            var opcionesEsperadas = Enumerable.Range(1, aforoMaximoEsperado)
                .Select(n => n.ToString())
                .ToList();

            // Comprobamos que las opciones coincidan.
            return opciones.SequenceEqual(opcionesEsperadas);
        }

        // Comprobamos que el precio de una pista sea el esperado.
        public bool ComprobarPrecioPista(
            string nombrePista, string precioEsperado)
        {
            // Esperamos a que aparezca el carrito.
            WaitForBeingVisible(_tablaCarritoBy);

            // Buscamos la fila de la pista.
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // El precio se encuentra en la tercera columna (índice 2).
            var columnas = fila.FindElements(By.TagName("td"));

            return columnas[2].Text.Trim() == precioEsperado;
        }

        // Eliminamos una pista seleccionada del carrito.
        public void EliminarPista(string nombrePista)
        {
            // Esperamos a que aparezca la tabla del carrito.
            WaitForBeingVisible(_tablaCarritoBy);

            // Obtenemos las filas del carrito.
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            // Localizamos la pista que queremos eliminar.
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == nombrePista);

            // Pulsamos el botón Eliminar de esa pista.
            fila.FindElement(
                By.CssSelector("button[id^='eliminarPista_']")).Click();
        }

        // Comprobamos que el precio total del carrito sea el esperado.
// Comprobamos que el precio total del carrito sea el esperado.
public bool ComprobarPrecioTotal(string precioEsperado)
{
    // Creamos una espera explícita de hasta 30 segundos.
    var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

    // Ignoramos estos errores mientras esperamos la actualización de Blazor.
    wait.IgnoreExceptionTypes(
        typeof(StaleElementReferenceException),
        typeof(NoSuchElementException));

    // Esperamos hasta que aparezca el precio total esperado.
    return wait.Until(driver =>
    {
        // Buscamos el elemento que contiene el precio total.
        var elementos = driver.FindElements(_precioTotalBy);

        // Si todavía no aparece, seguimos esperando.
        if (elementos.Count == 0)
            return false;

        // Obtenemos el texto actual del precio.
        var precioActual = elementos[0].Text.Trim();

        // Comprobamos si contiene el precio esperado.
        return precioActual.Contains(
            $"Precio total: {precioEsperado}");
    });
}


        // Comprobamos si el botón Reservar está deshabilitado.

        // Comprobamos si el botón Reservar está deshabilitado.
        public bool ComprobarReservarDeshabilitado()
        {
            // Esperamos hasta que el botón esté deshabilitado.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Ignoramos posibles cambios del DOM mientras Blazor actualiza la pantalla.
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Comprobamos que el botón existe, está visible y está deshabilitado.
            return wait.Until(driver =>
            {
                var boton = driver.FindElement(_reservarPistasBy);

                return boton.Displayed && !boton.Enabled;
            });
        }

        // Comprobamos que la tabla de pistas disponibles no aparece.
        public bool ComprobarTablaPistasAusente()
        {
            return _driver.FindElements(_tablaPistasBy).Count == 0;
        }

        // Comprobamos que la tabla del carrito no aparece.
        // Esto sucede cuando el carrito está vacío.
     
        // Comprobamos que la tabla del carrito desaparece cuando está vacío.
        public bool ComprobarCarritoVacio()
        {
            // Esperamos hasta que la tabla deje de aparecer en la página.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Ignoramos posibles cambios del DOM mientras Blazor actualiza la pantalla.
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));

            // La comprobación termina cuando ya no existe la tabla.
            return wait.Until(driver =>
                driver.FindElements(_tablaCarritoBy).Count == 0);
        }

        // Comprobamos que el botón Reservar esté habilitado.
        public bool ComprobarReservarHabilitado()
        {
            WaitForBeingVisible(_reservarPistasBy);

            return _driver.FindElement(_reservarPistasBy).Enabled;
        }

        // Vaciamos todas las pistas seleccionadas del carrito.
        public void VaciarCarrito()
        {
            WaitForBeingClickable(_vaciarCarritoBy);

            _driver.FindElement(_vaciarCarritoBy).Click();
        }
    }
}