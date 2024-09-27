using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.departamento
{
    public class GetDepartamentosByPaisIdHandler : IRequestHandler<GetAllDepartamentoIdPais, List<DepartamentoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetDepartamentosByPaisIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<DepartamentoDTO>> Handle(GetAllDepartamentoIdPais request, CancellationToken cancellationToken)
        {
            var departamentos = await _context.Departamento
                .Where(d => d.IdPais == request.IdPais && d.Habilitado == true) // Filtrar por IdPais y Habilitado
                .OrderByDescending(e => e.CreadoEn) // Ordenar de forma descendente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<DepartamentoDTO>>(departamentos);
        }
    }
}
