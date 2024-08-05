using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.provincia
{
    public class GetAllProvinciaHandler : IRequestHandler<GetAllProvincia, List<ProvinciaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllProvinciaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProvinciaDTO>> Handle(GetAllProvincia request, CancellationToken cancellationToken)
        {
            var getprovincias = await _context.Provincia
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var provincias = _mapper.Map<List<ProvinciaDTO>>(getprovincias);
            return provincias;
        }
    }
}
