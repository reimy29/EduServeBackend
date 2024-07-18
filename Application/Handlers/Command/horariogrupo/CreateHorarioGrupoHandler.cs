using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Command.HorarioGrupo;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.HorarioGrupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horariogrupo
{
    public class CreateHorarioGrupoHandler : IRequestHandler<CreateHorarioGrupo, HorarioGrupoDTO>
    {
        private readonly IHorarioGrupo _horariogruporepository;
        private readonly eduserverContext _context;

        public CreateHorarioGrupoHandler(IHorarioGrupo horariogruporepository, eduserverContext context)
        {
            _horariogruporepository = horariogruporepository;
            _context = context;
        }

        public class ValidaHorarioGrupo : AbstractValidator<CreateHorarioGrupo>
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
        public async Task<HorarioGrupoDTO> Handle(CreateHorarioGrupo request, CancellationToken cancellationToken)
        {
            if (await NroAulaExiste(request.NroAula, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El numero de aula ya existe" });
            }

            var horariogrupoData = new HorarioGrupoDTO
            {
                NroAula = request.NroAula,
                IdHorario = request.IdHorario,
                IdGrupo = request.IdGrupo
            };

            var nuevoHorarioGrupo = await _horariogruporepository.RegisterHorarioGrupo(horariogrupoData, cancellationToken);

            if (nuevoHorarioGrupo == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del horario grupo, verifique que los datos enviados sean validos" });
            }
            return nuevoHorarioGrupo;
        }
    }
}
