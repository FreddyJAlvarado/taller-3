using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiVehiculoCliente.Models
{
    /// <summary>
    /// Representa un cliente en el sistema
    /// </summary>
    [Table("cliente")]
    public class Cliente
    {
        /// <summary>
        /// Identificador único del cliente
        /// </summary>
        [Key]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// Cédula del cliente
        /// </summary>
        [Required]
        [Column("cedula")]
        public string? Cedula { get; set; }

        /// <summary>
        /// Nombre del cliente
        /// </summary>
        [Required]
        [Column("nombre")]
        public string? Nombre { get; set; }

        /// <summary>
        /// Teléfono del cliente
        /// </summary>
        [Required]
        [Column("telefono")]
        public string? Telefono { get; set; }
    }
}
