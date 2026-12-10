
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarPista
{
    // Page Object encargado de interactuar con la pantalla Create del CU1.
    public class CrearReserva_PO : PageObject
    {
        // Localizadores de los datos personales del cliente.
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        // Localizador de la tabla de pistas seleccionadas.
        private By _tablaPistasBy = By.Id("tablaPistasSeleccionadas");

        // Localizador del precio total de la reserva.
        private By _precioTotalBy = By.Id("precioTotal");

        // Localizador del desplegable del método de pago.
        private By _metodoPagoBy = By.Id("metodoPago");

        // Localizadores de los botones.
        private By _modificarPistasBy = By.Id("modificarPistas");
        private By _guardarReservaBy = By.Id("guardarReserva");

        // Localizadores de los mensajes de error.
        private By _erroresValidacionBy = By.Id("erroresValidacion");
        private By _mensajeErrorBy = By.Id("mensajeError");

        // Constructor que inicializa el Page Object.
        public CrearReserva_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprobamos que los datos personales del cliente
        // coinciden con los datos esperados.
        public bool ComprobarDatosCliente(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono)
        {
            // Esperamos a que se muestren los datos del cliente.
            WaitForBeingVisible(_nombreBy);

            // Comprobamos los datos personales.
            return _driver.FindElement(_nombreBy).Text == nombre
                && _driver.FindElement(_apellidosBy).Text == apellidos
                && _driver.FindElement(_dniBy).Text == dni
                && _driver.FindElement(_emailBy).Text == email
                && _driver.FindElement(_telefonoBy).Text == telefono;
        }

        // Comprobamos que las pistas seleccionadas
        // aparecen correctamente en la tabla.
        public bool ComprobarPistasSeleccionadas(
            List<string[]> pistasEsperadas)
        {
            // Esperamos a que aparezca la tabla.
            WaitForBeingVisible(_tablaPistasBy);

            // Comprobamos el contenido de la tabla.
            return CheckBodyTable(pistasEsperadas, _tablaPistasBy);
        }

        // Comprobamos que el precio total de la reserva es correcto.
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            // Esperamos a que aparezca el precio total.
            WaitForBeingVisible(_precioTotalBy);

            // Comparamos el precio mostrado con el esperado.
            return _driver.FindElement(_precioTotalBy).Text.Trim()
                == precioEsperado;
        }

        // Introducimos las observaciones de una pista concreta.
        public void RellenarObservaciones(
            int idPista, string observaciones)
        {
            // Localizamos el campo de observaciones de esa pista.
            var observacionesBy =
                By.Id("observaciones_" + idPista);

            // Esperamos a que el campo esté visible.
            WaitForBeingVisible(observacionesBy);

            // Borramos el contenido anterior e introducimos las observaciones.
            var campo = _driver.FindElement(observacionesBy);
            campo.Clear();
            campo.SendKeys(observaciones);
        }

        // Comprobamos que las observaciones de una pista
        // contienen el texto esperado.
        public bool ComprobarObservaciones(
            int idPista, string observacionesEsperadas)
        {
            // Localizamos el campo de observaciones.
            var observacionesBy =
                By.Id("observaciones_" + idPista);

            // Esperamos a que aparezca el campo.
            WaitForBeingVisible(observacionesBy);

            // Comprobamos el valor introducido.
            return _driver.FindElement(observacionesBy)
                .GetAttribute("value") == observacionesEsperadas;
        }

        // Seleccionamos el método de pago de la reserva.
        public void SeleccionarMetodoPago(string metodoPago)
        {
            // Esperamos a que aparezca el desplegable.
            WaitForBeingVisible(_metodoPagoBy);

            // Obtenemos el desplegable.
            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));

            // Seleccionamos el método de pago indicado.
            selector.SelectByText(metodoPago);
        }

        // Comprobamos que el método de pago seleccionado es correcto.
        public bool ComprobarMetodoPago(string metodoEsperado)
        {
            // Esperamos a que aparezca el desplegable.
            WaitForBeingVisible(_metodoPagoBy);

            // Obtenemos el desplegable.
            var selector = new SelectElement(
                _driver.FindElement(_metodoPagoBy));

            // Comprobamos la opción seleccionada.
            return selector.SelectedOption.Text == metodoEsperado;
        }

        // Pulsamos el botón para volver al Select
        // y modificar las pistas seleccionadas.
        public void PulsarModificarPistas()
        {
            // Esperamos a que el botón esté disponible.
            WaitForBeingClickable(_modificarPistasBy);

            // Pulsamos el botón.
            _driver.FindElement(_modificarPistasBy).Click();
        }

        // Pulsamos el botón para guardar la reserva.
        public void PulsarGuardar()
        {
            // Esperamos a que el botón esté disponible.
            WaitForBeingClickable(_guardarReservaBy);

            // Pulsamos el botón.
            _driver.FindElement(_guardarReservaBy).Click();
        }

        // Obtenemos el mensaje de error mostrado en la página.
        public string ObtenerMensajeError()
        {
            // Esperamos a que aparezca el mensaje.
            WaitForBeingVisible(_mensajeErrorBy);

            // Devolvemos el texto del mensaje.
            return _driver.FindElement(_mensajeErrorBy).Text;
        }

        // Obtenemos los errores de validación del formulario.
        public string ObtenerErroresValidacion()
        {
            // Esperamos a que aparezca el resumen de validación.
            WaitForBeingVisible(_erroresValidacionBy);

            // Devolvemos los errores mostrados.
            return _driver.FindElement(_erroresValidacionBy).Text;
        }

        // Comprobamos que, después de guardar la reserva,
        // se navega a la pantalla Details con un identificador válido.
        public bool ComprobarReservaCreada()
        {
            // Esperamos un máximo de 30 segundos a que termine el guardado.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Comprobamos que la URL corresponde al Details
            // y contiene un identificador de reserva válido.
            return wait.Until(driver =>
            {
                var url = new Uri(driver.Url);

                return url.AbsolutePath == "/reservas/pistas/detalles"
                    && url.Query.StartsWith("?id=")
                    && int.TryParse(
                        url.Query.Substring(4), out int id)
                    && id > 0;
            });
        }
    }
}
