using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.dia
{
    public class CreateDiaHandler : IRequestHandler<CreateDia, DiaDTO>
    {
        private readonly IDia _diarepository;
        private readonly eduserverContext _context;

        public CreateDiaHandler(IDia diarepository, eduserverContext context)
        {
            _diarepository = diarepository;
            _context = context;
        }
        public class ValidaDia : AbstractValidator<CreateDia>
        {
            public ValidaDia()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Dia
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        public async Task<DiaDTO> Handle(CreateDia request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            var diaData = new DiaDTO
            {
                Nombre = request.Nombre.Trim()
            };

            var nuevoDia = await _diarepository.RegisterDia(diaData, cancellationToken);

            if (nuevoDia == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del dia, verifique que los datos enviados sean validos" });
            }
            return nuevoDia;
        }
    }
}
