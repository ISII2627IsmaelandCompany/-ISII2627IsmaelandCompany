
using System;
using System.ComponentModel.DataAnnotations;
using DataType = System.ComponentModel.DataAnnotations.DataType;

namespace AppForSEII.API.DTOs.InscripcionDTOs
{
    // DTO que representa una competición dentro de una inscripción.
    // También lo utilizaremos para recibir las competiciones seleccionadas en el POST.
    public class InscripcionItemDTO
    {
        // Constructor vacío para poder crear el objeto sin pasarle datos inicialmente.
        public InscripcionItemDTO()
        {
        }

        // Constructor que inicializa todas las propiedades con los datos proporcionados.
        public InscripcionItemDTO(int idCompeticion, string nombre, string lugar, DateTime fecha, decimal precio, string? problemasFisicos)
        {
            IdCompeticion = idCompeticion;
            Nombre = nombre;
            Lugar = lugar;
            Fecha = fecha;
            Precio = precio;
            ProblemasFisicos = problemasFisicos;
        }

        // Identificador de la competición.
        // Debe ser mayor que 0.
        [Range(1, int.MaxValue,
            ErrorMessage = "El identificador de la competición debe ser mayor que 0.")]
        public int IdCompeticion { get; set; }

        // Nombre de la competición.
        // Puede ser nulo cuando se utiliza el DTO para crear una inscripción.
        public string? Nombre { get; set; }

        // Lugar donde se celebra la competición.
        // Puede ser nulo cuando se utiliza el DTO para crear una inscripción.
        public string? Lugar { get; set; }

        // Fecha de celebración de la competición.
        // Se indica que queremos mostrarla como una fecha, sin la hora.
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime Fecha { get; set; }

        // Precio de la competición.
        // No puede ser negativo y se representa como una cantidad monetaria.
        [DataType(DataType.Currency)]
        [Range(0, 9999999999.99)]
        public decimal Precio { get; set; }

        // Problemas físicos indicados por el cliente.
        // Es opcional y no puede superar los 200 caracteres.
        [StringLength(200)]
        public string? ProblemasFisicos { get; set; }

        // Comprueba si dos objetos InscripcionItemDTO tienen los mismos valores.
        public override bool Equals(object? obj)
        {
            return obj is InscripcionItemDTO dto &&
                   IdCompeticion == dto.IdCompeticion &&
                   Nombre == dto.Nombre &&
                   Lugar == dto.Lugar &&
                   Fecha == dto.Fecha &&
                   Precio == dto.Precio &&
                   ProblemasFisicos == dto.ProblemasFisicos;
        }

        // Genera un código hash utilizando las propiedades del objeto.
        // Se utiliza, entre otras cosas, para trabajar con colecciones y comparaciones.
        public override int GetHashCode()
        {
            return HashCode.Combine(
                IdCompeticion, Nombre, Lugar, Fecha, Precio, ProblemasFisicos);
        }
    }
}
