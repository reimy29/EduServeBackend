using AutoMapper;
using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class UpdateDocenteIdiomaHandler : IRequestHandler<UpdateDocenteIdioma, DocenteIdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateDocenteIdiomaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<DocenteIdiomaDTO> Handle(UpdateDocenteIdioma request, CancellationToken cancellationToken)
        {
            var docenteidioma = (DocenteIdioma)_httpContextAccessor.HttpContext.Items["DocenteIdioma"];

            docenteidioma.IdDocente = request.IdDocente ?? docenteidioma.IdDocente;
            docenteidioma.IdIdioma = request.IdIdioma ?? docenteidioma.IdIdioma;
            docenteidioma.ActualizadoEn = DateTime.Now;
            docenteidioma.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var docenteidiomaActualizado = _mapper.Map<DocenteIdiomaDTO>(docenteidioma);
            return docenteidiomaActualizado;
        }
    }
}
