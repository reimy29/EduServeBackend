using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Controllers.ModelsDTO;
using AutoMapper;
using EduServer_Plataform.Models;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;


namespace EduServer_Plataform.Application.Handlers.Command.idioma

{
    public class UpdateIdiomaHandler : IRequestHandler<UpdateIdioma, IdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;
        public UpdateIdiomaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaIdioma : AbstractValidator<UpdateIdioma>
        {
            public ValidaIdioma()
            {
                RuleFor(x => x.Nombre)
                    .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                    .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.Sigla)
                    .NotEmpty().WithMessage("Ingrese la sigla, no se puede enviar un campo vacío")
                    .MaximumLength(15).WithMessage("La sigla no puede exceder los 15 caracteres");
            }
        }

        public async Task<IdiomaDTO> Handle(UpdateIdioma request, CancellationToken cancellationToken)
        {
            var idioma = (Idioma)_httpContextAccessor.HttpContext.Items["Idioma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            if (await NombreExiste(request.Nombre, request.IdIdioma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await SiglaExiste(request.Sigla, request.IdIdioma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla ya existe" });
            }
         

            idioma.Nombre = request.Nombre ?? idioma.Nombre;
            idioma.Sigla = request.Sigla ?? idioma.Sigla;
            idioma.ActualizadoEn = DateTime.Now;
            idioma.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var idiomaActualizado = _mapper.Map<IdiomaDTO>(idioma);
            return idiomaActualizado;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Nombre == nombre && i.IdIdioma != idIdioma && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> SiglaExiste(string sigla, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Sigla == sigla && i.IdIdioma != idIdioma && i.Habilitado == true, cancellationToken);
        }
    }
}
