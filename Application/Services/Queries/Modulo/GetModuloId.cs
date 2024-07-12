using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modulo
{
    public class GetModuloId : IRequest<ModuloDTO>
    {
        public Guid IdModulo { get; set; }
    }
}
