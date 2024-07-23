using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class UpdateProgramaHandler : IRequestHandler<UpdatePrograma, ProgramaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateProgramaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaPrograma : AbstractValidator<UpdatePrograma>
        {
            public ValidaPrograma()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.Duracion)
                   .NotEmpty().WithMessage("Ingrese la duracion del programa, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.TotalPrecio)
                   .NotEmpty().WithMessage("Ingrese el precio del programa, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, Guid? idPrograma, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.Nombre == nombre && i.IdPrograma != idPrograma && i.Habilitado == true, cancellationToken);
        }


        public async Task<ProgramaDTO> Handle(UpdatePrograma request, CancellationToken cancellationToken)
        {
            var programa = (Programa)_httpContextAccessor.HttpContext.Items["Programa"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, programa.IdPrograma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de programa ya existe" });
            }         

            programa.Nombre = request.Nombre ?? programa.Nombre;
            programa.Duracion = request.Duracion ?? programa.Duracion;
            programa.TotalPrecio = request.TotalPrecio ?? programa.TotalPrecio;
            programa.ActualizadoEn = DateTime.Now;
            programa.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var programaActualizado = _mapper.Map<ProgramaDTO>(programa);
            return programaActualizado;
        }
    }
}
