using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiVehiculoCliente.Models
{
    /// <summary>
    /// Representa un vehículo en el sistema
    /// </summary>
    [Table("vehiculo")]
    public class Vehiculo
    {
        /// <summary>
        /// Identificador único del vehículo
        /// </summary>
        [Key]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// Placa del vehículo
        /// </summary>
        [Required]
        [Column("placa")]
        public string? Placa { get; set; }

        /// <summary>
        /// Provincia del vehículo
        /// </summary>
        [Required]
        [Column("provincia")]
        public string? Provincia { get; set; }
    }
}
