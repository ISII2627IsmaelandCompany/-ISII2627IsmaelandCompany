
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarPista
{
    // Clase que contiene las pruebas funcionales del CU1: Reservar pista.
    public class CUReservarPista_UIT : UC_UIT
    {
        // Page Object de la pantalla Selec, Detailsy Create del CU1.
        private ListarPistas_PO listarPistas_PO;
        private CrearReserva_PO crearReserva_PO;
        private DetallesReserva_PO detallesReserva_PO;

        // Constructor que inicializa el navegador
        // y los Page Objects de las pantallas Select y Create.
        public CUReservarPista_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarPistas_PO =
                new ListarPistas_PO(_driver, _output);

            crearReserva_PO =
                new CrearReserva_PO(_driver, _output);

            detallesReserva_PO =
                 new DetallesReserva_PO(_driver, _output);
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

//  *****Pasos iniciales comunes para acceder a la pantalla Create.****/
private void PasosInicialesCreate()
{
    // Accedemos a la pantalla Select como Customer.
    PasosIniciales();

    // Definimos el intervalo de fechas de búsqueda.
    var from = DateTime.Today.AddDays(1);
    var to = DateTime.Today.AddDays(2);

    // Buscamos las pistas de tenis disponibles.
    listarPistas_PO.FiltrarPistas("Tenis", from, to);

    // Añadimos la pista de tenis al carrito.
    listarPistas_PO.AgregarPista("Pista de tenis");

    // Esperamos a que el botón Reservar esté disponible.
    listarPistas_PO.WaitForBeingClickable(
        By.Id("reservarPistas"));

    // Pulsamos el botón para acceder al Create.
    _driver.FindElement(By.Id("reservarPistas")).Click();

    // Esperamos a que se carguen los datos del cliente
    // en la pantalla Create.
    crearReserva_PO.WaitForBeingVisible(
        By.Id("nombre"));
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

        // UC1_31 - Flujo básico: comprobamos que no se puede superar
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

//**********************************************************************
//PRUEBAS CREATE *******************************************************
//**********************************************************************

        // UC1_14 - Flujo básico: comprobamos que aparecen
        // los datos personales del cliente en la pantalla Create.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_14_DatosClienteCreate()
        {
            // Arrange y Act: accedemos al Create con una pista seleccionada.
            PasosInicialesCreate();

            // Assert: comprobamos que aparecen los datos del cliente
            // que ha iniciado sesión.
            Assert.True(
                crearReserva_PO.ComprobarDatosCliente(
                    "Peter",
                    "Jackson",
                    "00000001R",
                    "peter@uclm.es",
                    "600000003"));
        }


        // UC1_15 - Flujo básico: comprobamos que aparecen
        // las pistas seleccionadas y el precio total en Create.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_15_PistasSeleccionadasCreate()
        {
            // Arrange y Act: accedemos al Create con una pista de tenis seleccionada.
            PasosInicialesCreate();

            // Definimos los datos esperados de la pista seleccionada.
            var pistasEsperadas = new List<string[]>
            {
                new string[]
                {
                    "Pista de tenis",
                    "Tenis",
                    "1",
                    "10,00 €"
                }
            };

            // Assert: comprobamos que la pista aparece correctamente en la tabla.
            Assert.True(
                crearReserva_PO.ComprobarPistasSeleccionadas(pistasEsperadas));

            // Comprobamos que el precio total de la reserva es correcto.
            Assert.True(
                crearReserva_PO.ComprobarPrecioTotal("10,00 €"));
        }


        // UC1_16 - Flujo básico: comprobamos que podemos introducir
        // observaciones para una pista en la pantalla Create.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_16_ObservacionesCreate()
        {
            // Arrange y Act: accedemos al Create con una pista seleccionada.
            PasosInicialesCreate();

            // Definimos las observaciones que queremos introducir.
            string observaciones = "Necesitamos vestuario.";

            // Introducimos las observaciones en la pista de tenis.
            crearReserva_PO.RellenarObservaciones(3, observaciones);

            // Assert: comprobamos que las observaciones se han introducido correctamente.
            Assert.True(
                crearReserva_PO.ComprobarObservaciones(3, observaciones));
        }


        // UC1_17 - Flujo básico: comprobamos que podemos seleccionar
        // un método de pago en la pantalla Create.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_17_MetodoPagoCreate()
        {
            // Arrange y Act: accedemos al Create con una pista seleccionada.
            PasosInicialesCreate();

            // Seleccionamos un método de pago.
            crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

            // Assert: comprobamos que el método de pago seleccionado es correcto.
            Assert.True(
                crearReserva_PO.ComprobarMetodoPago("Tarjeta"));
        }



        // UC1_18 - Flujo alternativo: comprobamos que se conservan
        // los datos introducidos al volver al Select y modificar las pistas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_18_ConservarDatosCreate()
        {
            // Arrange y Act: accedemos al Create con una pista de tenis.
            PasosInicialesCreate();

            // Introducimos observaciones para la pista de tenis.
            string observaciones = "Necesitamos vestuario.";
            crearReserva_PO.RellenarObservaciones(3, observaciones);

            // Seleccionamos el método de pago.
            crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

            // Volvemos al Select para modificar las pistas.
            crearReserva_PO.PulsarModificarPistas();

            // Esperamos a que aparezca la pantalla Select.
            listarPistas_PO.WaitForBeingVisible(By.Id("tipoDeporte"));

            // Definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Buscamos las pistas disponibles.
            listarPistas_PO.FiltrarPistas("", from, to);

            // Añadimos también la pista de fútbol.
            listarPistas_PO.AgregarPista("Pista de futbol");

            // Volvemos al Create.
            listarPistas_PO.WaitForBeingClickable(By.Id("reservarPistas"));
            _driver.FindElement(By.Id("reservarPistas")).Click();

            // Esperamos a que se carguen los datos del formulario Create.
            crearReserva_PO.WaitForBeingVisible(By.Id("nombre"));

            // Assert: comprobamos que se conserva el método de pago.
            Assert.True(
                crearReserva_PO.ComprobarMetodoPago("Tarjeta"));

            // Comprobamos que se conservan las observaciones de tenis.
            Assert.True(
                crearReserva_PO.ComprobarObservaciones(3, observaciones));

            // Comprobamos que siguen apareciendo las dos pistas seleccionadas.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de tenis", "Tenis", "1", "10,00 €" },
                new string[] { "Pista de futbol", "Futbol", "1", "15,00 €" }
            };

            Assert.True(
                crearReserva_PO.ComprobarPistasSeleccionadas(pistasEsperadas));

            // Comprobamos que el precio total se ha actualizado a 25 euros.
            Assert.True(
                crearReserva_PO.ComprobarPrecioTotal("25,00 €"));
        }


        // UC1_19 - Flujo básico: comprobamos que podemos guardar
        // una reserva utilizando distintos métodos de pago. ANTES DE HACER CADA UNO HAY QUE EJECUTAR EL .SQL DE RESTAURAR O LIMPIAR
        [Theory]
        [InlineData("Bizum")]
        [InlineData("Efectivo")]
        [InlineData("Tarjeta")]
        [InlineData("Transferencia")]
        [InlineData("Metalico")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_19_GuardarReservaCreate(string metodoPago)
        {
            // Arrange y Act: accedemos al Create con una pista de tenis.
            PasosInicialesCreate();

            // Seleccionamos el método de pago indicado.
            crearReserva_PO.SeleccionarMetodoPago(metodoPago);

            // Guardamos la reserva.
            crearReserva_PO.PulsarGuardar();

            // Assert: comprobamos que se navega a Details
            // con un identificador de reserva válido.
            Assert.True(
                crearReserva_PO.ComprobarReservaCreada());
        }

        // UC1_20 - Flujo básico: comprobamos que podemos guardar
        // una reserva con varias pistas seleccionadas. HAY QUE EJECUTAR EL .SQL DE RESTAURAR O LIMPIAR
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_20_GuardarVariasPistas()
        {
            // Arrange y Act: accedemos al Create con una pista de tenis.
            PasosInicialesCreate();

            // Volvemos al Select para añadir otra pista.
            crearReserva_PO.PulsarModificarPistas();

            // Esperamos a que aparezca la pantalla Select.
            listarPistas_PO.WaitForBeingVisible(By.Id("tipoDeporte"));

            // Definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);

            // Buscamos las pistas disponibles.
            listarPistas_PO.FiltrarPistas("", from, to);

            // Añadimos la pista de fútbol.
            listarPistas_PO.AgregarPista("Pista de futbol");

            // Volvemos al Create.
            listarPistas_PO.WaitForBeingClickable(By.Id("reservarPistas"));
            _driver.FindElement(By.Id("reservarPistas")).Click();

            // Esperamos a que aparezcan los datos del cliente.
            crearReserva_PO.WaitForBeingVisible(By.Id("nombre"));

            // Comprobamos que aparecen las dos pistas seleccionadas.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de tenis", "Tenis", "1", "10,00 €" },
                new string[] { "Pista de futbol", "Futbol", "1", "15,00 €" }
            };

            Assert.True(
                crearReserva_PO.ComprobarPistasSeleccionadas(pistasEsperadas));

            // Comprobamos que el precio total es de 25 euros.
            Assert.True(
                crearReserva_PO.ComprobarPrecioTotal("25,00 €"));

            // Seleccionamos un método de pago válido.
            crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

            // Guardamos la reserva.
            crearReserva_PO.PulsarGuardar();

            // Assert: comprobamos que se navega a Details
            // con un identificador de reserva válido.
            Assert.True(
                crearReserva_PO.ComprobarReservaCreada());
        }
        
        // UC1_23 - Precondición: comprobamos que un usuario no autenticado
        // no puede acceder a la pantalla de creación de reservas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_23_CreateSinAutenticacion()
        {
            // Act: intentamos acceder directamente a la página de creación de reservas.
            _driver.Navigate().GoToUrl(_URI + "reservas/pistas/crear");

            // Assert: comprobamos que se redirige a la página de login.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            Assert.True(wait.Until(driver =>
                driver.Url.Contains("/Account/Login")));
        }

        // UC1_24 - Precondición: comprobamos que un usuario que no es Customer
        // no puede acceder a la pantalla de creación de reservas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_24_CreateNoCustomer()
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

            // Act: intentamos acceder a la página de creación de reservas.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/crear");

            // Assert: comprobamos que se deniega el acceso.
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            // Comprobamos que aparece el mensaje de acceso denegado.
            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }
    
//***********************************************************
//PRUEBAS DEL DETAILS    ************************************
//***********************************************************

            //La 21 Y 22 en principio son del create, pero necesitaba crear el details para hacerlas
        // UC1_21 - Guardar observaciones
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_21_GuardarObservaciones()
        {
            // Preparamos la pantalla Create con una pista de tenis.
            PasosInicialesCreate();

            // Introducimos las observaciones de la pista.
            crearReserva_PO.RellenarObservaciones(
                3, "Necesitamos vestuario.");

            // Seleccionamos el método de pago.
            crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

            // Guardamos la reserva.
            crearReserva_PO.PulsarGuardar();

            // Comprobamos que se ha navegado a Details con un ID válido.
            Assert.True(crearReserva_PO.ComprobarReservaCreada());

            // Comprobamos que las observaciones se han guardado correctamente.
            detallesReserva_PO.ComprobarPistasReservadas(
                new List<string[]>
                {
                    new string[]
                    {
                        "Pista de tenis",
                        "Tenis",
                        "1",
                        "Necesitamos vestuario."
                    }
                });
        }

        //UC1_22 – Procesar carrito
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_22_ProcesarCarrito()
        {
            // Preparamos la pantalla Create con una pista de tenis.
            PasosInicialesCreate();

            // Seleccionamos el método de pago.
            crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

            // Guardamos la reserva.
            crearReserva_PO.PulsarGuardar();

            // Comprobamos que se ha navegado a Details con un ID válido.
            Assert.True(crearReserva_PO.ComprobarReservaCreada());
            // Volvemos a la pantalla Select.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas");

            // Comprobamos que el carrito está vacío.
            Assert.True(listarPistas_PO.ComprobarCarritoVacio());

            // Comprobamos que el botón de reservar está deshabilitado.
            Assert.True(listarPistas_PO.ComprobarReservarDeshabilitado());
        }


    
        // UC1_25 – DetallesReserva: comprobar que un cliente puede consultar
        // una reserva existente y que aparecen correctamente sus datos
        // personales, los datos generales y las pistas reservadas.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_25_DetallesReserva()
        {
        // Iniciamos sesión con el cliente Peter.
        Precondicion_Login();
    // Esperamos a que se complete el inicio de sesión.
    var espera = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(30));

    espera.IgnoreExceptionTypes(
        typeof(StaleElementReferenceException),
        typeof(NoSuchElementException));

    espera.Until(driver =>
        driver.FindElements(By.LinkText("peter@uclm.es")).Any(elemento =>
            elemento.Displayed));

    // Accedemos a los detalles de la reserva existente.
    _driver.Navigate().GoToUrl(
        _URI + "reservas/pistas/detalles?id=1");

    // Esperamos a que se carguen los detalles.
    detallesReserva_PO.WaitForBeingVisible(By.Id("nombre"));

            // Comprobamos los datos personales y generales de la reserva.
            detallesReserva_PO.ComprobarDetallesReserva(
                "Peter",
                "Jackson",
                "00000001R",
                "peter@uclm.es",
                "600000003",
                1,
                "02/11/2026",
                "Tarjeta",
                "27,00 €",
                "3");

            // Comprobamos las pistas que forman parte de la reserva.
            detallesReserva_PO.ComprobarPistasReservadas(
                new List<string[]>
                {
                    new string[]
                    {
                        "Pista de baloncesto",
                        "Baloncesto",
                        "2",
                        "Reserva para entrenamiento de baloncesto"
                    },
                    new string[]
                    {
                        "Pista de futbol",
                        "Futbol",
                        "1",
                        "Reserva para partido de futbol"
                    }
                });
        }
        //UC1_26 – Identificador cero
        [Fact]
        public void UC1_26_Details_IdCero()
        {
            // Iniciamos sesión con Peter.
            Precondicion_Login();

            // Accedemos a Details con un identificador igual a cero.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/detalles?id=0");

            // Comprobamos el mensaje de error.
            Assert.Equal(
                "El identificador de la reserva no es válido",
                detallesReserva_PO.ObtenerMensajeError());
        }

        //UC1_27 – Identificador negativo
        [Fact]
        public void UC1_27_Details_IdNegativo()
        {
            // Iniciamos sesión con Peter.
            Precondicion_Login();

            // Accedemos a Details con un identificador negativo.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/detalles?id=-1");

            // Comprobamos el mensaje de error.
            Assert.Equal(
                "El identificador de la reserva no es válido",
                detallesReserva_PO.ObtenerMensajeError());
        }

        //UC1_28 – Identificador inexistente
        [Fact]
        public void UC1_28_Details_IdInexistente()
        {
            // Iniciamos sesión con Peter.
            Precondicion_Login();

            // Accedemos a Details con un identificador que no existe.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/detalles?id=99999");

            // Comprobamos el mensaje de error.
            Assert.Equal(
                "No existe la reserva o no tienes autorización para consultarla.",
                detallesReserva_PO.ObtenerMensajeError());
        }
    
    // UC1_29 – Details sin autenticación.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_29_DetailsNoAutenticado()
        {
            // Accedemos directamente a Details sin iniciar sesión.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/detalles?id=1");

            // Esperamos a que se redirija al inicio de sesión.
            var espera = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            // Comprobamos que se redirige a la página de login.
            Assert.True(espera.Until(driver =>
                driver.Url.Contains("/Account/Login")));
        }

        // UC1_30 – Details sin rol Customer.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC1_30_DetailsNoCustomer()
        {
            // Iniciamos sesión con el usuario administrador.
            Perform_login("elena@uclm.es", "Password1234%");

            // Esperamos a que se complete la autenticación.
            var espera = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            espera.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            espera.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            // Accedemos a Details con un usuario que no tiene rol Customer.
            _driver.Navigate().GoToUrl(
                _URI + "reservas/pistas/detalles?id=1");

            // Esperamos a que se d652824194eniegue el acceso.
            Assert.True(espera.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            // Comprobamos que aparece el mensaje de acceso denegado.
            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }
    

 // UC - ejercicio 1 de examen GEMINNI
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void uc_ejercicio1()
        {
            // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2); 

            // Accedemos al Select y buscamos las pistas disponibles.
            PasosIniciales();
            listarPistas_PO.FiltrarPistas("Futbol", from, to);

            // Añadimos las dos pistas al carrito.
            listarPistas_PO.AgregarPista("Pista de futbol");

            // Comprobamos que el carrito contiene las dos pistas.
            var pistasEsperadas = new List<string[]>
            {
                new string[] { "Pista de futbol" },
            };

            Assert.True(
                listarPistas_PO.ComprobarCarrito(pistasEsperadas));
                Assert.True(listarPistas_PO.ComprobarPrecioTotal("15,00 €"));

           

            //filtro por fecha
            listarPistas_PO.FiltrarPistas("", from, to);
            //agrego la pista de tenis
            listarPistas_PO.AgregarPista("Pista de tenis"); 



                        // Comprobamos que el carrito contiene las dos pistas.
            var pistasEsperadas2 = new List<string[]>
            {
                 new string[] { "Pista de futbol" },
                new string[] {"Pista de tenis"}
            };
            Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas2));
            Assert.True(listarPistas_PO.ComprobarPrecioTotal("25,00 €"));

            //elimino la primera
            listarPistas_PO.EliminarPista("Pista de futbol");
               var pistasEsperadas3 = new List<string[]>
            {
                new string[] {"Pista de tenis"}
            };
                        Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas3));
                        Assert.True(listarPistas_PO.ComprobarPrecioTotal("10,00 €"));

                // Esperamos a que el botón Reservar esté disponible.
            listarPistas_PO.WaitForBeingClickable(
                By.Id("reservarPistas"));

            // Pulsamos el botón para acceder al Create.
            _driver.FindElement(By.Id("reservarPistas")).Click();
        // Esperamos a que se carguen los datos del cliente
            // en la pantalla Create.
            crearReserva_PO.WaitForBeingVisible(
                By.Id("nombre"));
                
                Assert.True(crearReserva_PO.ComprobarPistasSeleccionadas(new List<string[]>
                    {
                    new string[]{"Pista de tenis", "Tenis", "1", "10,00 €"}
                    }));

                //rellenar datos de la pestaña de la creacion de la reserva
                crearReserva_PO.RellenarObservaciones(3, "Reserva examen");
                crearReserva_PO.SeleccionarMetodoPago("Tarjeta");
                crearReserva_PO.PulsarGuardar();

            //comprobar que va al details
            Assert.True(crearReserva_PO.ComprobarReservaCreada());
           detallesReserva_PO.ComprobarPistasReservadas(new List<string[]>{
            new string[]{
            "Pista de tenis",
            "Tenis",
            "1",
            "Reserva examen"
        }});

        }

        //UC- Ejercicio 2 examen GEMINI
        
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_ejercicio2()
        {
                        // Arrange: definimos el intervalo de fechas de búsqueda.
            var from = DateTime.Today.AddDays(1);
            var to = DateTime.Today.AddDays(2);
            // Accedemos a la página de reservar pistas como Customer.
            PasosIniciales();

            //filtramos por deporte
            listarPistas_PO.FiltrarPistas("Baloncesto", from, to);


            // Comprobamos que se muestra el mensaje de que no hay pistas disponibles.
            Assert.Equal(
                "No hay pistas disponibles con esos criterios.",
                listarPistas_PO.ObtenerMensajeError());

            // Comprobamos que no se muestra la tabla de pistas.
            Assert.True(listarPistas_PO.ComprobarTablaPistasAusente());

            // Comprobamos que el botón Reservar está deshabilitado.
            Assert.True(listarPistas_PO.ComprobarReservarDeshabilitado());


           //filtramos por fechas sin filtro de deporte
            listarPistas_PO.FiltrarPistas("", from, to);
 
                    // Definimos los datos esperados de la pista seleccionada.
            var pistasEsperadas = new List<string[]>
            {
                new string[]{"Pista de futbol"},
                new string[]{"Pista de tenis"}
            };

            // Assert: comprobamos que la pista aparece correctamente en la tabla.
            Assert.True(
                listarPistas_PO.ComprobarListaPistas(pistasEsperadas));


             //las añadimos al carrito
              listarPistas_PO.AgregarPista("Pista de futbol");
              listarPistas_PO.AgregarPista("Pista de tenis");

              Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas));
                Assert.True(listarPistas_PO.ComprobarPrecioTotal("25,00 €"));
                //Eliminar futbol del carrito
              listarPistas_PO.EliminarPista("Pista de futbol");
            Assert.True(listarPistas_PO.ComprobarPrecioTotal("10,00 €"));

            listarPistas_PO.CambiarCantidad("Pista de tenis", 3);
            Assert.True(listarPistas_PO.ComprobarPrecioTotal("10,00 €"));

            
            // pulsamos al Create.
            listarPistas_PO.WaitForBeingClickable(By.Id("reservarPistas"));
            _driver.FindElement(By.Id("reservarPistas")).Click();

            // Esperamos a que aparezcan los datos del cliente.
            crearReserva_PO.WaitForBeingVisible(By.Id("nombre"));

        var pistasEsperadas2 = new List<string[]>
        {
           new string[]{ "Pista de tenis", "Tenis", "3", "10,00 €"}
        };
            //comprobbar pistas selecionadass
            Assert.True(crearReserva_PO.ComprobarPistasSeleccionadas(pistasEsperadas2));

        crearReserva_PO.RellenarObservaciones(3, "Pista examen");
        crearReserva_PO.SeleccionarMetodoPago("Tarjeta");
        Assert.True(crearReserva_PO.ComprobarMetodoPago("Tarjeta"));
        crearReserva_PO.PulsarGuardar();

        Assert.True(crearReserva_PO.ComprobarReservaCreada());

        detallesReserva_PO.ComprobarPistasReservadas(new List<string[]>
            {
                new string[]
                {
                    "Pista de tenis",
                    "Tenis",
                    "3",
                    "Pista examen",
                }
            }
        );
        }

    //UC- ejercicio 3 GEMINNI    
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_ejercicio3()
        {
        // Definimos el intervalo de fechas de búsqueda.
        var from = DateTime.Today.AddDays(1);
        var to = DateTime.Today.AddDays(2);

        PasosIniciales();

            // Buscamos las pistas de tenis disponibles.
        listarPistas_PO.FiltrarPistas("Tenis", from, to);

        var pistasEsperadas = new List<string[]>{new string[]{"Pista de tenis"}};

        // Añadimos la pista de tenis al carrito.
        listarPistas_PO.AgregarPista("Pista de tenis");

        Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas));

        // Esperamos a que el botón Reservar esté disponible.
        listarPistas_PO.WaitForBeingClickable(
            By.Id("reservarPistas"));

            // Pulsamos el botón para acceder al Create.
        _driver.FindElement(By.Id("reservarPistas")).Click();

        // Esperamos a que se carguen los datos del cliente
        // en la pantalla Create.
        crearReserva_PO.WaitForBeingVisible(
            By.Id("nombre"));

            Assert.True(crearReserva_PO.ComprobarPistasSeleccionadas(new List<string[]>{
            new string[]{"Pista de tenis", "Tenis", "1", "10,00 €"}
             }));

        crearReserva_PO.RellenarObservaciones(3, "Necesitamos vestuario.");
        crearReserva_PO.SeleccionarMetodoPago("Tarjeta");

        Assert.True(crearReserva_PO.ComprobarObservaciones(3,"Necesitamos vestuario." ));
        Assert.True(crearReserva_PO.ComprobarMetodoPago("Tarjeta"));

        crearReserva_PO.PulsarModificarPistas();

        listarPistas_PO.FiltrarPistas("", from, to);
        listarPistas_PO.AgregarPista("Pista de futbol");
        var pistasEsperadas2 = new List<string[]>{
        new string[]{"Pista de tenis"},
        new string[]{"Pista de futbol"} 
        };
        Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas2));
        Assert.True(listarPistas_PO.ComprobarPrecioTotal("25,00 €"));

        var pistasEsperadas3 = new List<string[]>{new string[]{"Pista de futbol"}};

        listarPistas_PO.EliminarPista("Pista de tenis");
        Assert.True(listarPistas_PO.ComprobarCarrito(pistasEsperadas3));

        
        // Esperamos a que el botón Reservar esté disponible.
        listarPistas_PO.WaitForBeingClickable(
            By.Id("reservarPistas"));

            // Pulsamos el botón para acceder al Create.
        _driver.FindElement(By.Id("reservarPistas")).Click();

        // Esperamos a que se carguen los datos del cliente
        // en la pantalla Create.
        crearReserva_PO.WaitForBeingVisible(
            By.Id("nombre"));
        crearReserva_PO.RellenarObservaciones(2, "Necesitamos vestuario.");
        Assert.True(crearReserva_PO.ComprobarPistasSeleccionadas(new List<string[]>
        {
            new string[]{
                "Pista de futbol", 
                "Futbol",
                "1",
                "15,00 €"
            }
        }));    
        Assert.True(crearReserva_PO.ComprobarMetodoPago("Tarjeta"));    
        Assert.True(crearReserva_PO.ComprobarPrecioTotal("15,00 €"));


        crearReserva_PO.PulsarGuardar();
        Assert.True(crearReserva_PO.ComprobarReservaCreada());

       detallesReserva_PO.ComprobarPistasReservadas(new List<string[]> {
        new string[]{
        "Pista de futbol",
        "Futbol",
        "1",
        "Necesitamos vestuario."
        }});

        }  

        //-CU ejercicio 4 GEMINI
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_ejercicio4()
        {
        // Accedemos a la pantalla Select como Customer.
        PasosIniciales();

        // Definimos el intervalo de fechas de búsqueda.
        var from = DateTime.Today.AddDays(1);
        var to = DateTime.Today.AddDays(2);

        // Buscamos las pistas de tenis disponibles.
        listarPistas_PO.FiltrarPistas("", from, to);

        // Añadimos la pista de tenis al carrito.
        listarPistas_PO.AgregarPista("Pista de tenis");
        listarPistas_PO.AgregarPista("Pista de futbol");

        Assert.True(listarPistas_PO.ComprobarPrecioTotal("25,00 €"));

        listarPistas_PO.VaciarCarrito();
        Assert.True(listarPistas_PO.ComprobarCarritoVacio());

        listarPistas_PO.FiltrarPistas("Futbol", from, to);
        listarPistas_PO.AgregarPista("Pista de futbol");
        listarPistas_PO.CambiarCantidad("Pista de futbol",10);

        
    // Esperamos a que el botón Reservar esté disponible.
    listarPistas_PO.WaitForBeingClickable(
        By.Id("reservarPistas"));

    // Pulsamos el botón para acceder al Create.
    _driver.FindElement(By.Id("reservarPistas")).Click();

    // Esperamos a que se carguen los datos del cliente
    // en la pantalla Create.
    crearReserva_PO.WaitForBeingVisible(
        By.Id("nombre"));

    crearReserva_PO.SeleccionarMetodoPago("Bizum");
    crearReserva_PO.PulsarGuardar();

   //comprobamos que se navega a Details con un identificador de reserva válido.
     Assert.True(crearReserva_PO.ComprobarReservaCreada());   
    detallesReserva_PO.ComprobarPistasReservadas(new List<string[]>
    {
        new string[]
        {
            "Pista de futbol",
            "Futbol",
            "10",
            ""
        }
    });

        }
    }
}
