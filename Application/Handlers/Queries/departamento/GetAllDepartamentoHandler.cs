using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.departamento
{
    public class GetAllDepartamentoHandler : IRequestHandler<GetAllDepartamento, List<DepartamentoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllDepartamentoHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<DepartamentoDTO>> Handle(GetAllDepartamento request, CancellationToken cancellationToken)
        {
            var getdepartamentos = await _context.Departamento
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var departamentos = _mapper.Map<List<DepartamentoDTO>>(getdepartamentos);
            return departamentos;
        }
    }
}
