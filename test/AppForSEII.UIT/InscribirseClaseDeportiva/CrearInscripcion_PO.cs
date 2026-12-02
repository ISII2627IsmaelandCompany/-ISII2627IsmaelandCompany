using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscribirseClaseDeportiva
{
    public class CrearInscripcion_PO : PageObject
    {
        // Localizadores de los datos personales del cliente
        private By _nombreBy = By.Id("nombre");
        private By _apellidosBy = By.Id("apellidos");
        private By _dniBy = By.Id("dni");
        private By _emailBy = By.Id("email");
        private By _telefonoBy = By.Id("telefono");

        // Localizadores de las clases y el precio total
        private By _tablaClasesBy = By.Id("tablaClasesSeleccionadas");
        private By _precioTotalBy = By.Id("precioTotal");

        // Localizadores de los datos del pago
        private By _metodoPagoBy = By.Id("metodoPago");
        private By _datosPagoBy = By.Id("datosPago");

        // Localizadores de los botones
        private By _modificarClasesBy = By.Id("modificarClases");
        private By _guardarInscripcionBy = By.Id("guardarInscripcion");

        // Localizadores de los errores
        private By _erroresValidacionBy = By.Id("erroresValidacion");
        private By _mensajeErrorBy = By.Id("mensajeError");

        public CrearInscripcion_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        // Comprobamos que los datos personales mostrados coinciden
// con los datos del cliente que ha iniciado sesión
public bool ComprobarDatosCliente(
    string nombre,
    string apellidos,
    string dni,
    string email,
    string telefono)
{
    WaitForBeingVisible(_nombreBy);

    return _driver.FindElement(_nombreBy).Text == nombre
        && _driver.FindElement(_apellidosBy).Text == apellidos
        && _driver.FindElement(_dniBy).Text == dni
        && _driver.FindElement(_emailBy).Text == email
        && _driver.FindElement(_telefonoBy).Text == telefono;
}
// Comprobamos que las clases seleccionadas coinciden
// con las clases esperadas
public bool ComprobarClasesSeleccionadas(
    List<string[]> clasesEsperadas)
{
    WaitForBeingVisible(_tablaClasesBy);

    return CheckBodyTable(clasesEsperadas, _tablaClasesBy);
}

// Comprobamos que el precio total de la inscripción es correcto
public bool ComprobarPrecioTotal(string precioEsperado)
{
    WaitForBeingVisible(_precioTotalBy);

    return _driver.FindElement(_precioTotalBy).Text.Trim()
        == precioEsperado;
}
// Rellenamos los datos del pago
public void RellenarDatosPago(
    string metodoPago, string datosPago)
{
    WaitForBeingVisible(_metodoPagoBy);

    // Seleccionamos el método de pago del desplegable
    var selector = new SelectElement(
        _driver.FindElement(_metodoPagoBy));

    selector.SelectByText(metodoPago);

    // Introducimos los datos del pago
    _driver.FindElement(_datosPagoBy).Clear();
    _driver.FindElement(_datosPagoBy).SendKeys(datosPago);
}

// Pulsamos el botón para guardar la inscripción
public void PulsarGuardar()
{
    WaitForBeingClickable(_guardarInscripcionBy);
    _driver.FindElement(_guardarInscripcionBy).Click();
}

// Obtenemos el mensaje de validación del formulario
public string ObtenerErrorValidacion()
{
    WaitForBeingVisible(_erroresValidacionBy);

    return _driver.FindElement(_erroresValidacionBy).Text;
}
// Introducimos las observaciones de una clase concreta
public void RellenarObservaciones(
    int claseId, string observaciones)
{
    var observacionesBy = By.Id("observaciones_" + claseId);

    WaitForBeingVisible(observacionesBy);

    _driver.FindElement(observacionesBy).Clear();
    _driver.FindElement(observacionesBy).SendKeys(observaciones);
}

// Volvemos al Select para modificar las clases
public void PulsarModificarClases()
{
    WaitForBeingClickable(_modificarClasesBy);
    _driver.FindElement(_modificarClasesBy).Click();
}

// Comprobamos que se conservan los datos del pago
public bool ComprobarDatosPago(
    string metodoEsperado, string datosEsperados)
{
    WaitForBeingVisible(_metodoPagoBy);

    var selector = new SelectElement(
        _driver.FindElement(_metodoPagoBy));

    return selector.SelectedOption.Text == metodoEsperado
        && _driver.FindElement(_datosPagoBy)
            .GetAttribute("value") == datosEsperados;
}

// Comprobamos que se conservan las observaciones
public bool ComprobarObservaciones(
    int claseId, string observacionesEsperadas)
{
    var observacionesBy = By.Id("observaciones_" + claseId);

    WaitForBeingVisible(observacionesBy);

    return _driver.FindElement(observacionesBy)
        .GetAttribute("value") == observacionesEsperadas;
}
// Comprobamos que se navega al Details de la inscripción creada
public bool ComprobarInscripcionCreada()
{
    var wait = new WebDriverWait(
        _driver, TimeSpan.FromSeconds(30));

    return wait.Until(driver =>
    {
        var url = new Uri(driver.Url);

        return url.AbsolutePath == "/inscripciones/clases/detalles"
            && url.Query.StartsWith("?id=")
            && int.TryParse(url.Query.Substring(4), out int id)
            && id > 0;
    });
}
    }
}