using AppForSEII.Web.API;
using System.Linq;

namespace AppForSEII.Web
{
    // Clase que almacena y gestiona el estado de la inscripción a competiciones
    public class InscripcionCompeticionStateContainer
    {   // Inscripción que estamos preparando
        public CrearInscripcionDTO Inscripcion { get; set; } = new CrearInscripcionDTO
        {
            CompeticionesSeleccionadas = new List<CompeticionSeleccionadaDTO>()
        };
        // Diccionario que relaciona el ID de cada competición con sus datos originales
        private Dictionary<int, CompeticionForInscripcionDTO> competicionesSeleccionadas =
            new Dictionary<int, CompeticionForInscripcionDTO>();
        // Permite consultar las competiciones seleccionadas sin modificarlas directamente
        public IReadOnlyDictionary<int, CompeticionForInscripcionDTO> CompeticionesSeleccionadas
        {
            get
            {
                return competicionesSeleccionadas;
            }
        }
        // Propiedad que devuelve el precio total de las competiciones seleccionadas
        public double PrecioTotal
        {
            get
            {
                return competicionesSeleccionadas.Values.Sum(c => c.Precio);
            }
        }
        public event Action? OnChange;// Evento al que se suscriben los componentes para recibir avisos de cambios
        private void NotifyStateChanged() => OnChange?.Invoke();// Método privado que notifica que el estado de la inscripción ha cambiado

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
                new CompeticionSeleccionadaDTO
                {
                    IdCompeticion = competicion.Id,
                    ProblemasFisicos = null
                });

            // Guardar los datos completos para mostrar la competición y calcular el precio.
            competicionesSeleccionadas.Add(competicion.Id, competicion);

            NotifyStateChanged();// Notificar a los componentes suscritos que el estado ha cambiado.
        }

        public void RemoveCompeticionFromInscripcion(int idCompeticion)// Método que elimina una competición de la inscripción
        {
            var competicion = Inscripcion.CompeticionesSeleccionadas.FirstOrDefault(
                c => c.IdCompeticion == idCompeticion);

            if (competicion != null)// Si la competición existe en la inscripción, la eliminamos
            {
                Inscripcion.CompeticionesSeleccionadas.Remove(competicion);// Eliminamos la competición de la lista de competiciones seleccionadas
                competicionesSeleccionadas.Remove(idCompeticion);// Eliminamos también los datos completos de la competición del diccionario

                NotifyStateChanged();
            }
        }

        public void VaciarCarrito()//
        {// Método que vacía la inscripción, eliminando todas las competiciones seleccionadas
            if (Inscripcion.CompeticionesSeleccionadas.Count > 0)
            {
                Inscripcion.CompeticionesSeleccionadas.Clear();
                competicionesSeleccionadas.Clear();

                NotifyStateChanged();
            }
        }

        public void InscripcionProcesada()// Método que se llama cuando la inscripción ha sido procesada con éxito
        {
            Inscripcion = new CrearInscripcionDTO
            {
                CompeticionesSeleccionadas = new List<CompeticionSeleccionadaDTO>()
            };

            competicionesSeleccionadas.Clear();

            NotifyStateChanged();
        }
    }
}