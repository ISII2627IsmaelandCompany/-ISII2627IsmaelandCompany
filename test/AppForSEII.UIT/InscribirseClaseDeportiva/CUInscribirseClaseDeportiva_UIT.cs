using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{   //clase que contienen las pruebas funcionales del  CU4
    public class CUInscribirseClaseDeportiva_UIT : UC_UIT
    {
        private ListarClasesDeportivas_PO listarClases_PO;//pageobject que permite interactuar con la pagina select
        //constructor que inicializa el navegador mediante la clase padre
        //y crea el pageobject del select
        public CUInscribirseClaseDeportiva_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarClases_PO =
                new ListarClasesDeportivas_PO(_driver, _output);
        }

        //precondición: iniciar sesión como cliente
        private void Precondicion_Login()
        {   //obtenemos la contraseña mediante una variable de entorno
            //para evitar almacenarla directamente en el codigo
            var password = Environment.GetEnvironmentVariable(
                "CU4_TEST_PASSWORD")
                ?? throw new InvalidOperationException(
                    "Falta configurar la contraseña de prueba.");

            Perform_login("peter@uclm.es", password);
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
        //FA2: comprobamos que podemos eliminar una clase del carrito
        //y que se actualiza el precio  total
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA2_EliminarClase()
        {
            //arrange_añadimos dos clases al carrito
            PasosIniciales();

            listarClases_PO.FiltrarClases("", "");

            listarClases_PO.AgregarClase("Entrenamiento de futbol");
            listarClases_PO.AgregarClase("Clase de tenis");
            //comprobamos el precio total antes de eliminar la clase
            Assert.True(
                listarClases_PO.ComprobarPrecioTotal("22,50 €"));
            //definimos  las clases que deben permanecer en el carrito
            var clasesEsperadas = new List<string[]>
    {
        new string[] { "Entrenamiento de futbol" }
    };

            //act:  eliminamos la clase de tenis
            listarClases_PO.EliminarClase("Clase de tenis");

            //assert:comprobamos que se actualiza el precio total
            Assert.True(
                listarClases_PO.ComprobarPrecioTotal("10,00 €"));
            //comprobamos que solamente permanece la clase de futbol
            Assert.True(
                listarClases_PO.ComprobarCarrito(clasesEsperadas));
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
            var password = Environment.GetEnvironmentVariable(
                "CU4_ADMIN_TEST_PASSWORD")
                ?? throw new InvalidOperationException(
                    "Falta configurar la contraseña del administrador.");
            //iniciamos sesion con un usuario que no tiene el rol customer
            Perform_login("elena@uclm.es", password);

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
    }
}