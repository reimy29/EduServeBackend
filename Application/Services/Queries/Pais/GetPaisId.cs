using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Pais
{
    public class GetPaisId : IRequest<PaisDTO>
    {
        public Guid IdPais { get; set; }
    }
}
