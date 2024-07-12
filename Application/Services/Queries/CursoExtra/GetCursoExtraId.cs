using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.CursoExtra
{
    public class GetCursoExtraId : IRequest<CursoExtraDTO>
    {
        public Guid IdCursoExtra { get; set; }
    }
}
