using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetAllModulos:IRequest<List<ModuloDTO>>
    {
    }
}
