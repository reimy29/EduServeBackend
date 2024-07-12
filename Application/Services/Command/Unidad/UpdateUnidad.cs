using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class UpdateUnidad : IRequest<int>
    {
        public Guid IdUnidad { get; set; }
        public string NroUnidad { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Documento { get; set; }
        public Guid? IdModulo { get; set; }
    }
}
