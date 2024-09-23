using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class CreateIdiomaHandler : IRequestHandler<CreateIdioma, IdiomaDTO>
    {
        private readonly IIdioma _idiomarepository;
        private readonly eduserverContext _context;
        public CreateIdiomaHandler(IIdioma idiomarepository, eduserverContext context)
        {
            _idiomarepository = idiomarepository;
            _context = context;
        }
        public class ValidaIdioma : AbstractValidator<CreateIdioma>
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
        public async Task<IdiomaDTO> Handle(CreateIdioma request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de idioma ya existe" });
            }

            if (await SiglaExiste(request.Sigla.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla de idoma ya existe" });
            }

            var idiomaData = new IdiomaDTO
            {
                Nombre = request.Nombre.Trim(),
                Sigla = request.Sigla.Trim()

            };

            var nuevoIdioma = await _idiomarepository.RegisterIdioma(idiomaData, cancellationToken);

            if (nuevoIdioma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del idioma, verifique que los datos enviados sean validos" });             
            }
            return nuevoIdioma;
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> SiglaExiste(string sigla, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Sigla == sigla && i.Habilitado == true, cancellationToken);
        }
    }
}
