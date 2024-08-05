using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.provincia
{
    public class GetAllProvinciasByDepartamentoIdHandler : IRequestHandler<GetAllProvinciasByDepartamentoId, List<ProvinciaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllProvinciasByDepartamentoIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProvinciaDTO>> Handle(GetAllProvinciasByDepartamentoId request, CancellationToken cancellationToken)
        {
            var provincias = await _context.Provincia
                .Where(p => p.IdDepartamento == request.IdDepartamento)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ProvinciaDTO>>(provincias);
        }
    }
}
