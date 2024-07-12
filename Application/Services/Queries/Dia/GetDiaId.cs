using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Dia
{
    public class GetDiaId : IRequest<DiaDTO>
    {
        public Guid IdDia { get; set; }
    }
}
