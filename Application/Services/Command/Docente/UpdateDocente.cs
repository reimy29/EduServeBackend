using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class UpdateDocente : IRequest<DocenteDTO>
    {
        public Guid? IdDocente { get; set; }
        public string? Cv { get; set; }
    }
}
