using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class CreateGrupoHandler : IRequestHandler<CreateGrupo, GrupoDTO>
    {
        private readonly IGrupo _gruporepository;
        private readonly eduserverContext _context;

        public CreateGrupoHandler(IGrupo gruporepository, eduserverContext context)
        {
            _gruporepository = gruporepository;
            _context = context;
        }
        public class ValidaGrupo : AbstractValidator<CreateGrupo>
        {
            public ValidaGrupo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                RuleFor(x => x.Cupos).NotEmpty().WithMessage("Ingrese los cupos, no se puede enviar un campo vacio");
                RuleFor(x => x.CuentaZoom).NotEmpty().WithMessage("Ingrese una cuenta de zoom, no se puede enviar un campo vacio");
                RuleFor(x => x.ContrasenaZoom).NotEmpty().WithMessage("Ingrese la contraseña, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el docente, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModalidad).NotEmpty().WithMessage("Ingrese la modalidad, no se puede enviar un campo vacio");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Grupo
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> CuposExiste(int cupos, CancellationToken cancellationToken)
        {
            return await _context.Grupo
                .AnyAsync(i => i.Cupos == cupos && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> CuentaZoomExiste(string cuentazoom, CancellationToken cancellationToken)
        {
            return await _context.Grupo
                .AnyAsync(i => i.CuentaZoom == cuentazoom && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> ContrasenaZoomExiste(string contraseñazoom, CancellationToken cancellationToken)
        {
            return await _context.Grupo
                .AnyAsync(i => i.ContrasenaZoom == contraseñazoom && i.Habilitado == true, cancellationToken);
        }

        public async Task<GrupoDTO> Handle(CreateGrupo request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await CuposExiste(request.Cupos, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El cupo ya existe" });
            }

            if (await CuentaZoomExiste(request.CuentaZoom, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La cuenta de zoom ya existe" });
            }

            if (await ContrasenaZoomExiste(request.ContrasenaZoom, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La contraseña de zoom ya existe" });
            }

            var grupo = new GrupoDTO
            {
                Nombre = request.Nombre,
                Cupos = request.Cupos,
                CuentaZoom = request.CuentaZoom,
                ContrasenaZoom = request.ContrasenaZoom,
                NombreAuxiliar = request.NombreAuxiliar,
                CelularAuxiliar = request.CelularAuxiliar,
                IdTurno = request.IdTurno,
                IdModulo = request.IdModulo,
                IdDocente = request.IdDocente,
                IdModalidad = request.IdModalidad
            };

            var nuevoGrupo = await _gruporepository.RegisterGrupo(grupo, cancellationToken);

            if (nuevoGrupo == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del los grupos, verifique que los datos enviados sean validos" });
            }
            return nuevoGrupo;
        }
    }
}
