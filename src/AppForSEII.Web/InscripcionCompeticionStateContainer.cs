
using AppForSEII.Web.API;
using System.Linq;

namespace AppForSEII.Web
{
    // Clase que almacena y gestiona el estado de la inscripción a competiciones.
    public class InscripcionCompeticionStateContainer
    {
        // Inscripción que estamos preparando.
        public CrearInscripcionDTO Inscripcion { get; set; } = new CrearInscripcionDTO
        {
            CompeticionesSeleccionadas = new List<InscripcionItemDTO>()
        };

        // Almacenamos el método de pago seleccionado en el formulario.
        public MetodoPago? MetodoPagoSeleccionado { get; set; }

        // Diccionario que relaciona el ID de cada competición con sus datos originales.
        private Dictionary<int, CompeticionForInscripcionDTO> competicionesSeleccionadas =
            new Dictionary<int, CompeticionForInscripcionDTO>();

        // Permite consultar las competiciones seleccionadas sin modificarlas directamente.
        public IReadOnlyDictionary<int, CompeticionForInscripcionDTO> CompeticionesSeleccionadas
        {
            get
            {
                return competicionesSeleccionadas;
            }
        }

        // Propiedad que devuelve el precio total de las competiciones seleccionadas.
        public double PrecioTotal
        {
            get
            {
                return competicionesSeleccionadas.Values.Sum(c => c.Precio);
            }
        }

        // Evento al que se suscriben los componentes para recibir avisos de cambios.
        public event Action? OnChange;

        // Método que notifica a los componentes que el estado ha cambiado.
        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddCompeticionToInscripcion(CompeticionForInscripcionDTO competicion)
        {
            // Evitar añadir una competición que ya está en el carrito.
            if (Inscripcion.CompeticionesSeleccionadas.Any(
                c => c.IdCompeticion == competicion.Id))
            {
                return;
            }

            // Añadir el DTO que necesita la API.
            Inscripcion.CompeticionesSeleccionadas.Add(
                new InscripcionItemDTO
                {
                    IdCompeticion = competicion.Id,
                    ProblemasFisicos = null
                });

            // Guardar los datos completos para mostrar la competición y calcular el precio.
            competicionesSeleccionadas.Add(competicion.Id, competicion);

            // Notificar a los componentes suscritos que el estado ha cambiado.
            NotifyStateChanged();
        }

        // Método que elimina una competición de la inscripción.
        public void RemoveCompeticionFromInscripcion(int idCompeticion)
        {
            var competicion = Inscripcion.CompeticionesSeleccionadas.FirstOrDefault(
                c => c.IdCompeticion == idCompeticion);

            // Si la competición existe en la inscripción, la eliminamos.
            if (competicion != null)
            {
                Inscripcion.CompeticionesSeleccionadas.Remove(competicion);

                // Eliminamos también los datos completos del diccionario.
                competicionesSeleccionadas.Remove(idCompeticion);

                NotifyStateChanged();
            }
        }

        // Método que vacía el carrito.
        public void VaciarCarrito()
        {
            if (Inscripcion.CompeticionesSeleccionadas.Count > 0)
            {
                Inscripcion.CompeticionesSeleccionadas.Clear();
                competicionesSeleccionadas.Clear();

                NotifyStateChanged();
            }
        }

        // Método que se llama cuando la inscripción se ha procesado correctamente.
        public void InscripcionProcesada()
        {
            Inscripcion = new CrearInscripcionDTO
            {
                CompeticionesSeleccionadas = new List<InscripcionItemDTO>()
            };

            MetodoPagoSeleccionado = null;
            competicionesSeleccionadas.Clear();

            NotifyStateChanged();
        }
    }
}
