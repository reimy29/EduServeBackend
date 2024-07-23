using AutoMapper;
using EduServer_Plataform.Application.Services.Command.HorarioGrupo;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horariogrupo
{
    public class UpdateHorarioGrupoHandler : IRequestHandler<UpdateHorarioGrupo, HorarioGrupoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateHorarioGrupoHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaHorarioGrupo : AbstractValidator<UpdateHorarioGrupo>
        {
            public ValidaHorarioGrupo()
            {
                RuleFor(x => x.NroAula)
                   .NotEmpty().WithMessage("Ingrese el numero de aula, no se puede enviar un campo vacío");


                RuleFor(x => x.IdHorario)
                    .NotEmpty().WithMessage("Ingrese el horario, no se puede enviar un campo vacío");

                RuleFor(x => x.IdGrupo)
                    .NotEmpty().WithMessage("Ingrese el grupo, no se puede enviar un campo vacío");
            }
        }
        private async Task<bool> NroAulaExiste(int? nroaula, CancellationToken cancellationToken)
        {
            return await _context.HorarioGrupo
                .AnyAsync(i => i.NroAula == nroaula && i.Habilitado == true, cancellationToken);
        }
        public async Task<HorarioGrupoDTO> Handle(UpdateHorarioGrupo request, CancellationToken cancellationToken)
        {

            var horarioGrupo = (HorarioGrupo)_httpContextAccessor.HttpContext.Items["HorarioGrupo"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NroAulaExiste(request.NroAula, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El numero de aula ya existe" });
            }

            horarioGrupo.NroAula = request.NroAula ?? horarioGrupo.NroAula;
            horarioGrupo.IdHorario = request.IdHorario ?? horarioGrupo.IdHorario;
            horarioGrupo.IdGrupo = request.IdGrupo ?? horarioGrupo.IdGrupo;
            horarioGrupo.ActualizadoEn = DateTime.Now;
            horarioGrupo.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var horariogrupoActualizado = _mapper.Map<HorarioGrupoDTO>(horarioGrupo);
            return horariogrupoActualizado;

        }
    }
}
