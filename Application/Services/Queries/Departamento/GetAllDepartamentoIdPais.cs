using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Departamento
{
    public class GetAllDepartamentoIdPais : IRequest<List<DepartamentoDTO>>
    {
        public Guid? IdPais { get; set; }
    }
}
