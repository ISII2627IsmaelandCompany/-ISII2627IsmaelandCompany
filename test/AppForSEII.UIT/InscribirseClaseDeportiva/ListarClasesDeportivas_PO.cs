using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{
    public class ListarClasesDeportivas_PO : PageObject//page encargado de interactuar con la interfaz del select (CU4)
    {
        //localizadores de los filtros de búsqueda
        private By _tipoDeporteBy = By.Id("tipoDeporte");
        private By _monitorBy = By.Id("monitor");
        private By _fechaBy = By.Id("fecha");

        //localizadores del botón y las tablas
        private By _buscarClasesBy = By.Id("buscarClases");
        private By _tablaClasesBy = By.Id("tablaClases");
        private By _tablaCarritoBy = By.Id("tablaCarrito");

        //localizador del mensaje de error,  precio total y  boton para continuar con la inscripcion
        private By _mensajeErrorBy = By.Id("mensajeError");
        private By _precioTotalBy = By.XPath(
    "//strong[starts-with(normalize-space(.), 'Precio total:')]");
        private By _inscribirseBy = By.Id("inscribirse");
        //constructor que utiliza el navegador y las herramientas proporcionadas por la clase padre (pageobject)
        public ListarClasesDeportivas_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        //filtrar las clases deportivas por deporte y monitor y fecha
        public void FiltrarClases(
            string tipoDeporte, string monitor, DateTime? fecha = null)
        {   //esperamos a que aparezca el campo de busqueda
            WaitForBeingVisible(_tipoDeporteBy);
            //limpiamos los filtros
            _driver.FindElement(_tipoDeporteBy).Clear();
            _driver.FindElement(_tipoDeporteBy).SendKeys(tipoDeporte);

            _driver.FindElement(_monitorBy).Clear();
            _driver.FindElement(_monitorBy).SendKeys(monitor);

            //si se proporciona una fecha, rellenamos el calendario (la fecha es opcional)
            if (fecha.HasValue)
            {
                WaitForBeingVisible(_fechaBy);

                var calendario = _driver.FindElement(_fechaBy);
                //javaScipt para introducir la fecha sin depender del formato del navegador
                //evento change comunica el cambio al blazor
                ((IJavaScriptExecutor)_driver).ExecuteScript(
                    "arguments[0].value = arguments[1];" +
                    "arguments[0].dispatchEvent(new Event('change', {bubbles:true}));",
                    calendario,
                    fecha.Value.ToString("yyyy-MM-dd"));
            }
            //esperamos que el boton este habilitado y clickamos
            WaitForBeingClickable(_buscarClasesBy);
            _driver.FindElement(_buscarClasesBy).Click();
            //esperamos a que la api responda y actualice la tabla
            System.Threading.Thread.Sleep(2000);
        }
        //comprobamos las clases mostradas independientemente del orden
        public bool ComprobarListaClases(List<string[]> clasesEsperadas)
        {
            WaitForBeingVisible(_tablaClasesBy);

            //obtenemos las filas de la tabla y sus columnas
            var filas = _driver.FindElement(_tablaClasesBy)
                .FindElements(By.CssSelector("tbody tr"))
                .Select(f => f.FindElements(By.TagName("td"))
                    .Select(c => c.Text.Trim()).ToArray())
                .OrderBy(f => f[0]).ToList();

            //ordenamos también las clases esperadas por descripción
            var esperadas = clasesEsperadas
                .OrderBy(f => f[0]).ToList();

            //comprobamos el número de filas
            if (filas.Count != esperadas.Count)
                return false;

            //comprobamos los datos de cada clase
            for (int i = 0; i < esperadas.Count; i++)
            {
                if (!filas[i].Take(esperadas[i].Length)
                    .SequenceEqual(esperadas[i]))
                    return false;
            }

            return true;
        }
        //obtenemos el mensaje mostrado cuando no hay resultados
        public string ObtenerMensajeError()
        {
            WaitForBeingVisible(_mensajeErrorBy);

            return _driver.FindElement(_mensajeErrorBy).Text;
        }
        //añadimos una clase al carrito a partir de su descripcion
        public void AgregarClase(string descripcion)
        {
            WaitForBeingVisible(_tablaClasesBy);

            //obtenemos las filas de la tabla de clases
            var filas = _driver.FindElement(_tablaClasesBy)
                .FindElements(By.CssSelector("tbody tr"));

            //buscamos la fila correspondiente a la clase
            //la descripcion de la clase 
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            //localizamos y pulsamos el botón de añadir de esa clase
            fila.FindElement(
                By.CssSelector("button[id^='anadirClase_']")).Click();
        }
        //comprobamos las clases seleccionadas en el carrito coinciden con las esperadas
        public bool ComprobarCarrito(List<string[]> clasesEsperadas)
        {
            return CheckBodyTable(clasesEsperadas, _tablaCarritoBy);
        }
        //modificamos el número de plazas de una clase seleccionada
        public void CambiarPlazas(string descripcion, int plazas)
        {
            WaitForBeingVisible(_tablaCarritoBy);

            //buscamos la clase dentro del carrito y obtenemos las filas
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));
            //buscamos la clase que queremos modificar
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            //localizamos el desplegable de plazas mediante su id
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='plazas_']")));

            //seleccionamos el número de plazas
            selector.SelectByValue(plazas.ToString());
        }
        //comprobamos las opciones disponibles en el desplegable de plazas
        public bool ComprobarOpcionesPlazas(
            string descripcion, int maximoEsperado)
        {
            WaitForBeingVisible(_tablaCarritoBy);

            //obtenemos las filas del carrito
            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));

            //localizamos la clase seleccionada
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);

            //localizamos el desplegable de plazas
            var selector = new SelectElement(
                fila.FindElement(By.CssSelector("select[id^='plazas_']")));

            //obtenemos las opciones disponibles
            var opciones = selector.Options
                .Select(o => o.Text).ToList();

            //generamos las opciones esperadas
            var opcionesEsperadas = Enumerable.Range(1, maximoEsperado)
                .Select(n => n.ToString()).ToList();

            //comprobamos que las opciones coinciden
            return opciones.SequenceEqual(opcionesEsperadas);
        }

        //comprobamos el subtotal de una clase seleccionada se actualiza correctamente
        public bool ComprobarSubtotal(string descripcion, string subtotalEsperado)
        {   //establecemos una espera maxima de diez segundos
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));
            //si blazor actualiza un elemento , selenium vuelve a localizarlo
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));

            return wait.Until(driver =>
            {
                var filas = driver.FindElement(_tablaCarritoBy)
                    .FindElements(By.CssSelector("tbody tr"));

                var fila = filas.Single(f =>
                    f.FindElement(By.TagName("td")).Text == descripcion);

                var columnas = fila.FindElements(By.TagName("td"));
                //el subtotal se encuentra en la cuarta columna
                return columnas[3].Text == subtotalEsperado;
            });
        }
        //eliminamos una clase seleccionada del carrito
        public void EliminarClase(string descripcion)
        {
            WaitForBeingVisible(_tablaCarritoBy);

            var filas = _driver.FindElement(_tablaCarritoBy)
                .FindElements(By.CssSelector("tbody tr"));
            //localizamos la clase que queremos eliminar
            var fila = filas.Single(f =>
                f.FindElement(By.TagName("td")).Text == descripcion);
            //pulsamos el boton de eliminar correspondiente a esa clase
            fila.FindElement(
                By.CssSelector("button[id^='eliminarClase_']")).Click();
        }

        //comprobamos el precio total del carritoes  el esperado
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));
            //permitimos que selenium vuelva a buscar elemenots 
            //mientras blazor actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
                driver.FindElement(_precioTotalBy).Text.Trim()
                    == $"Precio total: {precioEsperado}");
        }
        //comprobamos si el botón Inscribirse está deshabilitado
        public bool ComprobarInscribirseDeshabilitado()
        {
            WaitForBeingVisible(_inscribirseBy);

            return !_driver.FindElement(_inscribirseBy).Enabled;
        }
        //comprobamos que no aparece la tabla de clases disponibles
        public bool ComprobarTablaClasesAusente()
        {
            return _driver.FindElements(_tablaClasesBy).Count == 0;
        }
        //pulsamos el botón Inscribirse para acceder al formulario Create
        public void PulsarInscribirse()
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException),
                typeof(ElementClickInterceptedException));

            returnClick();

            void returnClick()
            {
                wait.Until(driver =>
                {
                    var boton = driver.FindElement(_inscribirseBy);

                    if (!boton.Displayed || !boton.Enabled)
                        return false;

                    //centramos el botón en la ventana
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block: 'center'});",
                        boton);

                    boton.Click();

                    return true;
                });
            }
        }
        //obtenemos las plazas disponibles de una clase deportiva
        //obtenemos las plazas disponibles de una clase deportiva
        public int ObtenerPlazasDisponibles(string descripcion)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            //permitimos volver a localizar los elementos
            //cuando Blazor actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            int plazas = 0;

            wait.Until(driver =>
            {
                //buscamos la fila correspondiente a la clase
                var fila = driver.FindElement(By.Id("tablaClases"))
                    .FindElements(By.CssSelector("tbody tr"))
                    .FirstOrDefault(f =>
                        f.FindElements(By.TagName("td"))[0].Text
                            == descripcion);

                if (fila == null)
                    return false;

                //obtenemos las plazas disponibles
                var columnas = fila.FindElements(By.TagName("td"));

                return int.TryParse(columnas[6].Text, out plazas);
            });

            return plazas;
        }
    }
}