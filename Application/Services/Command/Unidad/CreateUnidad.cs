using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class CreateUnidad : IRequest<Guid>
    {
        public string NroUnidad { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Documento { get; set; }
        public Guid IdModulo { get; set; }
    }
}
