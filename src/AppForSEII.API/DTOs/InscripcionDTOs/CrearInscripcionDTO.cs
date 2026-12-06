
using AppForSEII.API.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AppForSEII.API.DTOs.InscripcionDTOs
{
    // DTO que recoge los datos necesarios para crear una inscripción.
    public class CrearInscripcionDTO
    {
        [Required]
        public string NombreUsuarioCliente { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        public string DNI { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Telefono { get; set; } = string.Empty;

        [Required]
        public MetodoPago MetodoPago { get; set; }

        [Required]
        public string DatosPago { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Debe seleccionar al menos una competición.")]
        public IList<InscripcionItemDTO> CompeticionesSeleccionadas { get; set; }
            = new List<InscripcionItemDTO>();
        // Comprueba si dos objetos CrearInscripcionDTO tienen los mismos valores.
        // Comprueba si dos objetos CrearInscripcionDTO tienen los mismos valores.
        public override bool Equals(object? obj)
        {
            if (obj is not CrearInscripcionDTO dto)
                return false;

            bool mismasCompeticiones =
                (CompeticionesSeleccionadas == null && dto.CompeticionesSeleccionadas == null) ||
                (CompeticionesSeleccionadas != null &&
                 dto.CompeticionesSeleccionadas != null &&
                 CompeticionesSeleccionadas.SequenceEqual(dto.CompeticionesSeleccionadas));

            return NombreUsuarioCliente == dto.NombreUsuarioCliente &&
                   Nombre == dto.Nombre &&
                   Apellidos == dto.Apellidos &&
                   DNI == dto.DNI &&
                   Email == dto.Email &&
                   Telefono == dto.Telefono &&
                   MetodoPago == dto.MetodoPago &&
                   DatosPago == dto.DatosPago &&
                   mismasCompeticiones;
        }

        // Genera un código hash utilizando las propiedades del objeto.
        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(NombreUsuarioCliente);
            hash.Add(Nombre);
            hash.Add(Apellidos);
            hash.Add(DNI);
            hash.Add(Email);
            hash.Add(Telefono);
            hash.Add(MetodoPago);
            hash.Add(DatosPago);

            if (CompeticionesSeleccionadas == null)
            {
                hash.Add(-1);
            }
            else
            {
                foreach (var competicion in CompeticionesSeleccionadas)
                {
                    hash.Add(competicion);
                }
            }

            return hash.ToHashCode();
        }
    }
}
