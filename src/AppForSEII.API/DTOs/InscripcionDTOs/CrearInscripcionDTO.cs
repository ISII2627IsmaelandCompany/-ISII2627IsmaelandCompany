
using AppForSEII.API.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.InscripcionDTOs
{
    // DTO que recoge los datos necesarios para crear una inscripción.
    public class CrearInscripcionDTO
    {
        // Nombre de usuario del cliente que realiza la inscripción.
        [Required]
        public string NombreUsuarioCliente { get; set; } = string.Empty;

        // Método de pago elegido por el cliente.
        [Required]
        public MetodoPago MetodoPago { get; set; }

        // Competiciones seleccionadas y sus posibles problemas físicos.
        [Required]
        [MinLength(1, ErrorMessage = "Debe seleccionar al menos una competición.")]
        public IList<InscripcionItemDTO> CompeticionesSeleccionadas { get; set; }
            = new List<InscripcionItemDTO>();
    }
}
