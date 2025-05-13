using EduServer_Plataform.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduServer_Plataform.Domain.Models
{
    public class Notificacion
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid IdUsuarioDestino { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [ForeignKey("Estudiante")]
        public Guid? IdEstudiante { get; set; }
        public Estudiante? Estudiante { get; set; }
        public bool Leido { get; set; } = false;
        public DateTime? FechaLeido { get; set; }
        public string RolDestino { get; set; } = string.Empty;
        public string? ObservacionAuditoria { get; set; }  //registrar marcado como leido hora y fecha

    }
}
