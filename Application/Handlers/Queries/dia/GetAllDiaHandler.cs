using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Queries.Dia;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.dia
{
    public class GetAllDiaHandler : IRequestHandler<GetAllDia, List<DiaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllDiaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<DiaDTO>> Handle(GetAllDia request, CancellationToken cancellationToken)
        {
            var getdias = await _context.Dia
                .Where(i => i.Habilitado == true)
                .ToListAsync(cancellationToken);

            var diasDeLaSemana = new Dictionary<string, int>
            {
                { "Lunes", 1 },
                { "Martes", 2 },
                { "Miércoles", 3 },
                { "Jueves", 4 },
                { "Viernes", 5 },
                { "Sábado", 6 },
                { "Domingo", 7 }
            };

            // Asumiendo que DiaDTO tiene una propiedad Nombre
            var dias = _mapper.Map<List<DiaDTO>>(getdias)
                .OrderBy(d => diasDeLaSemana[d.Nombre])
                .ToList();

            return dias;
        }
    }
}
