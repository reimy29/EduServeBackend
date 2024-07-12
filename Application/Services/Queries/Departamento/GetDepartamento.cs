using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Departamento
{
    public class GetDepartamento : IRequest<DepartamentoDTO>
    {
        public Guid IdDepartamento { get; set; }
    }
}
