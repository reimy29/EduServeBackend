using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class UpdateTurnoHandler : IRequestHandler<UpdateTurno, TurnoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateTurnoHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaTurno : AbstractValidator<UpdateTurno>
        {
            public ValidaTurno()
            {
                RuleFor(x => x.Nombre)
                    .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                    .MaximumLength(40).WithMessage("El nombre no puede exceder los 40 caracteres");               
            }
        }

        public async Task<TurnoDTO> Handle(UpdateTurno request, CancellationToken cancellationToken)
        {
            var turno = (Turno)_httpContextAccessor.HttpContext.Items["Turno"]; //filtro 
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, request.IdTurno, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }        

            turno.Nombre = request.Nombre ?? turno.Nombre;
            turno.ActualizadoEn = DateTime.Now;
            turno.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var turnoActualizado = _mapper.Map<TurnoDTO>(turno);
            return turnoActualizado;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? idTurno, CancellationToken cancellationToken)
        {
            return await _context.Turno
                .AnyAsync(i => i.Nombre == nombre && i.IdTurno != idTurno && i.Habilitado == true, cancellationToken);
        }
    }
}
