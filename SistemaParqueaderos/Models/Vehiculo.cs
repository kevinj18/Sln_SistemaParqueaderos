using System.ComponentModel.DataAnnotations;

namespace SistemaParqueaderos.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria")]
        [StringLength(50, ErrorMessage = "La placa no puede tener más de 50 caracteres")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "El tipo de vehículo es obligatorio")]
        [StringLength(20, ErrorMessage = "El tipo de vehículo no puede tener más de 20 caracteres")]
        public string TipoVehiculo { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria")]
        [DataType(DataType.DateTime, ErrorMessage = "La fecha de ingreso debe ser una fecha válida")]
        public DateTime FechaIngreso { get; set; }
        public bool Activo { get; set; }
    }
}
