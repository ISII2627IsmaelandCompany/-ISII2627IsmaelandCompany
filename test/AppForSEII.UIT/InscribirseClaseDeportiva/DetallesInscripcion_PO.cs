using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{
    //page object encargado de interactuar con la interfaz del Details (cu4)
    public class DetallesInscripcion_PO : PageObject
    {
        public DetallesInscripcion_PO(//constructor  que utiliza el navegador y las  herramientas proporcionadas por la clase padre pageobject
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        //comprobamos los datos personales y generales de la inscripción
        public bool ComprobarDetallesInscripcion(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono,
            int idInscripcion,
            DateTime fechaInscripcion,
            string metodoPago,
            int totalPlazas,
            string precioTotal)
        {
            //establecemos una espera maxima de diez segundos
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            //permitimos que Selenium vuelva a localizar los elementos
            // mientras Blazor actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));
            //repetimos las comprobaciones hasta que coincidan 
            //los datos mostrados con los esperados
            return wait.Until(driver =>
            {
                bool resultado = true;

                //comprobamos los datos personales
                resultado = resultado &&
                    driver.FindElement(By.Id("nombre")).Text == nombre;

                resultado = resultado &&
                    driver.FindElement(By.Id("apellidos")).Text == apellidos;

                resultado = resultado &&
                    driver.FindElement(By.Id("dni")).Text == dni;

                resultado = resultado &&
                    driver.FindElement(By.Id("email")).Text == email;

                resultado = resultado &&
                    driver.FindElement(By.Id("telefono")).Text == telefono;

                //comprobamos los datos generales de la inscripción por id
                resultado = resultado &&
                    driver.FindElement(By.Id("idInscripcion")).Text
                        == idInscripcion.ToString();
                //comprobamos la fecha con el mismo formato del razor
                resultado = resultado &&
                    driver.FindElement(By.Id("fechaInscripcion")).Text
                        == fechaInscripcion.ToString("dd/MM/yyyy");
                //comprobamos el metodo de pago utilizado
                resultado = resultado &&
                    driver.FindElement(By.Id("metodoPago")).Text == metodoPago;

                //comprobamos el número total de plazas 
                resultado = resultado &&
                    driver.FindElement(By.Id("totalPlazas")).Text
                        == totalPlazas.ToString();
                //comprobamos el precio total de la inscripcion
                resultado = resultado &&
                    driver.FindElement(By.Id("precioTotal")).Text
                        == precioTotal;
                //devolvemos true si todos los datos coinciden
                return resultado;
            });
        }

        //comprobamos que las clases inscritas coinciden
        //con las clases esperadas
        public bool ComprobarClasesInscritas(
            List<string[]> clasesEsperadas)
        {
            //establecemos una espera maxima de diez segundos
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            //volvemos a localizar los elementos si Blazor
            //actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
            {
                return CheckBodyTable(
                    clasesEsperadas, By.Id("tablaClasesInscritas"));
            });
        }
        //obtenemos el mensaje mostrado cuando no se pueden
        // consultar los detalles de una inscripción
        public string ObtenerMensajeError()
        {   //establecemos  una espera maxima de diez segundos
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            //volvemos a localizar el elemento si Blazor actualiza el DOM
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            return wait.Until(driver =>
            {   //localizamos el elemento que contiene  el mensaje de error
                var elemento = driver.FindElement(By.Id("mensajeError"));

                //esperamos a que el mensaje sea visible y tenga contenido
                if (!elemento.Displayed)
                    return null;
                //recuperamos el texto mostrado en la interfaz
                string mensaje = elemento.Text;
                //si el mensaje esta vacio seguimos esperando
                //en caso contrario devolvemos su contenido
                return string.IsNullOrWhiteSpace(mensaje)
                    ? null
                    : mensaje;
            });
        }
    }
}