using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class CreateNivelHandler : IRequestHandler<CreateNivel, NivelDTO>
    {
        private readonly INivel _nivelrepository;
        private readonly eduserverContext _context;

        public CreateNivelHandler(INivel nivelrepositorty, eduserverContext context)
        {
            _nivelrepository = nivelrepositorty;
            _context = context;
        }
        public class ValidaNivel : AbstractValidator<CreateNivel>
        {
            public ValidaNivel()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(20).WithMessage("El nombre no puede exceder los 20 caracteres");
            }
        }
        public async Task<NivelDTO> Handle(CreateNivel request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de nivel ya existe" });
            }

            if (await SiglaExiste(request.Sigla.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla de nivel ya existe" });
            }

            var nivelData = new NivelDTO
            {
                Nombre = request.Nombre.Trim(),
                Sigla = request.Sigla.Trim()
            };

            var nuevoNivel = await _nivelrepository.RegisterNivel(nivelData, cancellationToken);

            if (nuevoNivel == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del nivel, verifique que los datos enviados sean validos" });
            }
            return nuevoNivel;
        }

        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Nivel
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> SiglaExiste(string sigla, CancellationToken cancellationToken)
        {
            return await _context.Nivel
                .AnyAsync(i => i.Sigla == sigla && i.Habilitado == true, cancellationToken);
        }
    }
}
