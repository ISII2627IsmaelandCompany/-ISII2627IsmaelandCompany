using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{   //clase que contienen las pruebas funcionales del  CU4
    public class CUInscribirseClaseDeportiva_UIT : UC_UIT
    {
        //page objects de las tres pantallas del CU4
        private ListarClasesDeportivas_PO listarClases_PO;
        private CrearInscripcion_PO crearInscripcion_PO;
        private DetallesInscripcion_PO detallesInscripcion_PO;

        //constructor que inicializa el navegador
        //y los tres page objects del CU4
        public CUInscribirseClaseDeportiva_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarClases_PO =
                new ListarClasesDeportivas_PO(_driver, _output);

            crearInscripcion_PO =
                new CrearInscripcion_PO(_driver, _output);

            detallesInscripcion_PO =
                new DetallesInscripcion_PO(_driver, _output);
        }

        //precondición: iniciar sesión como cliente
        private void Precondicion_Login()
        {   //obtenemos la contraseña mediante una variable de entorno
            //para evitar almacenarla directamente en el codigo
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        //hacemos los pasos iniciales comunes a las pruebas del select
        private void PasosIniciales()
        {
            Precondicion_Login();
            //esperamos un maximo de 30 segundos a que el enlace del menu este disponible
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));
            //si blazor modifica el dom o el elemnto todavia no existe,
            //selenium vuelve a  intentar localizarlo
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            wait.Until(driver =>
            {
                try
                {
                    var enlace = driver.FindElement(
                        By.LinkText("Clases deportivas"));
                    //comprobamos que el enlace es visible y esta habilitado
                    if (enlace.Displayed && enlace.Enabled)
                    {
                        enlace.Click();
                        return true;
                    }

                    return false;
                }
                //si chrome detecta que el elemento  ya no pertenece al documento, volvemos a localizarlo
                catch (UnknownErrorException ex)
                    when (ex.Message.Contains(
                        "Node with given id does not belong to the document"))
                {
                    return false;
                }
            });
            //comprobamos que hemos llegado a la pantalla select
            listarClases_PO.WaitForBeingVisible(
                By.Id("tipoDeporte"));
        }

        // ---------------------
        // PRUEBAS FUNCIONALES DEL SELECT (16 pruebas)
        //----------------------

        //UC4_32 Flujo básico: comprobamos el listado inicial de clases disponibles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_ListadoInicial()
        {
            //arrange: definimos las clases esperadas
            //según los datos iniciales del SeedData
            var clasesEsperadas = new List<string[]>
    {
        new string[]
        {
            "Entrenamiento de baloncesto",
            "Baloncesto",
            "Carlos",
            "Iniciacion",
            "05/10/2026 18:00",
            "Pista 1",
            "20",
            "8,00 €"
        },
        new string[]
        {
            "Entrenamiento de futbol",
            "Futbol",
            "Laura",
            "Intermedio",
            "06/10/2026 19:00",
            "Pista 2",
            "15",
            "10,00 €"
        },
        new string[]
        {
            "Clase de tenis",
            "Tenis",
            "Miguel",
            "Avanzado",
            "07/10/2026 17:30",
            "No especificado",
            "10",
            "12,50 €"
        }
    };

            //act: accedemos al Select
            PasosIniciales();

            //esperamos a que aparezca la tabla
            listarClases_PO.WaitForBeingVisible(By.Id("tablaClases"));

            //Assert: comprobamos las clases disponibles
            //y todos sus datos
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));
        }

        //UC4_1, UC4_2 y UC4_3
        //FA1: comprobamos los filtros por deporte, monitor y la combinacion de ambos
        [Theory]
        [InlineData("Tenis", "", "Clase de tenis", "Tenis", "Miguel")]//UC4_1
        [InlineData("", "Laura", "Entrenamiento de futbol", "Futbol", "Laura")]//UC4_2
        [InlineData("Tenis", "Miguel", "Clase de tenis", "Tenis", "Miguel")]//UC4_3
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA1_FiltrarClases(
                    string filtroDeporte,
                    string filtroMonitor,
                    string descripcion,
                    string deporte,
                    string monitor)
        {
            //arrange: iniciamos sesion y definimos los resultados esperados
            PasosIniciales();

            var clasesEsperadas = new List<string[]>
            {
                new string[] { descripcion, deporte, monitor }
            };

            //act: aplicamos los filtros correspondientes
            listarClases_PO.FiltrarClases(
                filtroDeporte, filtroMonitor);

            //assert: comprobamos que la tabla muestra las clases esperadas
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));
        }
        //UC4_4 FA1:comprobamos el filtro por fecha
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA1_FiltrarPorFecha()
        {
            //arrange: accedemos al select y definimos la clase esperada
            PasosIniciales();

            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Clase de tenis", "Tenis", "Miguel" }
    };

            //act: buscamos las clases del 7 octubre de 2026
            listarClases_PO.FiltrarClases(
                "", "", new DateTime(2026, 10, 7));

            //assert:comprobamos el resultado de la busqueda
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));
        }

        //FA1: comprobamos que podemos eliminar el filtro de fecha
        //y realizar una nueva búsqueda
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA1_LimpiarFiltroFecha()
        {
            //arrange: accedemos al Select
            PasosIniciales();

            //filtramos inicialmente por fecha
            listarClases_PO.FiltrarClases(
                "", "", new DateTime(2026, 10, 7));

            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Clase de tenis", "Tenis", "Miguel" }
    };

            //comprobamos que se aplica el filtro de fecha
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));

            //act: realizamos otra búsqueda sin fecha
            listarClases_PO.FiltrarClases("Futbol", "Laura");

            clasesEsperadas = new List<string[]>
    {
        new string[] { "Entrenamiento de futbol", "Futbol", "Laura" }
    };

            //assert: comprobamos que la fecha anterior no se conserva
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));
        }


        //UC4_5 FA1:comprobamos una busqueda sin clases que cumplan los filtros
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA1_FiltrarSinResultados()
        {
            //arrange: accedemos al select
            PasosIniciales();

            //act: cambinamos dos filtor que no coinciden en ninguna clase
            listarClases_PO.FiltrarClases("Tenis", "Laura");

            //assert:  comprobamos que se muestra el mensaje correspondiente
            Assert.Equal(
                "No hay clases deportivas con esos criterios.",
                listarClases_PO.ObtenerMensajeError());
        }
        //UC4_6 flujo basico: comprobamos que podemos añadir una clase al carrito
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_AgregarClase()
        {
            //arrange: buscamos la clase que queremos seleccionar
            PasosIniciales();

            listarClases_PO.FiltrarClases("Tenis", "Miguel");

            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Clase de tenis" }
    };

            //act: añadimos la clase al carrito
            listarClases_PO.AgregarClase("Clase de tenis");

            //assert: comprobamos que la clase aparece ene le carrito
            Assert.True(
                listarClases_PO.ComprobarCarrito(clasesEsperadas));
            //comprobamos que se actualiza el precio total del carrito
            Assert.True(
                listarClases_PO.ComprobarPrecioTotal("12,50 €"));
        }

        //UC4_7 y UC4_8
        //flujo  basico comprobamos que la actualizacion del subtotal
        //al reservar dos o tres plazas
        [Theory]
        [InlineData(2, "25,00 €")]//UC4_7
        [InlineData(3, "37,50 €")]//UC4_8
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_ModificarPlazas(
            int plazas, string subtotalEsperado)
        {
            //arrange: buscamos y añadimos una clase al carrito
            PasosIniciales();

            listarClases_PO.FiltrarClases("Tenis", "Miguel");
            listarClases_PO.AgregarClase("Clase de tenis");

            //act:modificamos el  numero de plazas seleccionadas
            listarClases_PO.CambiarPlazas("Clase de tenis", plazas);

            //assert:comprobamos que el subtotal se calcula correctamente
            Assert.True(listarClases_PO.ComprobarSubtotal(
                "Clase de tenis", subtotalEsperado));
            //comprobamos que también se actualiza el precio total del carrito
            Assert.True(
                listarClases_PO.ComprobarPrecioTotal(subtotalEsperado));
        }
        //UC4_33
        //Flujo básico: comprobamos que solo se pueden reservar
        //tres plazas como máximo por clase deportiva
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_LimitePlazas()
        {
            //arrange: accedemos al Select y buscamos la clase
            PasosIniciales();

            listarClases_PO.FiltrarClases("Tenis", "Miguel");

            //act: añadimos la clase al carrito
            listarClases_PO.AgregarClase("Clase de tenis");

            //assert: comprobamos que solo podemos seleccionar
            //una, dos o tres plazas
            Assert.True(
                listarClases_PO.ComprobarOpcionesPlazas("Clase de tenis", 3));
        }

        //UC4_9
        //FA2: modificamos las clases desde Create y comprobamos
        //que se actualiza el carrito y el precio total
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA2_EliminarClase()
        {
            //arrange: añadimos dos clases al carrito
            PasosIniciales();

            listarClases_PO.FiltrarClases("", "");

            listarClases_PO.AgregarClase("Entrenamiento de futbol");
            listarClases_PO.AgregarClase("Clase de tenis");

            Assert.True(
                listarClases_PO.ComprobarPrecioTotal("22,50 €"));

            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Entrenamiento de futbol" }
    };

            //act: accedemos al Create y pulsamos modificar clases
            listarClases_PO.PulsarInscribirse();

            crearInscripcion_PO.WaitForBeingVisible(By.Id("nombre"));

            crearInscripcion_PO.PulsarModificarClases();

            listarClases_PO.WaitForBeingVisible(By.Id("tablaCarrito"));

            //eliminamos la clase de tenis
            listarClases_PO.EliminarClase("Clase de tenis");

            //assert: comprobamos el carrito y el precio actualizado
            Assert.True(
                listarClases_PO.ComprobarPrecioTotal("10,00 €"));

            Assert.True(
                listarClases_PO.ComprobarCarrito(clasesEsperadas));

            //volvemos al Create
            listarClases_PO.PulsarInscribirse();

            crearInscripcion_PO.WaitForBeingVisible(By.Id("nombre"));

            //comprobamos que se mantienen los cambios en el Create
            Assert.True(
                crearInscripcion_PO.ComprobarClasesSeleccionadas(
                    clasesEsperadas));

            Assert.True(
                crearInscripcion_PO.ComprobarPrecioTotal("10,00 €"));
        }
        //UC4_10 FA3: comprobamos que no se puede continuar con el carrito
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA3_CarritoVacio()
        {
            //arrange:accedemos al select
            PasosIniciales();

            //comprobamos que inicialmente está deshabilitado
            Assert.True(
                listarClases_PO.ComprobarInscribirseDeshabilitado());
            //añadimos una clase al carrito
            listarClases_PO.FiltrarClases("Tenis", "Miguel");
            listarClases_PO.AgregarClase("Clase de tenis");

            //comprobamos que el botón se habilita al seleccionar una clase
            listarClases_PO.WaitForBeingClickable(
                By.Id("inscribirse"));

            //act:eliminamos la unica clase seleccionada
            listarClases_PO.EliminarClase("Clase de tenis");

            //esperamos a que Blazor actualice el botón
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));

            //assert:comprobamos que el boton vuelve a deshabilitarse
            Assert.True(wait.Until(driver =>
                listarClases_PO.ComprobarInscribirseDeshabilitado()));
        }

        //UC4_11 
        //FA0: comprobamos el comportamiento cuando no existen
        //clases deportivas con plazas disponibles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        [Trait("DatabaseState", "NoAvailableClasses")]
        public void UC4_FA0_SinClasesDisponibles()
        {
            //arrange:todas las clases deben tener cero plazas disponibles
            //antes de ejecutar la prueba utilizamos el script
            // dbo.ClasesDeportivas.PlazasDisponibles0.sql

            //act: accedemos al Select
            PasosIniciales();

            //assert:comprobamos el mensaje mostrado
            Assert.Equal(
                "No hay clases deportivas con esos criterios.",
                listarClases_PO.ObtenerMensajeError());
            //comprobamos que no aparece la tabla de clases
            Assert.True(
                listarClases_PO.ComprobarTablaClasesAusente());
            //comprobamos que no podemos continuar con la inscripcion
            Assert.True(
                listarClases_PO.ComprobarInscribirseDeshabilitado());
            //después de ejecutar esta prueba debemos volver a preparar
            //los datos mediante el script
            //dbo.ClasesDeportivas.PlazasDisponiblesRestaurar.sql
        }

        //UC4_12
        //precondicion:comprobamos que un usuario no autenticado 
        //no puede acceder al select
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_UsuarioNoAutenticado()
        {
            //arrange: no iniciamos sesión

            //act: intentamos acceder directamente al SELECT
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            //assert: comprobamos que nos redirige al login
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath == "/Account/Login"));
        }

        //UC4_13
        //precondición: comprobamos que un usuario autenticado
        //sin el rol Customer no puede acceder al Select
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_UsuarioNoCliente()
        {
            //arrange: iniciamos sesión como administrador
            // iniciamos sesion como administrador
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            //esperamos a que el administrador haya iniciado sesión
            wait.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            //act:intentamos acceder directamente al select
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases");

            //assert: comprobamos la redirección
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            //comprobamos el mensaje mostrado
            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }


        // -------------------------
        // PRUEBAS FUNCIONALES DEL CREATE (11  pruebas)
        // -------------------------
        //pasos comunes para acceder al formulario Create
        private void PasosInicialesCreate()
        {
            //iniciamos sesión y accedemos al Select
            PasosIniciales();

            //buscamos y seleccionamos una clase deportiva
            listarClases_PO.FiltrarClases("Tenis", "Miguel");
            listarClases_PO.AgregarClase("Clase de tenis");

            //accedemos al formulario de inscripción
            listarClases_PO.PulsarInscribirse();

            //esperamos a que se cargue el formulario
            crearInscripcion_PO.WaitForBeingVisible(
                By.Id("nombre"));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Examen()
        {
            string nombre = "Peter";
            string apellidos = "Jackson";
            string dni = "00000001R";
            string email = "peter@uclm.es";
            string telefono = "600000003";
            PasosIniciales();
            listarClases_PO.FiltrarClases("Baloncesto", "");
            listarClases_PO.AgregarClase("Entrenamiento de baloncesto");
            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Entrenamiento de baloncesto" }
    };
            Assert.True(listarClases_PO.ComprobarCarrito(clasesEsperadas));
            listarClases_PO.FiltrarClases("", "", new DateTime(2026, 10, 06));
            listarClases_PO.AgregarClase("Entrenamiento de futbol");
            var clasesEsperadas2 = new List<string[]>
    {
        new string[] { "Entrenamiento de baloncesto" },
         new string[] { "Entrenamiento de futbol" }
    }; Assert.True(listarClases_PO.ComprobarCarrito(clasesEsperadas2));

            listarClases_PO.EliminarClase("Entrenamiento de baloncesto");
            listarClases_PO.PulsarInscribirse();
            crearInscripcion_PO.RellenarDatosPago("Bizum", "1234");

            Assert.True(
                            crearInscripcion_PO.ComprobarDatosCliente(
                                nombre, apellidos, dni, email, telefono),
                            "Los datos personales del cliente no son correctos.");
            Assert.True(crearInscripcion_PO.ComprobarDatosPago("Bizum", "1234"));
            var clasesEsperadasencreate = new List<string[]>
    {
        new string[] { "Entrenamiento de futbol" }
    };
            Assert.True(crearInscripcion_PO.ComprobarClasesSeleccionadas(clasesEsperadasencreate));
            crearInscripcion_PO.PulsarGuardar();
            Assert.True(crearInscripcion_PO.ComprobarInscripcionCreada());
        }

        //flujo básico: comprobamos que se muestran correctamente
        // los datos personales del cliente autenticado
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_DatosClienteCreate()
        {
            //arrange: datos esperados del cliente (almacenados en  la base de datos de pruebas)
            string nombre = "Peter";
            string apellidos = "Jackson";
            string dni = "00000001R";
            string email = "peter@uclm.es";
            string telefono = "600000003";

            //act: iniciamos sesion, seleccionamos una clase y accedemos al Create
            PasosInicialesCreate();

            //assert: comprobamos que los datos recuperados del cliente son correctos
            Assert.True(
                crearInscripcion_PO.ComprobarDatosCliente(
                    nombre, apellidos, dni, email, telefono),
                "Los datos personales del cliente no son correctos.");
        }
        //flujo básico: comprobamos las clases seleccionadas
        //y el precio total mostrado en el Create
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_ClasesSeleccionadasCreate()
        {
            //arrange: datos esperados de la clase seleccionada
            var clasesEsperadas = new List<string[]>
    {
        new string[]
        {
            "Clase de tenis",
            "Tenis",
            "Avanzado",
            "07/10/2026 17:30",
            "Miguel",
            "No especificado",
            "1",
            "12,50 €"
        }
    };
            //precio  esperado al reservar una plaza
            string precioEsperado = "12,50 €";

            //act: seleccionamos la clase y accedemos al Create
            PasosInicialesCreate();

            //assert: comprobamos los datos de la clase seleccionada
            Assert.True(
                crearInscripcion_PO.ComprobarClasesSeleccionadas(
                    clasesEsperadas),
                "Los datos de las clases seleccionadas no son correctos.");

            //comprobamos el precio total de la inscripción
            Assert.True(
                crearInscripcion_PO.ComprobarPrecioTotal(precioEsperado),
                "El precio total no es correcto.");
        }
        //FA4: comprobamos que no se puede guardar una
        //inscripción sin introducir los datos obligatorios del pago
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA4_DatosPagoObligatorios()
        {
            //arrange: definimos el mensaje de validacion esperado
            string errorEsperado = "The DatosPago field is required.";

            //act:  accedemos al formulario create
            PasosInicialesCreate();
            //seleccionamos un metodo de pago, pero dejamos 
            //vacio el campo obligatorio de datos del pago
            crearInscripcion_PO.RellenarDatosPago("Bizum", "");
            //intentamos guardar la inscripcion
            crearInscripcion_PO.PulsarGuardar();

            //assert:comprobamos que se muestra el error de validacion
            Assert.Equal(
                errorEsperado,
                crearInscripcion_PO.ObtenerErrorValidacion());
        }
        // FA5: comprobamos que se conservan los datos introducidos
        // al volver al Select para modificar las clases
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA5_ConservarDatosCreate()
        {
            //arrange: definimos los datos fictios del pago
            //y las observaciones que deben conservarse
            string metodoPago = "Bizum";
            string datosPago = "600123456";
            string observaciones = "Necesito material deportivo";

            //act: accedemos al create con la clase de tenis seleccionada
            PasosInicialesCreate();
            //introducimos los datos del pago
            crearInscripcion_PO.RellenarDatosPago(
                metodoPago, datosPago);
            //introducimos las observaciones de  la clase de  tenis  (id 3)
            crearInscripcion_PO.RellenarObservaciones(
                3, observaciones);

            //volvemos al Select para modificar las clases seleccionadas
            crearInscripcion_PO.PulsarModificarClases();

            //buscamos y añadimos otra clase deportiva
            listarClases_PO.FiltrarClases("Futbol", "Laura");
            listarClases_PO.AgregarClase("Entrenamiento de futbol");

            //volvemos al Create
            listarClases_PO.PulsarInscribirse();

            //assert: comprobamos que los datos se conservan
            Assert.True(
                crearInscripcion_PO.ComprobarDatosPago(
                    metodoPago, datosPago));
            //comprobamos que se  conservan las  observaciones
            Assert.True(
                crearInscripcion_PO.ComprobarObservaciones(
                    3, observaciones));

            //comprobamos que el precio se ha actualizado
            Assert.True(
                crearInscripcion_PO.ComprobarPrecioTotal("22,50 €"));
        }
        //UC4_18 a UC4_22
        //flujo básico: comprobamos que podemos guardar una inscripción
        //utilizando los distintos métodos de pago
        [Theory]
        [InlineData("Bizum")]//UC4_18
        [InlineData("Efectivo")]//UC4_19
        [InlineData("Tarjeta")]//UC4_20
        [InlineData("Transferencia")]//UC4_21
        [InlineData("Metalico")]//UC4_22
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_GuardarInscripcionCreate(string metodoPago)
        {
            //arrange: definimos los datos ficticios del pago y las observaciones de la inscripcion
            string datosPago = "CU4-UIT-CREATE";
            string observaciones = "Prueba funcional CU4";

            //cada caso de prueba correcto consume una plaza de tenis.
            //para ejecutar la Theory completa necesitamos al menos
            //cinco plazas disponibles al comenzar

            //accedemos al Select y buscamos la clase de tenis
            PasosIniciales();

            listarClases_PO.FiltrarClases("Tenis", "Miguel");

            //guardamos las plazas disponibles antes de la inscripción
            int plazasAntes =
                listarClases_PO.ObtenerPlazasDisponibles("Clase de tenis");

            //añadimos la clase y accedemos al Create
            listarClases_PO.AgregarClase("Clase de tenis");
            listarClases_PO.PulsarInscribirse();

            crearInscripcion_PO.WaitForBeingVisible(By.Id("nombre"));
            //rellenamos los datos utilizando el método de pago
            //proporcionado por cada InlineData
            crearInscripcion_PO.RellenarDatosPago(
                metodoPago, datosPago);
            //introducimos las observaciones de la clase de tenis
            crearInscripcion_PO.RellenarObservaciones(
                3, observaciones);
            //guardamos la fecha esperada de la inscripción
            DateTime fechaEsperada = DateTime.Today;
            //enviamos el formulario para guardar la inscripción
            crearInscripcion_PO.PulsarGuardar();

            //assert: comprobamos que se navega al Details
            //con un identificador válido
            Assert.True(
                crearInscripcion_PO.ComprobarInscripcionCreada(),
                "No se ha navegado a los detalles de la inscripción.");
            //obtenemos el identificador de la inscripción creada desde la URL
            int idInscripcion = int.Parse(new Uri(_driver.Url).Query.Substring(4));


            //comprobamos los datos personales y generales de la inscripción
            Assert.True(
                detallesInscripcion_PO.ComprobarDetallesInscripcion(
                    "Peter",
                    "Jackson",
                    "00000001R",
                    "peter@uclm.es",
                    "600000003",
                    idInscripcion,
                    fechaEsperada,
                    metodoPago,
                    1,
                    "12,50 €"),
                "Los datos de la inscripción creada no son correctos.");

            //definimos las clases inscritas que esperamos recibir
            var clasesEsperadas = new List<string[]>
{
    new string[]
    {
        "Clase de tenis",
        "Tenis",
        "07/10/2026 17:30",
        "1",
        "12,50 €",
        observaciones
    }
};

            //comprobamos las clases inscritas y todos sus datos
            Assert.True(
                detallesInscripcion_PO.ComprobarClasesInscritas(
                    clasesEsperadas),
                "Las clases inscritas no son correctas.");
            //volvemos al Select para comprobar las plazas disponibles
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases");


            //obtenemos las plazas disponibles después de la inscripción
            int plazasDespues =
                listarClases_PO.ObtenerPlazasDisponibles("Clase de tenis");

            //comprobamos que se ha descontado una plaza
            Assert.Equal(plazasAntes - 1, plazasDespues);
        }

        //precondición: comprobamos que un usuario no autenticado
        //no puede acceder directamente al Create
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_CreateUsuarioNoAutenticado()
        {
            //arrange: no iniciamos sesión

            //act: intentamos acceder directamente al Create
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases/crear");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            //assert: comprobamos que nos redirige al login
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath == "/Account/Login"));
        }
        //precondición: comprobamos que un usuario autenticado
        //sin el rol Customer no puede acceder al Create
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_CreateUsuarioNoCliente()
        {
            //arrange: iniciamos sesión como administrador
            // iniciamos sesion como administrador de pruebas
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            //esperamos a que se complete la autenticación
            wait.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            //act: intentamos acceder directamente al Create
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases/crear");

            //assert: comprobamos que se deniega el acceso
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));

            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);
        }

        // -------------------------
        // PRUEBAS FUNCIONALES DEL DETAILS (6 pruebas)
        // -------------------------
        //flujo básico: comprobamos los detalles de una inscripción existente
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FB_DetallesInscripcion()
        {
            //definimos las clases esperadas siguiendo de la inscripcion con id 1
            //el orden de las columnas de la tabla
            var clasesEsperadas = new List<string[]>
    {
        new string[]
        {
            "Entrenamiento de baloncesto",
            "Baloncesto",
            "05/10/2026 18:00",
            "2",
            "16,00 €",
            "Sin observaciones"
        },
        new string[]
        {
            "Entrenamiento de futbol",
            "Futbol",
            "06/10/2026 19:00",
            "1",
            "10,00 €",
            "Sin observaciones"
        }
    };

            //act: iniciamos sesión como cliente
            Precondicion_Login();

            //establecemos una espera maxima de 30 segundos
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));
            //permitimos que selenium vuelva a localizar los elementos
            //mientras blazor actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));
            //esperamos a que se complete la autenticacion del cliente
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            //accedemos a los detalles de la inscripción existente  (del cliente autenticado)
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases/detalles?id=1");

            //assert: comprobamos los datos personales y generales, plazas y precio  total
            Assert.True(
                detallesInscripcion_PO.ComprobarDetallesInscripcion(
                    "Peter",
                    "Jackson",
                    "00000001R",
                    "peter@uclm.es",
                    "600000003",
                    1,
                    new DateTime(2026, 10, 20),
                    "Tarjeta",
                    3,
                    "26,00 €"),
                "Los detalles de la inscripción no son correctos.");

            //comprobamos las clases asociadas a la inscripción  coinciden con las esperados
            Assert.True(
                detallesInscripcion_PO.ComprobarClasesInscritas(
                    clasesEsperadas),
                "Las clases inscritas no son correctas.");
        }
        //UC4_26, UC4_27 y UC4_28
        //comprobamos los mensajes de error al consultar
        //inscripciones con identificadores inválidos o inexistentes
        [Theory]
        [InlineData(0, "El identificador de la inscripción no es válido.")]//UC4_26
        [InlineData(-1, "El identificador de la inscripción no es válido.")]//UC4_27
        [InlineData(99999, "No existe la inscripción o no tienes autorización para consultarla.")]//UC4_28
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Details_IdentificadorIncorrecto(
            int id, string errorEsperado)
        {
            //arrange: creamos el page object del details
            //cada inlina proporciona identificador y su error esperado
            var detallesInscripcion_PO =
                new DetallesInscripcion_PO(_driver, _output);

            //act: iniciamos sesión como cliente
            Precondicion_Login();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));
            //permitimos reintentar la busqueda de elementos durante la actualizacion de la  interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            //esperamos a que se complete la autenticación
            wait.Until(driver =>
                driver.FindElement(By.LinkText("peter@uclm.es")).Displayed);

            //intentamos consultar la inscripción
            //id proporcionado por cada caso de prueba
            _driver.Navigate().GoToUrl(
                _URI + $"inscripciones/clases/detalles?id={id}");

            //assert: comprobamos el mensaje de error coincide con el mensaje de error esperado
            Assert.Equal(
                errorEsperado,
                detallesInscripcion_PO.ObtenerMensajeError());
        }
        //precondición: un usuario no autenticado no puede
        //consultar los detalles de una inscripción
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_DetailsUsuarioNoAutenticado()
        {
            //arrange: no iniciamos sesión

            //act: intentamos acceder directamente al Details
            //mediante la url de  una inscripcion existente
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases/detalles?id=1");
            //esperamos un maximo de 30 segundosa la redireccion
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            //assert: comprobamos que nos redirige al login
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath == "/Account/Login"));
        }
        //precondición: un usuario sin el rol Customer
        //no puede consultar los detalles de una inscripción
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_Precondicion_DetailsUsuarioNoCliente()
        {
            //arrange: iniciamos sesión como administrador  (obtenemos contraseña mediante una variable de entorno)
            // iniciamos sesion como administrador de pruebas
            Perform_login("elena@uclm.es", "Password1234%");

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));
            //permitimos que Selenium vuelva a localizar los elementos
            //mientras Blazor actualiza la interfaz
            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(NoSuchElementException));

            //esperamos a que se complete la autenticación
            wait.Until(driver =>
                driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

            //act: intentamos acceder directamente al Details
            _driver.Navigate().GoToUrl(
                _URI + "inscripciones/clases/detalles?id=1");

            //assert: comprobamos que se deniega el acceso
            Assert.True(wait.Until(driver =>
                new Uri(driver.Url).AbsolutePath.Equals(
                    "/Account/AccessDenied",
                    StringComparison.OrdinalIgnoreCase)));
            //Comprobamos también el mensaje mostrado al usuario
            Assert.Contains("Access denied",
                _driver.FindElement(By.TagName("body")).Text);

        }

    }
}
