namespace EduServer_Plataform.Domain.Models
{
    public class BaseEntity
    {
        public string? CreadoPor { get; set; } = null; 
        public DateTime CreadoEn { get; private set; } = DateTime.Now; 
        public string? ActualizadoPor { get; set; } = null;
        public DateTime? ActualizadoEn { get; set; } = DateTime.Now;  
        public string? EliminadoPor { get; set; } = null; 
        public DateTime? EliminadoEn { get; set; } = null; 
        public bool Habilitado { get; set; } = true;
    }
}
