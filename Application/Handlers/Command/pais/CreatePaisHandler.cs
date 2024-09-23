using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class CreatePaisHandler : IRequestHandler<CreatePais, PaisDTO>
    {
        private readonly IPais _paisrepository;
        private readonly eduserverContext _context;
        public CreatePaisHandler (IPais paisrepository, eduserverContext context ) 
        {
            _paisrepository = paisrepository;
            _context = context;
        }

        public class ValidaPais : AbstractValidator<CreatePais>
        {
            public ValidaPais()
            {
                RuleFor(x => x.Nombre)
                  .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                  .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }

        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Pais
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        public async Task<PaisDTO> Handle(CreatePais request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de pais ya existe" });
            }

            var paisData = new PaisDTO
            {
                Nombre = request.Nombre.Trim()
            };

            var nuevoPais = await _paisrepository.RegisterPais(paisData, cancellationToken);

            if (nuevoPais == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del pais, verifique que los datos enviados sean validos" });
            }
            return nuevoPais;
        }
    }
}
