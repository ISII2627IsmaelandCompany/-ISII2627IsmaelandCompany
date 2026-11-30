
using System;
using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.InscripcionDTOs
{
    // DTO que representa una competición disponible para inscribirse.
    public class CompeticionForInscripcionDTO
    {
        // Constructor vacío.
        public CompeticionForInscripcionDTO()
        {
        }

        // Constructor que inicializa todos los datos de la competición.
        public CompeticionForInscripcionDTO(
            int id,
            string nombre,
            string lugar,
            string tipoDeporte,
            DateTime fecha,
            int plazas,
            decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Lugar = lugar;
            TipoDeporte = tipoDeporte;
            Fecha = fecha;
            Plazas = plazas;
            Precio = precio;
        }

        // Identificador de la competición.
        public int Id { get; set; }

        // Nombre de la competición.
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres")]
        public string Nombre { get; set; } = "Competición";

        // Lugar donde se celebra.
        [StringLength(100, ErrorMessage = "El lugar no puede superar los 100 caracteres")]
        public string Lugar { get; set; } = "Lugar";

        // Tipo de deporte de la competición.
        [Required]
        public string TipoDeporte { get; set; } = string.Empty;

        // Fecha de celebración.
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime Fecha { get; set; } = DateTime.Today;

        // Número de plazas disponibles inicialmente.
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Las plazas no pueden ser negativas")]
        public int Plazas { get; set; } = 0;

        // Precio de inscripción.
        [Required]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        [Range(typeof(decimal), "0", "9999999999.99", ErrorMessage = "El precio no puede ser negativo")]
        public decimal Precio { get; set; } = 0;

        // Comprueba si dos DTO tienen los mismos datos.
        public override bool Equals(object? obj)
        {
            return obj is CompeticionForInscripcionDTO dto &&
                   Id == dto.Id &&
                   Nombre == dto.Nombre &&
                   Lugar == dto.Lugar &&
                   TipoDeporte == dto.TipoDeporte &&
                   Fecha == dto.Fecha &&
                   Plazas == dto.Plazas &&
                   Precio == dto.Precio;
        }

        // Genera un código hash utilizando las propiedades del DTO.
        public override int GetHashCode()
        {
            return HashCode.Combine(
                Id, Nombre, Lugar, TipoDeporte, Fecha, Plazas, Precio);
        }
    }
}
