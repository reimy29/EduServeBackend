using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Application.Services.Command.PlazoNotas;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.plazonotas
{
    public class UpdatePlazoNotasHandler : IRequestHandler<UpdatePlazoNotas, PlazoNotasDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdatePlazoNotasHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaPlazoNotas : AbstractValidator<UpdatePlazoNotas>
        {
            public ValidaPlazoNotas()
            {
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Ingresar el grupo, no puede ir un campo vacio.");

                RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio, no puede ir un campo vacio.");
                RuleFor(x => x.FechaFin).NotEmpty().WithMessage("Ingrese la fecha de fin, no puede ir un campo vacio.");
            }
        }
        public async Task<PlazoNotasDTO> Handle(UpdatePlazoNotas request, CancellationToken cancellationToken)
        {
            var plazoNotas = (PlazoNotas)_httpContextAccessor.HttpContext.Items["PlazoNotas"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            plazoNotas.IdGrupo = request.IdGrupo ?? plazoNotas.IdGrupo;
            plazoNotas.IdDocente = request.IdDocente ?? plazoNotas.IdDocente;
            plazoNotas.FechaInicio = request.FechaInicio ?? plazoNotas.FechaInicio;
            plazoNotas.FechaFin = request.FechaFin ?? plazoNotas.FechaFin;
            plazoNotas.EsExtension = request.EsExtension ?? plazoNotas.EsExtension;
            plazoNotas.ActualizadoEn = DateTime.Now;
            plazoNotas.ActualizadoPor = userNameSesion;
            await _context.SaveChangesAsync(cancellationToken);
            var plazonotasActualizado = _mapper.Map<PlazoNotasDTO>(plazoNotas);
            return plazonotasActualizado;
        }
    }
}
