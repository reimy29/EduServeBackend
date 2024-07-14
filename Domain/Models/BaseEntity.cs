namespace EduServer_Plataform.Domain.Models
{
    public class BaseEntity
    {
        public string? CreadoPor { get; set; } = string.Empty; 
        public DateTime CreadoEn { get; private set; } = DateTime.Now; 
        public string? ActualizadoPor { get; set; } = string.Empty;
        public DateTime? ActualizadoEn { get; set; } = DateTime.Now;  
        public string? EliminadoPor { get; set; } = string.Empty; 
        public DateTime? EliminadoEn { get; set; }
        public bool Habilitado { get; set; } = true;
    }
}
