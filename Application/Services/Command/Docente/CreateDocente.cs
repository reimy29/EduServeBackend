using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class CreateDocente : IRequest<DocenteDTO>
    {
        public Guid IdPersona { get; set; }
        public byte[]? Cv { get; set; }
    }
}
