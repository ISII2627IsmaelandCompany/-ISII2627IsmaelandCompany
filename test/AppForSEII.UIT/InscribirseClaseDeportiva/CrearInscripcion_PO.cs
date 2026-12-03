using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{   //pageobject encargado de interactuar con la interfaz del create(cu4)
    public class CrearInscripcion_PO : PageObject
    {
        //localizadores de los datos personales del cliente
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        //localizadores de las clases y el precio total
        private By _tablaClasesBy = By.Id("tablaClasesSeleccionadas");
        private By _precioTotalBy = By.Id("precioTotal");

        //localizadores de los datos del pago
        private By _metodoPagoBy = By.Id("metodoPago");
        private By _datosPagoBy = By.Id("datosPago");

        //localizadores de los botones
        private By _modificarClasesBy = By.Id("modificarClases");
        private By _guardarInscripcionBy = By.Id("guardarInscripcion");

        //localizadores de los errores
        private By _erroresValidacionBy = By.Id("erroresValidacion");
        private By _mensajeErrorBy = By.Id("mensajeError");
        //constructor que utiliza el navegador y las herramientas
        //proporcionadas por la clase padre pageobject
        public CrearInscripcion_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        //comprobamos que los datos personales mostrados coinciden
        //con los datos del cliente que ha iniciado sesión
        public bool ComprobarDatosCliente(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono)
        {   //esperamos a  que se carguen los datos del cliente
            WaitForBeingVisible(_nombreBy);
            //comprobamos cada dato mostrado  con  su valor esperado
            return _driver.FindElement(_nombreBy).Text == nombre
                && _driver.FindElement(_apellidosBy).Text == apellidos
                && _driver.FindElement(_dniBy).Text == dni
                && _driver.FindElement(_emailBy).Text == email
                && _driver.FindElement(_telefonoBy).Text == telefono;
        }
        //comprobamos que las clases seleccionadas coinciden
        //con las clases esperadas
        public bool ComprobarClasesSeleccionadas(
            List<string[]> clasesEsperadas)
        {
            WaitForBeingVisible(_tablaClasesBy);
            //utilizamos el metodo heredado de pageobject
            //para comprobar el contenido de la tabla
            return CheckBodyTable(clasesEsperadas, _tablaClasesBy);
        }

        //comprobamos que el precio total de la inscripción es correcto
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotalBy);
            //obtenemos el precio mostrado y eliminamos  espacios
            //al principio  y al  final antes de compararlo
            return _driver.FindElement(_precioTotalBy).Text.Trim()
                == precioEsperado;
        }
        //rellenamos los datos del pago de la inscripcion
        public void RellenarDatosPago(
            string metodoPago, string datosPago)
        {
            WaitForBeingVisible(_metodoPagoBy);

            //creamos un SelectElement para interactuar con el desplegable
            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));
            //seleccionamos el metodo de pago por su texto
            selector.SelectByText(metodoPago);

            //limpiamos el campo e introducimos los datos del pago
            _driver.FindElement(_datosPagoBy).Clear();
            _driver.FindElement(_datosPagoBy).SendKeys(datosPago);
        }

        //pulsamos el botón para guardar la inscripción
        public void PulsarGuardar()
        {   //esperamos a que el boton esté habilidato
            WaitForBeingClickable(_guardarInscripcionBy);
            _driver.FindElement(_guardarInscripcionBy).Click();
        }

        //obtenemos el mensaje de validación del formulario
        public string ObtenerErrorValidacion()
        {   //esperamos a que aparezcan los errores de validacion
            WaitForBeingVisible(_erroresValidacionBy);

            return _driver.FindElement(_erroresValidacionBy).Text;
        }
        //introducimos las observaciones de una clase concreta
        public void RellenarObservaciones(
            int claseId, string observaciones)
        {   //localizamos el campo mediante el identificador de la clase
            var observacionesBy = By.Id("observaciones_" + claseId);

            WaitForBeingVisible(observacionesBy);
            //limpiamos el campo e introducimos los datos del pago
            _driver.FindElement(observacionesBy).Clear();
            _driver.FindElement(observacionesBy).SendKeys(observaciones);
        }

        //volvemos al Select para modificar las clases
        public void PulsarModificarClases()
        {
            WaitForBeingClickable(_modificarClasesBy);
            _driver.FindElement(_modificarClasesBy).Click();
        }

        //comprobamos que se conservan los datos del pago
        //despues de  volver al create
        public bool ComprobarDatosPago(
            string metodoEsperado, string datosEsperados)
        {
            WaitForBeingVisible(_metodoPagoBy);

            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));
            //comprobamos la opción seleccionada en el desplegable
            //y el valor introducido en el campo de datos del pago
            return selector.SelectedOption.Text == metodoEsperado
                && _driver.FindElement(_datosPagoBy)
                    .GetAttribute("value") == datosEsperados;
        }

        //comprobamos que se conservan las observaciones
        //de una clase despues de modificar  la seleccion
        public bool ComprobarObservaciones(
            int claseId, string observacionesEsperadas)
        {   //localizamos las observaciones de la clase correspondiente
            var observacionesBy = By.Id("observaciones_" + claseId);

            WaitForBeingVisible(observacionesBy);
            //obtenemos el valor introducido en  el campo
            //y lo comparamos con las observaciones  esperadas
            return _driver.FindElement(observacionesBy)
                .GetAttribute("value") == observacionesEsperadas;
        }
        //comprobamos que despues de guardar la inscripcion se navega al Details de la inscripción creada
        public bool ComprobarInscripcionCreada()
        {   //esperamos un maximo de 30 segundos a que finalice 
            //el guardado y se produzca la navegacion
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
            {   //obtnemos la  url actual del navegador
                var url = new Uri(driver.Url);
                //comprobamos que estamos en details y que la url
                //contiene un id de inscripcion valida
                return url.AbsolutePath == "/inscripciones/clases/detalles"
                    && url.Query.StartsWith("?id=")
                    && int.TryParse(url.Query.Substring(4), out int id)
                    && id > 0;
            });
        }
    }
}