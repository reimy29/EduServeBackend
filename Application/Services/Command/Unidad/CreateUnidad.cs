using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class CreateUnidad : IRequest<UnidadDTO>
    {
        public int NroUnidad { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public byte[]? Documento { get; set; }
        public string? NombreDocumento { get; set; }
        public Guid IdModulo { get; set; }
    }
}
