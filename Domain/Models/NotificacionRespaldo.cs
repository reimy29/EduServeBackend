namespace EduServer_Plataform.Domain.Models
{
    public class NotificacionRespaldo
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NombreEstudiante { get; set; } = string.Empty;
        public string GrupoEstudiante { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaLeido { get; set; }
        public DateTime FechaRespaldo { get; set; } = DateTime.UtcNow;
    }
}
