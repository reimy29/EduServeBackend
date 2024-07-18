using AutoMapper;
using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class UpdateEleccionIdiomaHandler : IRequestHandler<UpdateEleccionIdioma, EleccionIdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateEleccionIdiomaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public class ValidaEleccionIdioma : AbstractValidator<UpdateEleccionIdioma>
        {
            public ValidaEleccionIdioma()
            {
                RuleFor(x => x.IdInscripcion).NotEmpty().WithMessage("Ingrese el nombre del estudiante no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo no se puede enviar un campo vacio");
            }
        }
        public async Task<EleccionIdiomaDTO> Handle(UpdateEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidioma = (EleccionIdioma)_httpContextAccessor.HttpContext.Items["EleccionIdioma"];

            eleccionidioma.IdInscripcion = request.IdInscripcion ?? eleccionidioma.IdInscripcion;
            eleccionidioma.IdIdioma = request.IdIdioma ?? eleccionidioma.IdIdioma;
            eleccionidioma.IdModulo = request.IdModulo ?? eleccionidioma.IdModulo;
            eleccionidioma.ActualizadoEn = DateTime.Now;
            eleccionidioma.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var eleccionidiomaActualizado = _mapper.Map<EleccionIdiomaDTO>(eleccionidioma);
            return eleccionidiomaActualizado;
        }
    }
}
