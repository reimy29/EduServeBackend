using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modalidad
{
    public class GetModalidadId : IRequest<ModalidadDTO>
    {
        public Guid IdModalidad { get; set; }
    }
}
