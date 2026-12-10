
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarPista
{
    // Clase que contiene las pruebas funcionales del CU1: Reservar pista.
    public class CUReservarPista_UIT : UC_UIT
    {
        // Page Object de la pantalla Select del CU1.
        private ListarPistas_PO listarPistas_PO;

        // Constructor que inicializa el navegador
        // y el Page Object de la pantalla Select.
        public CUReservarPista_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarPistas_PO =
                new ListarPistas_PO(_driver, _output);
        }

        // Precondición: iniciar sesión como cliente.
        private void Precondicion_Login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Pasos iniciales comunes para acceder a la pantalla Select.
        private void PasosIniciales()
        {
            // Iniciamos sesión como cliente.
            Precondicion_Login();

            // Esperamos un máximo de 30 segundos a que el enlace
            // del menú esté disponible.
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Si Blazor modifica el DOM o el elemento todavía no existe,
            // Selenium vuelve a intentar localizarlo.
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
            {
                try
                {
                    // Buscamos el enlace para acceder a las reservas de pistas.
                    var enlace = driver.FindElement(
                        By.LinkText("Reservar pistas"));

                    // Comprobamos que el enlace está visible y habilitado.
                    if (enlace.Displayed && enlace.Enabled)
                    {
                        enlace.Click();
                        return true;
                    }

                    return false;
                }
                // Si el elemento deja de pertenecer al documento,
                // Selenium vuelve a intentar localizarlo.
                catch (UnknownErrorException ex)
                    when (ex.Message.Contains(
                        "Node with given id does not belong to the document"))
                {
                    return false;
                }
            });

            // Comprobamos que hemos llegado a la pantalla Select.
            listarPistas_PO.WaitForBeingVisible(
                By.Id("tipoDeporte"));
        }

        // -------------------------
        // PRUEBAS FUNCIONALES DEL SELECT
        // -------------------------

        // UC1 - Flujo básico: comprobamos el listado inicial de pistas disponibles.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FB_ListadoInicial()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos las pistas esperadas según los datos del SeedData.
            var pistasEsperadas = new List<string[]>
            {
                new string[]
                {
                    "Pista de futbol",
                    "Futbol",
                    "22",
                    "15,00 €",
                    "1"
                },
                new string[]
                {
                    "Pista de tenis",
                    "Tenis",
                    "4",
                    "10,00 €",
                    "1"
                }
            };

            // Act: accedemos al Select y buscamos las pistas.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("", from, to);

            // Assert: comprobamos las pistas disponibles y sus datos.
            Assert.True(
                listarPistas_PO.ComprobarListaPistas(pistasEsperadas));
        }

        // UC1 - FA1: comprobamos que podemos filtrar las pistas por deporte.
        [Theory]
        [InlineData("Futbol", "Pista de futbol", "Futbol")]
        [InlineData("Tenis", "Pista de tenis", "Tenis")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA1_FiltrarPorDeporte(
            string filtroDeporte,
            string nombrePista,
            string deporte)
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos la pista esperada.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { nombrePista, deporte }
            };

            // Act: accedemos al Select y filtramos por deporte.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas(filtroDeporte, from, to);

            // Assert: comprobamos que aparece la pista esperada.
            Assert.True(
                listarPistas_PO.ComprobarListaPistas(pistasEsperadas));
        }

        // UC1 - FA1: comprobamos que podemos filtrar las pistas por fechas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA1_FiltrarPorFechas()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos las pistas esperadas para ese intervalo.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de futbol", "Futbol" },
                new string[] { "Pista de tenis", "Tenis" }
            };

            // Act: accedemos al Select y buscamos sin seleccionar deporte.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("", from, to);

            // Assert: comprobamos las pistas disponibles en el intervalo.
            Assert.True(
                listarPistas_PO.ComprobarListaPistas(pistasEsperadas));
        }

        // UC1 - FA1: comprobamos que se aplican conjuntamente
        // los filtros de deporte y fechas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA1_FiltrarCombinado()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos la pista esperada al aplicar ambos filtros.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de tenis", "Tenis" }
            };

            // Act: accedemos al Select y aplicamos los dos filtros.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Tenis", from, to);

            // Assert: comprobamos que solo aparece la pista esperada.
            Assert.True(
                listarPistas_PO.ComprobarListaPistas(pistasEsperadas));
        }

        // UC1 - FA1: comprobamos una búsqueda sin pistas disponibles.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA1_FiltrarSinResultados()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Act: buscamos un deporte cuya pista no tiene stock disponible.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Baloncesto", from, to);

            // Assert: comprobamos el mensaje de error.
            Assert.Equal(
                "No hay pistas disponibles con esos criterios.",
                listarPistas_PO.ObtenerMensajeError());
        }

        // UC1 - Flujo básico: comprobamos que podemos añadir una pista al carrito.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FB_AgregarPista()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos las pistas esperadas en el carrito.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de tenis" }
            };

            // Act: accedemos al Select, buscamos y añadimos la pista de tenis.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Tenis", from, to);
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Assert: comprobamos que aparece en el carrito.
            Assert.True(
                listarPistas_PO.ComprobarCarrito(pistasEsperadas));

            // Comprobamos que se actualiza el precio total.
            Assert.True(
                listarPistas_PO.ComprobarPrecioTotal("10,00 €"));
        }

        // UC1 - Flujo básico: comprobamos que podemos modificar
        // el número de personas sin alterar el precio de la pista.
        [Theory]
        [InlineData(2, "10,00 €")]
        [InlineData(3, "10,00 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FB_ModificarCantidad(
            int cantidad,
            string precioEsperado)
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Act: accedemos al Select, buscamos y añadimos la pista de tenis.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Tenis", from, to);
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Modificamos el número de personas.
            listarPistas_PO.CambiarCantidad(
                "Pista de tenis", cantidad);
            // Comprobamos que se ha actualizado el número de personas.
            Assert.True(
                listarPistas_PO.ComprobarCantidad(
                    "Pista de tenis", cantidad));
            // Assert: comprobamos que el precio total no cambia.
            Assert.True(
                listarPistas_PO.ComprobarPrecioTotal(precioEsperado));
        }

        // UC1 - Flujo básico: comprobamos que no se puede superar
        // el aforo máximo de la pista.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FB_LimitePersonas()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Act: accedemos al Select y buscamos la pista de tenis.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Tenis", from, to);

            // Añadimos la pista al carrito.
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Assert: comprobamos que las opciones de cantidad
            // van desde 1 hasta el aforo máximo de 4 personas.
            Assert.True(
                listarPistas_PO.ComprobarOpcionesCantidad(
                    "Pista de tenis", 4));
        }

        // UC1 - Flujo básico: comprobamos que podemos añadir varias pistas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FB_AgregarVariasPistas()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos las pistas esperadas en el carrito.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de futbol" },
                new string[] { "Pista de tenis" }
            };

            // Act: accedemos al Select y buscamos las pistas disponibles.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("", from, to);

            // Añadimos la pista de fútbol.
            listarPistas_PO.AgregarPista("Pista de futbol");

            // Añadimos la pista de tenis.
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Assert: comprobamos que aparecen las dos pistas en el carrito.
            Assert.True(
                listarPistas_PO.ComprobarCarrito(pistasEsperadas));

            // Comprobamos que el total es la suma de ambas pistas.
            Assert.True(
                listarPistas_PO.ComprobarPrecioTotal("25,00 €"));
        }

        // UC1 - FA: comprobamos que podemos eliminar una pista
        // cuando hay dos pistas en el carrito.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA_EliminarPista()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Definimos la pista que debe permanecer en el carrito.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de futbol" }
            };

            // Act: accedemos al Select y buscamos las pistas disponibles.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("", from, to);

            // Añadimos las dos pistas al carrito.
            listarPistas_PO.AgregarPista("Pista de futbol");
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Comprobamos el precio inicial de las dos pistas.
            Assert.True(
                listarPistas_PO.ComprobarPrecioTotal("25,00 €"));

            // Eliminamos la pista de tenis.
            listarPistas_PO.EliminarPista("Pista de tenis");

            // Assert: comprobamos que solo permanece la pista de fútbol.
            Assert.True(
                listarPistas_PO.ComprobarCarrito(pistasEsperadas));

            // Comprobamos que el precio total se actualiza.
            Assert.True(
                listarPistas_PO.ComprobarPrecioTotal("15,00 €"));
        }

        // UC1 - FA: comprobamos que el botón Reservar
        // se habilita al añadir una pista y se deshabilita al eliminarla.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA_CarritoVacio()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Accedemos al Select.
            PasosIniciales();

            // Comprobamos que inicialmente no podemos reservar.
            Assert.True(
                listarPistas_PO.ComprobarReservarDeshabilitado());

            // Buscamos y añadimos una pista al carrito.
            listarPistas_PO.FiltrarPistas("Tenis", from, to);
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Esperamos a que el botón Reservar esté disponible.
            listarPistas_PO.WaitForBeingClickable(
                By.Id("reservarPistas"));

            // Comprobamos que podemos reservar.
            Assert.True(
                listarPistas_PO.ComprobarReservarHabilitado());

            // Act: eliminamos la pista del carrito.
            listarPistas_PO.EliminarPista("Pista de tenis");

            // Assert: comprobamos que el carrito está vacío.
            Assert.True(
                listarPistas_PO.ComprobarCarritoVacio());

            // Comprobamos que el botón Reservar vuelve a estar deshabilitado.
            Assert.True(
                listarPistas_PO.ComprobarReservarDeshabilitado());
        }

        // UC1 - FA: comprobamos que podemos vaciar el carrito.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA_VaciarCarrito()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Accedemos al Select y buscamos las pistas disponibles.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("", from, to);

            // Añadimos las dos pistas al carrito.
            listarPistas_PO.AgregarPista("Pista de futbol");
            listarPistas_PO.AgregarPista("Pista de tenis");

            // Comprobamos que el carrito contiene las dos pistas.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de futbol" },
                new string[] { "Pista de tenis" }
            };

            Assert.True(
                listarPistas_PO.ComprobarCarrito(pistasEsperadas));

            // Act: pulsamos el botón para vaciar todo el carrito.
            listarPistas_PO.VaciarCarrito();

            // Assert: comprobamos que el carrito queda vacío.
            Assert.True(
                listarPistas_PO.ComprobarCarritoVacio());
                

            // Comprobamos que ya no se puede continuar con la reserva.
            Assert.True(
                listarPistas_PO.ComprobarReservarDeshabilitado());
        }

        //UC1_FA0_SinPistasDisponibles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_FA0_SinPistasDisponibles()
        {
            // Accedemos a la página de reservar pistas como Customer.
            PasosIniciales();

            // Comprobamos que se muestra el mensaje de que no hay pistas disponibles.
            Assert.Equal(
                "No hay pistas disponibles con esos criterios.",
                listarPistas_PO.ObtenerMensajeError());

            // Comprobamos que no se muestra la tabla de pistas.
            Assert.True(listarPistas_PO.ComprobarTablaPistasAusente());

            // Comprobamos que el botón Reservar está deshabilitado.
            Assert.True(listarPistas_PO.ComprobarReservarDeshabilitado());
        }
        // UC1 - Precondición: comprobamos que un usuario no autenticado no puede acceder a la reserva de pistas
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_12_SinAutenticacion()
        {
            // Act: intentamos acceder directamente a la página de reservar pistas.
            _driver.Navigate().GoToUrl(_URI + "reservas/pistas");

            // Assert: comprobamos que se redirige a la página de login.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            Assert.True(wait.Until(driver =>
                driver.Url.Contains("/Account/Login")));
        }
        
        // UC1_13 - Precondición: comprobamos que un usuario que no es Customer no puede acceder a la página de reservar pistas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_13_NoCustomer()
        {
            // Arrange: iniciamos sesión con Elena, que tiene el rol Administrator.
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            // Esperamos a que se complete la autenticación.
            wait.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            // Act: intentamos acceder a la página de reservar pistas.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas");

            // Assert: comprobamos que se deniega el acceso.
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            // Comprobamos que aparece el mensaje de acceso denegado.
            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }
    }
}