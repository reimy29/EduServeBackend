using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using AutoMapper;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetIdiomaIdHandler : IRequestHandler<GetIdiomaId, IdiomaDTO>
    {

        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetIdiomaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IdiomaDTO> Handle(GetIdiomaId request, CancellationToken cancellationToken)
        {
            var idioma = (Idioma)_httpContextAccessor.HttpContext.Items["Idioma"];
            var idiomaEncontrado = _mapper.Map<IdiomaDTO>(idioma);
            return idiomaEncontrado;           
        }

    }
}
