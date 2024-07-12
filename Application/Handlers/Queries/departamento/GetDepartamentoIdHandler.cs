using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.departamento
{
    public class GetDepartamentoIdHandler : IRequestHandler<GetDepartamentoId, DepartamentoDTO>
    {
        private readonly IDepartamento _IDepartamento;

        public GetDepartamentoIdHandler(IDepartamento departamento)
        {
            _IDepartamento = departamento;
        }

        public async Task<DepartamentoDTO> Handle(GetDepartamentoId request, CancellationToken cancellationToken)
        {
            var departamento = await _IDepartamento.ObtenerDepartamentoId(request.IdDepartamento);

            if (departamento == null) 
            {
                throw new Exception("No se encontro el registro del departamento");
            }

            return departamento;
        }
    }
}
