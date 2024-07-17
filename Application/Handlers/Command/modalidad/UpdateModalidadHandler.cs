using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class UpdateModalidadHandler : IRequestHandler<UpdateModalidad, ModalidadDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateModalidadHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public class ValidaModalidad : AbstractValidator<UpdateModalidad>
        {
            public ValidaModalidad()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Modalidad
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        public async Task<ModalidadDTO> Handle(UpdateModalidad request, CancellationToken cancellationToken)
        {
            var modalidad = (Modalidad)_httpContextAccessor.HttpContext.Items["Modalidad"];

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            modalidad.Nombre = request.Nombre ?? modalidad.Nombre;
            modalidad.ActualizadoEn = DateTime.Now;
            modalidad.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var modalidadActualizado = _mapper.Map<ModalidadDTO>(modalidad);
            return modalidadActualizado;
        }
    }
}
