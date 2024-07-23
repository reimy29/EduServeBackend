using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class UpdateDepartamentoHandler : IRequestHandler<UpdateDepartamento, DepartamentoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateDepartamentoHandler (eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaDepartamento : AbstractValidator<UpdateDepartamento>
        {
            public ValidaDepartamento()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
                
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Departamento
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        public async Task<DepartamentoDTO> Handle(UpdateDepartamento request, CancellationToken cancellationToken)
        {
            
            var departamento = (EduServer_Plataform.Domain.Models.Departamento)_httpContextAccessor.HttpContext.Items["Departamento"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            departamento.Nombre = request.Nombre ?? departamento.Nombre;
            departamento.IdPais = request.IdPais ?? departamento.IdPais;
            departamento.ActualizadoEn = DateTime.Now;
            departamento.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var departamentoActualizado = _mapper.Map<DepartamentoDTO>(departamento);
            return departamentoActualizado;

        }
    }
}
