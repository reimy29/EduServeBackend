using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Docente
{
    public class GetDocenteId : IRequest<DocenteDTO>
    {
        public Guid IdPersona { get; set; }
    }
}
