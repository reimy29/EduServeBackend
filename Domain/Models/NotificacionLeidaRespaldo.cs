using System;
using System.ComponentModel.DataAnnotations;

namespace EduServer_Plataform.Domain.Models
{
    public class NotificacionLeidaRespaldo
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid IdEstudiante { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreEstudiante { get; set; } = string.Empty;

        [Required]
        public DateTime FechaEnvio { get; set; }

        [Required]
        public DateTime FechaLectura { get; set; }

        [Required]
        [MaxLength(300)]
        public string MensajeAdministrativoBase { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Observacion { get; set; } = null;
    }
}
