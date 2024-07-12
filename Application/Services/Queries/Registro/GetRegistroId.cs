using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetRegistroId : IRequest<RegistroDTO>
    {
        public Guid IdRegistro { get; set; }
    }
}
