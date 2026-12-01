using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{
    public class CUInscribirseClaseDeportiva_UIT : UC_UIT
    {
        private ListarClasesDeportivas_PO listarClases_PO;

        public CUInscribirseClaseDeportiva_UIT(
            ITestOutputHelper output) : base(output)
        {
            listarClases_PO =
                new ListarClasesDeportivas_PO(_driver, _output);
        }

        // Precondición: iniciar sesión como cliente
        private void Precondicion_Login()
        {
            var password = Environment.GetEnvironmentVariable(
                "CU4_TEST_PASSWORD")
                ?? throw new InvalidOperationException(
                    "Falta configurar la contraseña de prueba.");

            Perform_login("peter@uclm.es", password);
        }

        // Accedemos al SELECT desde el menú lateral
     private void PasosIniciales()
{
    Precondicion_Login();

    var wait = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(30));

    wait.IgnoreExceptionTypes(
        typeof(StaleElementReferenceException),
        typeof(NoSuchElementException));

    wait.Until(driver =>
    {
        try
        {
            var enlace = driver.FindElement(
                By.LinkText("Clases deportivas"));

            if (enlace.Displayed && enlace.Enabled)
            {
                enlace.Click();
                return true;
            }

            return false;
        }
        // Si el documento cambia, volvemos a localizar el enlace
        catch (UnknownErrorException ex)
            when (ex.Message.Contains(
                "Node with given id does not belong to the document"))
        {
            return false;
        }
    });

    listarClases_PO.WaitForBeingVisible(
        By.Id("tipoDeporte"));
}
        [Theory]
[InlineData("Tenis", "", "Clase de tenis", "Tenis", "Miguel")]
[InlineData("", "Laura", "Entrenamiento de futbol", "Futbol", "Laura")]
[InlineData("Tenis", "Miguel", "Clase de tenis", "Tenis", "Miguel")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC4_FA1_FiltrarClases(
            string filtroDeporte,
            string filtroMonitor,
            string descripcion,
            string deporte,
            string monitor)
        {
            // Arrange
            PasosIniciales();

            var clasesEsperadas = new List<string[]>
            {
                new string[] { descripcion, deporte, monitor }
            };

            // Act
            listarClases_PO.FiltrarClases(
                filtroDeporte, filtroMonitor);

            // Assert
            Assert.True(
                listarClases_PO.ComprobarListaClases(clasesEsperadas));
        }
        [Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FA1_FiltrarPorFecha()
{
    // Arrange
    PasosIniciales();

    var clasesEsperadas = new List<string[]>
    {
        new string[] { "Clase de tenis", "Tenis", "Miguel" }
    };

    // Act
    listarClases_PO.FiltrarClases(
        "", "", new DateTime(2026, 10, 7));

    // Assert
    Assert.True(
        listarClases_PO.ComprobarListaClases(clasesEsperadas));
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FA1_FiltrarSinResultados()
{
    // Arrange
    PasosIniciales();

    // Act
    listarClases_PO.FiltrarClases("Tenis", "Laura");

    // Assert
    Assert.Equal(
        "No hay clases deportivas con esos criterios.",
        listarClases_PO.ObtenerMensajeError());
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FB_AgregarClase()
{
    // Arrange
    PasosIniciales();

    listarClases_PO.FiltrarClases("Tenis", "Miguel");

    var clasesEsperadas = new List<string[]>
    {
        new string[] { "Clase de tenis" }
    };

    // Act
    listarClases_PO.AgregarClase("Clase de tenis");

    // Assert
    Assert.True(
        listarClases_PO.ComprobarCarrito(clasesEsperadas));
}
[Theory]
[InlineData(2, "25,00 €")]
[InlineData(3, "37,50 €")]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FB_ModificarPlazas(
    int plazas, string subtotalEsperado)
{
    // Arrange
    PasosIniciales();

    listarClases_PO.FiltrarClases("Tenis", "Miguel");
    listarClases_PO.AgregarClase("Clase de tenis");

    // Act
    listarClases_PO.CambiarPlazas("Clase de tenis", plazas);

    // Assert
    Assert.True(listarClases_PO.ComprobarSubtotal(
        "Clase de tenis", subtotalEsperado));
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FA2_EliminarClase()
{
    // Arrange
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

    // Act
    listarClases_PO.EliminarClase("Clase de tenis");

    // Assert
    Assert.True(
        listarClases_PO.ComprobarPrecioTotal("10,00 €"));

    Assert.True(
        listarClases_PO.ComprobarCarrito(clasesEsperadas));
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_FA3_CarritoVacio()
{
    // Arrange
    PasosIniciales();

    // Comprobamos que inicialmente está deshabilitado
    Assert.True(
        listarClases_PO.ComprobarInscribirseDeshabilitado());

    listarClases_PO.FiltrarClases("Tenis", "Miguel");
    listarClases_PO.AgregarClase("Clase de tenis");

    // Esperamos a que se habilite el botón
    listarClases_PO.WaitForBeingClickable(
        By.Id("inscribirse"));

    // Act
    listarClases_PO.EliminarClase("Clase de tenis");

    // Esperamos a que Blazor actualice el botón
    var wait = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(10));

    wait.IgnoreExceptionTypes(
        typeof(StaleElementReferenceException));

    // Assert
    Assert.True(wait.Until(driver =>
        listarClases_PO.ComprobarInscribirseDeshabilitado()));
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
[Trait("DatabaseState", "NoAvailableClasses")]
public void UC4_FA0_SinClasesDisponibles()
{
    // Arrange
    // Precondición: todas las clases tienen 0 plazas disponibles

    // Act
    PasosIniciales();

    // Assert
    Assert.Equal(
        "No hay clases deportivas con esos criterios.",
        listarClases_PO.ObtenerMensajeError());

    Assert.True(
        listarClases_PO.ComprobarTablaClasesAusente());

    Assert.True(
        listarClases_PO.ComprobarInscribirseDeshabilitado());
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_Precondicion_UsuarioNoAutenticado()
{
    // Arrange: no iniciamos sesión

    // Act: intentamos acceder directamente al SELECT
    _driver.Navigate().GoToUrl(
        _URI + "inscripciones/clases");

    var wait = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(30));

    // Assert: comprobamos que nos redirige al login
    Assert.True(wait.Until(driver =>
        new Uri(driver.Url).AbsolutePath == "/Account/Login"));
}
[Fact]
[Trait("LevelTesting", "Functional Testing")]
public void UC4_Precondicion_UsuarioNoCliente()
{
    // Arrange: iniciamos sesión como administrador
    var password = Environment.GetEnvironmentVariable(
        "CU4_ADMIN_TEST_PASSWORD")
        ?? throw new InvalidOperationException(
            "Falta configurar la contraseña del administrador.");

    Perform_login("elena@uclm.es", password);

    var wait = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(30));

    wait.IgnoreExceptionTypes(
        typeof(StaleElementReferenceException),
        typeof(NoSuchElementException));

    // Esperamos a que el administrador haya iniciado sesión
    wait.Until(driver =>
        driver.FindElement(By.LinkText("elena@uclm.es")).Displayed);

    // Act
    _driver.Navigate().GoToUrl(
        _URI + "inscripciones/clases");

    // Assert: comprobamos la redirección
    Assert.True(wait.Until(driver =>
        new Uri(driver.Url).AbsolutePath.Equals(
            "/Account/AccessDenied",
            StringComparison.OrdinalIgnoreCase)));

    // Comprobamos el mensaje mostrado
    Assert.Contains("Access denied",
        _driver.FindElement(By.TagName("body")).Text);
}
    }
}