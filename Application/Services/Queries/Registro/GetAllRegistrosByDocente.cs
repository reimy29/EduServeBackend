using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetAllRegistrosByDocente : IRequest<List<RegistroDTO>>
    {
        public Guid IdDocente { get; set; }
    }
}
