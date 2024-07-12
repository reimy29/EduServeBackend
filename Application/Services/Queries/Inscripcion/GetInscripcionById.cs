using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Inscripcion
{
    public class GetInscripcionById : IRequest<InscripcionDTO>
    {
        public Guid IdInscripcion { get; set; }
    }
}
