using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.departamento
{
    public class GetDepartamentoHandler : IRequestHandler<GetDepartamento, DepartamentoDTO>
    {
        private readonly IDepartamento _IDepartamento;

        public GetDepartamentoHandler(IDepartamento departamento)
        {
            _IDepartamento = departamento;
        }

        public async Task<DepartamentoDTO> Handle(GetDepartamento request, CancellationToken cancellationToken)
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
