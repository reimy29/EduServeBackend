using AutoMapper;
using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class UpdateTipoAdmisionHandler : IRequestHandler<UpdateTipoAdmision, TipoAdmisionDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateTipoAdmisionHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor) 
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public class ValidaTipoAdmision : AbstractValidator<UpdateTipoAdmision>
        {
            public ValidaTipoAdmision()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.TipoAdmision
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        public async Task<TipoAdmisionDTO> Handle(UpdateTipoAdmision request, CancellationToken cancellationToken)
        {
            var tipoadmision = (TipoAdmision)_httpContextAccessor.HttpContext.Items["TipoAdmision"];

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            tipoadmision.Nombre = request.Nombre ?? tipoadmision.Nombre;
            tipoadmision.ActualizadoEn = DateTime.Now;
            tipoadmision.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);
            var tipoadmisionActualizado = _mapper.Map<TipoAdmisionDTO>(tipoadmision);
            return tipoadmisionActualizado;
        }
    }
}
