
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.ReservarPista
{
    // Page Object encargado de interactuar con la pantalla Details del CU1.
    public class DetallesReserva_PO : PageObject
    {
        // Constructor que recibe el driver y el sistema de salida de las pruebas.
        public DetallesReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba los datos personales y generales de la reserva.
        public void ComprobarDetallesReserva(
            string nombre,
            string apellidos,
            string dni,
            string email,
            string telefono,
            int idReserva,
            string fechaReserva,
            string metodoPago,
            string precioTotal,
            string totalPersonas)
        {
            // Esperamos a que los datos de la reserva estén cargados.
            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(d =>
                d.FindElement(By.Id("nombre")).Displayed &&
                d.FindElement(By.Id("idReserva")).Displayed &&
                d.FindElement(By.Id("precioTotal")).Displayed);

            // Comprobamos los datos personales del cliente.
            Assert.Equal(nombre,
                _driver.FindElement(By.Id("nombre")).Text);

            Assert.Equal(apellidos,
                _driver.FindElement(By.Id("apellidos")).Text);

            Assert.Equal(dni,
                _driver.FindElement(By.Id("dni")).Text);

            Assert.Equal(email,
                _driver.FindElement(By.Id("email")).Text);

            Assert.Equal(telefono,
                _driver.FindElement(By.Id("telefono")).Text);

            // Comprobamos los datos generales de la reserva.
            Assert.Equal(idReserva.ToString(),
                _driver.FindElement(By.Id("idReserva")).Text);

            Assert.Equal(fechaReserva,
                _driver.FindElement(By.Id("fechaReserva")).Text);

            Assert.Equal(metodoPago,
                _driver.FindElement(By.Id("metodoPago")).Text);

            Assert.Equal(precioTotal,
                _driver.FindElement(By.Id("precioTotal")).Text);

            Assert.Equal(totalPersonas,
                _driver.FindElement(By.Id("totalReservas")).Text);
        }

        // Comprueba las pistas que forman parte de la reserva.
        public void ComprobarPistasReservadas(List<string[]> pistasEsperadas)
        {
            // Utilizamos el método común para comprobar el contenido de la tabla.
        Assert.True(CheckBodyTable(
            pistasEsperadas,
            By.Id("tablaPistasReservadas")));
        }

        // Obtiene el mensaje de error que aparece en la pantalla Details.
        public string ObtenerMensajeError()
        {
            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que el mensaje esté visible y tenga contenido.
            return wait.Until(d =>
            {
                var elemento = d.FindElement(By.Id("mensajeError"));

                if (elemento.Displayed &&
                    !string.IsNullOrWhiteSpace(elemento.Text))
                {
                    return elemento.Text;
                }

                return null;
            });
        }
    }
}
