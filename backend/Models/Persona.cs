using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Persona
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string DocumentoIdentidad { get; set; } = string.Empty;

        [Required]
        [MaxLength(3)]
        public string TipoDocumento { get; set; } = string.Empty; // CC, CE, PA

        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Phone]
        public string Telefono { get; set; } = string.Empty;
    }
}
