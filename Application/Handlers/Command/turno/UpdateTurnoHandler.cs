using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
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

        public UpdateTurnoHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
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

            if (await NombreExiste(request.Nombre, request.IdTurno, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }        

            turno.Nombre = request.Nombre ?? turno.Nombre;
            turno.ActualizadoEn = DateTime.Now;
            turno.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var idiomaActualizado = _mapper.Map<TurnoDTO>(turno);
            return idiomaActualizado;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? idTurno, CancellationToken cancellationToken)
        {
            return await _context.Turno
                .AnyAsync(i => i.Nombre == nombre && i.IdTurno != idTurno && i.Habilitado == true, cancellationToken);
        }
    }
}
