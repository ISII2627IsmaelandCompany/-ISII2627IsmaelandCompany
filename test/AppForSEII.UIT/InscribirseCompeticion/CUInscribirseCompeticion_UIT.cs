
using System;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.InscribirseCompeticion
{
    // Pruebas funcionales del caso de uso CU3.
    public class CUInscribirseCompeticion_UIT : UC_UIT
    {
        private ListarCompeticiones_PO listarCompeticiones_PO;

        // Inicializamos el navegador y el PageObject del listado.
        public CUInscribirseCompeticion_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarCompeticiones_PO =
                new ListarCompeticiones_PO(_driver, _output);
        }

        // Precondición: iniciar sesión como cliente.
        private void Precondicion_Login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // UC3_10: comprobar que no se puede continuar
        // cuando el carrito está vacío.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_10_CarritoVacio_InscribirseDeshabilitado()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            // Esperamos a que termine la autenticación.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Permitimos reintentar si Blazor actualiza el DOM.
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Act: accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            // Esperamos a que aparezca la tabla.
            // Si Blazor actualiza el DOM, Selenium vuelve a buscarla.
            wait.Until(driver =>
            {
                var tabla = driver.FindElement(
                    By.Id("tablaCompeticiones"));

                return tabla.Displayed;
            });

            // Assert: sin competiciones seleccionadas,
            // el botón Inscribirse debe estar deshabilitado.
            Assert.True(
                listarCompeticiones_PO.InscribirseEstaDeshabilitado(),
                "El botón Inscribirse debería estar deshabilitado " +
                "cuando el carrito está vacío.");
        }
        // UC3_7: filtrar competiciones por lugar.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_7_FiltrarPorLugar()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Act: filtramos por el Pabellón Universitario.
            listarCompeticiones_PO.FiltrarCompeticiones(
                "Pabellón Universitario", "");

            // Assert: solo debe aparecer el torneo de baloncesto
            // y debe pertenecer al lugar seleccionado.
            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorLugar(
                    "Pabellón Universitario",
                    "Torneo de Baloncesto UCLM"),
                "El filtro por lugar no ha devuelto únicamente la competición esperada.");
        }
        // UC3_8: comprobar el filtro por tipo de deporte.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_8_FiltrarPorTipoDeporte()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Buscamos las competiciones del deporte Baloncesto.
            listarCompeticiones_PO.FiltrarCompeticiones("", "Baloncesto");

            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorTipoDeporte(
                    "Baloncesto",
                    "Torneo de Baloncesto UCLM"),
                "El filtro por tipo de deporte no ha devuelto únicamente la competición esperada.");
        }

        // UC3_9: comprobar que se puede eliminar una competición
        // del carrito sin eliminar las demás.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_9_EliminarCompeticionDelCarrito()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Comprobamos que las dos están inicialmente en el carrito.
            string carritoInicial =
                listarCompeticiones_PO.ObtenerContenidoCarrito();

            Assert.Contains("Torneo de Baloncesto UCLM", carritoInicial);
            Assert.Contains("Torneo de Futbol UCLM", carritoInicial);

            // Eliminamos únicamente la competición de baloncesto.
            listarCompeticiones_PO.EliminarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Comprobamos que baloncesto ha desaparecido
            // y fútbol continúa en el carrito.
            string carritoFinal =
                listarCompeticiones_PO.ObtenerContenidoCarrito();

            Assert.DoesNotContain("Torneo de Baloncesto UCLM", carritoFinal);
            Assert.Contains("Torneo de Futbol UCLM", carritoFinal);
        }

        // UC3_6: comprobar el comportamiento cuando no hay
        // competiciones disponibles con los criterios indicados.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_6_NingunaCompeticionDisponible()
        {
            Precondicion_Login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            _driver.Navigate().GoToUrl(_URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Buscamos un lugar que no existe para obtener cero resultados.
            listarCompeticiones_PO.FiltrarCompeticiones(
                "Lugar inexistente para la prueba",
                "");

            // Comprobamos que aparece el mensaje de que no hay resultados.
            Assert.Equal(
                "No hay competiciones disponibles con esos criterios.",
                listarCompeticiones_PO.ObtenerMensajeError());
        }

        // Comprueba que, después de crear una inscripción,
        // se muestran correctamente todos sus detalles.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void ConsultarDetallesTrasCrearInscripcion()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos una competición al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Seleccionamos el método de pago.
            var metodoPago = new SelectElement(
                _driver.FindElement(By.Id("metodoPago")));

            metodoPago.SelectByText("Tarjeta");

            // Introducimos los datos del pago.
            _driver.FindElement(By.Id("datosPago"))
                .SendKeys("Tarjeta terminada en 1234");

            // Guardamos la inscripción.
            _driver.FindElement(By.Id("guardarInscripcion")).Click();

            // Esperamos a que la aplicación navegue a Details.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Creamos el PageObject de la página Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos los datos personales.
            Assert.Equal("Peter", detallesPO.ObtenerNombre());
            Assert.Equal("Jackson", detallesPO.ObtenerApellidos());
            Assert.Equal("00000001R", detallesPO.ObtenerDNI());
            Assert.Equal("peter@uclm.es", detallesPO.ObtenerEmail());
            Assert.Equal("600000003", detallesPO.ObtenerTelefono());

            // Comprobamos los datos de la inscripción.
            Assert.True(detallesPO.SeMuestranLosDetalles());

            Assert.True(
                int.Parse(detallesPO.ObtenerIdInscripcion()) > 0);

            // Comprobamos que se muestra la fecha de inscripción.
            Assert.False(
                string.IsNullOrWhiteSpace(detallesPO.ObtenerFechaInscripcion()),
                "No se ha mostrado la fecha de inscripción.");

            Assert.Equal(
                "Tarjeta",
                detallesPO.ObtenerMetodoPago());

            // Comprobamos la competición inscrita.
            string competiciones =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Pabellón Universitario", competiciones);
            // Comprobamos que se muestra la fecha de la competición.
            Assert.Contains(
                DateTime.Now.ToString("dd/MM/yyyy"), competiciones);

            Assert.Contains(
                "Sin observaciones", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "15", detallesPO.ObtenerPrecioTotal());
            // Comprobamos el precio individual de la competición.
            Assert.Contains(
                "15,00", detallesPO.ObtenerPrecioCompeticion());
        }

        // Comprobamos que se muestra un error al consultar
        // una inscripción que no existe.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void ConsultarInscripcionInexistente()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            // Act: consultamos un identificador que no existe.
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/competiciones/detalles?id=999999");

            // Esperamos a que aparezca el mensaje de error.
            // Esperamos a que aparezca el mensaje y obtenemos su texto.
            string mensajeError = wait.Until(driver =>
            {
                try
                {
                    var elemento = driver.FindElement(By.Id("mensajeError"));

                    return elemento.Displayed ? elemento.Text : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });

            // Comprobamos el mensaje esperado.
            Assert.Equal(
                "No existe la inscripción o no tienes autorización para consultarla.",
                mensajeError);
        }

        // UC3_1: crear una inscripción mediante Bizum
        // seleccionando varias competiciones.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_1_BizumVariasCompeticiones()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario Create.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Comprobamos que aparecen las dos competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Torneo de Futbol UCLM", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "27,50", crearPO.ObtenerPrecioTotal());

            // Seleccionamos Bizum.
            crearPO.SeleccionarMetodoPago("Bizum");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago Bizum de prueba");


            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();


            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos de la inscripción.
            wait.Until(driver =>
                driver.FindElements(By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos el método de pago.
            Assert.Equal(
                "Bizum", detallesPO.ObtenerMetodoPago());

            // Comprobamos que aparecen las dos competiciones.
            string competicionesInscritas =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                competicionesInscritas);

            Assert.Contains(
                "Torneo de Futbol UCLM",
                competicionesInscritas);

            // Comprobamos el precio total de la inscripción.
            Assert.Contains(
                "27,50", detallesPO.ObtenerPrecioTotal());
        }


        // UC3_2: crear una inscripción mediante Efectivo.
        // Seleccionando varias competiciones.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_2_EfectivoVariasCompeticiones()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario Create.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Comprobamos que aparecen las dos competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Torneo de Futbol UCLM", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "27,50", crearPO.ObtenerPrecioTotal());

            // Seleccionamos Efectivo.
            crearPO.SeleccionarMetodoPago("Efectivo");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago en efectivo de prueba");

            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos de la inscripción.
            wait.Until(driver =>
                driver.FindElements(By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos el método de pago.
            Assert.Equal(
                "Efectivo", detallesPO.ObtenerMetodoPago());

            // Comprobamos que aparecen las dos competiciones.
            string competicionesInscritas =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                competicionesInscritas);

            Assert.Contains(
                "Torneo de Futbol UCLM",
                competicionesInscritas);

            // Comprobamos el precio total de la inscripción.
            Assert.Contains(
                "27,50", detallesPO.ObtenerPrecioTotal());
        }


        // UC3_2: crear una inscripción mediante Efectivo
        // seleccionando varias competiciones.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_3_TarjetaVariasCompeticiones()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario Create.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Comprobamos que aparecen las dos competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Torneo de Futbol UCLM", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "27,50", crearPO.ObtenerPrecioTotal());

            // Seleccionamos Tarjeta.
            crearPO.SeleccionarMetodoPago("Tarjeta");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago con tarjeta de prueba");

            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos de la inscripción.
            wait.Until(driver =>
                driver.FindElements(By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos el método de pago.
            Assert.Equal(
                "Tarjeta", detallesPO.ObtenerMetodoPago());

            // Comprobamos que aparecen las dos competiciones.
            string competicionesInscritas =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                competicionesInscritas);

            Assert.Contains(
                "Torneo de Futbol UCLM",
                competicionesInscritas);

            // Comprobamos el precio total de la inscripción.
            Assert.Contains(
                "27,50", detallesPO.ObtenerPrecioTotal());
        }


        // UC3_4: crear una inscripción mediante Transferencia
        // seleccionando varias competiciones.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_4_TransferenciaVariasCompeticiones()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario Create.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Comprobamos que aparecen las dos competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Torneo de Futbol UCLM", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "27,50", crearPO.ObtenerPrecioTotal());

            // Seleccionamos Transferencia.
            crearPO.SeleccionarMetodoPago("Transferencia");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago en transferencia de prueba");

            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos de la inscripción.
            wait.Until(driver =>
                driver.FindElements(By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos el método de pago.
            Assert.Equal(
                "Transferencia", detallesPO.ObtenerMetodoPago());

            // Comprobamos que aparecen las dos competiciones.
            string competicionesInscritas =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                competicionesInscritas);

            Assert.Contains(
                "Torneo de Futbol UCLM",
                competicionesInscritas);

            // Comprobamos el precio total de la inscripción.
            Assert.Contains(
                "27,50", detallesPO.ObtenerPrecioTotal());
        }

        // UC3_5: crear una inscripción mediante Metalico
        // seleccionando varias competiciones.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_5_MetalicoVariasCompeticiones()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Continuamos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario Create.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Comprobamos que aparecen las dos competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM", competiciones);

            Assert.Contains(
                "Torneo de Futbol UCLM", competiciones);

            // Comprobamos el precio total.
            Assert.Contains(
                "27,50", crearPO.ObtenerPrecioTotal());

            // Seleccionamos Metálico.
            crearPO.SeleccionarMetodoPago("Metalico");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago en metálico de prueba");

            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos de la inscripción.
            wait.Until(driver =>
                driver.FindElements(By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos el método de pago.
            Assert.Equal(
                "Metalico", detallesPO.ObtenerMetodoPago());

            // Comprobamos que aparecen las dos competiciones.
            string competicionesInscritas =
                detallesPO.ObtenerCompeticionesInscritas();

            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                competicionesInscritas);

            Assert.Contains(
                "Torneo de Futbol UCLM",
                competicionesInscritas);

            // Comprobamos el precio total de la inscripción.
            Assert.Contains(
                "27,50", detallesPO.ObtenerPrecioTotal());
        }
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_11_FaltaMetodoPago()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Accedemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Introducimos los datos del pago.
            // No seleccionamos ningún método de pago.
            crearPO.IntroducirDatosPago(
                "Datos de pago para la prueba");

            // Act: intentamos guardar la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que aparezca el mensaje de error.
            wait.Until(driver =>
                driver.FindElements(By.Id("mensajeError")).Count > 0 &&
                driver.FindElement(By.Id("mensajeError")).Displayed);

            // Assert: comprobamos que se exige seleccionar un método.
            Assert.Equal(
                "Debes seleccionar un método de pago.",
                crearPO.ObtenerMensajeError());

            // Comprobamos que seguimos en el formulario.
            Assert.Contains(
                "/incripciones/competiciones/crear",
                _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_12_FaltanDatosDelPago()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos dos competiciones al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Accedemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Seleccionamos Bizum.
            crearPO.SeleccionarMetodoPago("Bizum");

            // Dejamos los datos del pago vacíos.
            // Act: intentamos guardar la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que Blazor muestre el error de validación.
            wait.Until(driver =>
                !string.IsNullOrWhiteSpace(
                    driver.FindElement(By.Id("erroresValidacion")).Text));

            // Comprobamos que se exige introducir los datos del pago.
            Assert.Contains(
                "DatosPago",
                crearPO.ObtenerErroresValidacion());


            // Comprobamos que seguimos en el formulario.
            Assert.Contains(
                "/incripciones/competiciones/crear",
                _driver.Url);
        }

        // UC3_13: crear una inscripción dejando vacías
        // las observaciones sobre problemas físicos.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_13_ObservacionesFisicasVacias()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos una competición al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Accedemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Dejamos las observaciones físicas vacías.
            // No escribimos nada en el campo problemasFisicos.

            // Seleccionamos Bizum.
            crearPO.SeleccionarMetodoPago("Bizum");

            // Introducimos los datos del pago.
            crearPO.IntroducirDatosPago(
                "Pago Bizum de prueba");

            // Guardamos la inscripción.
            crearPO.PulsarGuardarInscripcion();

            // Esperamos a que se cargue la página de detalles.
            wait.Until(driver =>
                driver.Url.Contains(
                    "/inscripciones/competiciones/detalles?id="));

            // Esperamos a que Blazor muestre los datos.
            wait.Until(driver =>
                driver.FindElements(
                    By.Id("metodoPago")).Count > 0 &&
                driver.FindElement(
                    By.Id("metodoPago")).Displayed);

            // Creamos el PageObject de Details.
            var detallesPO = new DetallesInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos que aparece la competición.
            Assert.Contains(
                "Torneo de Baloncesto UCLM",
                detallesPO.ObtenerCompeticionesInscritas());

            // Comprobamos que las observaciones están vacías.
            Assert.Contains(
                "Sin observaciones",
                detallesPO.ObtenerCompeticionesInscritas());

            // Comprobamos el método de pago.
            Assert.Equal(
                "Bizum",
                detallesPO.ObtenerMetodoPago());
        }

        // UC3_14: modificar las competiciones conservando los datos introducidos.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_14_ModificarCompeticionesConservandoDatos()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos dos competiciones.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Futbol UCLM");

            // Accedemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Introducimos los datos del pago.
            crearPO.SeleccionarMetodoPago("Bizum");

            crearPO.IntroducirDatosPago(
                "Pago Bizum de prueba");

            // Volvemos al listado para modificar las competiciones.
            crearPO.PulsarModificarCompeticiones();

            wait.Until(driver =>
                driver.Url.Contains("/incripciones/competiciones")
                && !driver.Url.Contains("/crear"));

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos una tercera competición.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Tenis UCLM");

            // Volvemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Comprobamos que se conservan las tres competiciones.
            string competiciones =
                crearPO.ObtenerCompeticionesSeleccionadas();

            Assert.Contains("Torneo de Baloncesto UCLM", competiciones);
            Assert.Contains("Torneo de Futbol UCLM", competiciones);
            Assert.Contains("Torneo de Tenis UCLM", competiciones);

            // Comprobamos que se conserva el método de pago.
            Assert.Equal("Bizum", crearPO.ObtenerMetodoPago());

            // Comprobamos que se conservan los datos del pago.
            Assert.Equal(
                "Pago Bizum de prueba",
                crearPO.ObtenerDatosPago());
        }


        // UC3_15: comprobar que no se puede añadir dos veces
        // la misma competición al carrito.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_15_AgregarCompeticionDuplicada()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: añadimos Baloncesto UCLM al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Esperamos a que Blazor actualice el botón.
            wait.Until(driver =>
                listarCompeticiones_PO.CompeticionEstaAnadida(
                    "Torneo de Baloncesto UCLM"));

            // Assert: el carrito debe contenerla una sola vez.
            Assert.Equal(
                1,
                listarCompeticiones_PO.ContarCompeticionEnCarrito(
                    "Torneo de Baloncesto UCLM"));

            // Comprobamos que el botón ya no permite añadirla.
            Assert.True(
                listarCompeticiones_PO.CompeticionEstaAnadida(
                    "Torneo de Baloncesto UCLM"));
        }

        // UC3_16: aplicar simultáneamente los filtros de lugar y deporte.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_16_FiltrarPorLugarYTipoDeporte()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Act: aplicamos los dos filtros a la vez.
            listarCompeticiones_PO.FiltrarCompeticiones(
                "Pabellón Universitario",
                "Baloncesto");

            // Assert: debe aparecer únicamente la competición esperada.
            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorLugar(
                    "Pabellón Universitario",
                    "Torneo de Baloncesto UCLM"));

            Assert.True(
                listarCompeticiones_PO.ComprobarFiltroPorTipoDeporte(
                    "Baloncesto",
                    "Torneo de Baloncesto UCLM"));
        }


        // UC3_17: comprobar que los datos del perfil del cliente
        // aparecen correctamente en el formulario de inscripción.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_17_DatosPerfilClienteCorrectos()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticiones")).Displayed);

            // Añadimos una competición al carrito.
            listarCompeticiones_PO.AgregarCompeticion(
                "Torneo de Baloncesto UCLM");

            // Accedemos al formulario de inscripción.
            listarCompeticiones_PO.PulsarInscribirse();

            wait.Until(driver =>
                driver.FindElement(
                    By.Id("tablaCompeticionesSeleccionadas")).Displayed);

            // Creamos el PageObject del formulario.
            var crearPO = new CrearInscripcion_PO(
                _driver, _output);

            // Assert: comprobamos que los datos del perfil aparecen.
            Assert.Equal("Peter", crearPO.ObtenerNombre());
            Assert.Equal("Jackson", crearPO.ObtenerApellidos());
            Assert.False(string.IsNullOrWhiteSpace(crearPO.ObtenerDNI()));
            Assert.Equal("peter@uclm.es", crearPO.ObtenerEmail());
            Assert.False(string.IsNullOrWhiteSpace(crearPO.ObtenerTelefono()));
        }
        // Comprobamos que se muestra un error cuando el identificador no es válido.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_18_ConsultarInscripcionConIdInvalido()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            // Act: consultamos con un identificador igual a cero.
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/competiciones/detalles?id=0");

            // Esperamos a que aparezca el mensaje y obtenemos su texto.
            string mensajeError = wait.Until(driver =>
            {
                try
                {
                    var elemento = driver.FindElement(By.Id("mensajeError"));

                    return elemento.Displayed ? elemento.Text : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });

            // Comprobamos el mensaje esperado.
            Assert.Equal(
                "El identificador de la inscripción no es válido.",
                mensajeError);
        }


        // UC3_19: comprobar que no se muestran competiciones
        // cuando todas se encuentran sin plazas disponibles.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_19_CompeticionSinPlazasDisponibles()
        {
            // Arrange: iniciamos sesión como cliente.
            Precondicion_Login();

            WebDriverWait wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Esperamos a que termine la autenticación.
            wait.Until(driver =>
                driver.FindElement(
                    By.LinkText("peter@uclm.es")).Displayed);

            // Accedemos al listado de competiciones.
            _driver.Navigate().GoToUrl(
                _URI + "incripciones/competiciones");

            // Esperamos a que aparezca el mensaje de que no hay competiciones.
            wait.Until(driver =>
            {
                try
                {
                    return driver.FindElement(By.Id("mensajeError")).Text ==
                        "No hay competiciones disponibles con esos criterios.";
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });

            // Assert: comprobamos el mensaje esperado.
            Assert.Equal(
                "No hay competiciones disponibles con esos criterios.",
                _driver.FindElement(By.Id("mensajeError")).Text);

            // Comprobamos que no se muestra ninguna tabla de competiciones.
            Assert.Empty(
                _driver.FindElements(By.Id("tablaCompeticiones")));
        }




    }
}
