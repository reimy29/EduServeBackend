namespace EduServer_Plataform.Domain.Models
{
    public class BaseEntity
    {
        public string CreadoPor { get; set; } = string.Empty;
        public DateTime CreadoEn { get; private set; } = DateTime.Now;
        public string? ActualizadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        public string? EliminadoPor { get; set; }
        public DateTime? EliminadoEn { get; set; }
        public bool Habilitado { get; set; } = true;
    }
}
