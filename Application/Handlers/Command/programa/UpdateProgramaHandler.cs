using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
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

        public UpdateProgramaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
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
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> DuracionExiste(string duracion, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.Duracion == duracion && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> TotalPrecioExiste(string totalprecio, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.TotalPrecio == totalprecio && i.Habilitado == true, cancellationToken);
        }
        public async Task<ProgramaDTO> Handle(UpdatePrograma request, CancellationToken cancellationToken)
        {
            var programa = (Programa)_httpContextAccessor.HttpContext.Items["Programa"];

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await DuracionExiste(request.Duracion, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La descripcion ya existe" });
            }

            if (await TotalPrecioExiste(request.TotalPrecio, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El total de precio ya existe" });
            }

            programa.Nombre = request.Nombre ?? programa.Nombre;
            programa.Duracion = request.Duracion ?? programa.Duracion;
            programa.TotalPrecio = request.TotalPrecio ?? programa.TotalPrecio;
            programa.ActualizadoEn = DateTime.Now;
            programa.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var programaActualizado = _mapper.Map<ProgramaDTO>(programa);
            return programaActualizado;
        }
    }
}
