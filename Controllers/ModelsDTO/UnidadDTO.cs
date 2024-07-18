using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class UnidadDTO : BaseEntity
    {
        public Guid IdUnidad { get; set; }
        public int NroUnidad { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public byte[]? Documento { get; set; }
        public string? NombreDocumento { get; set; }
        public Guid IdModulo { get; set; }
    }
}
