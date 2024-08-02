using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class CreateCursoExtraHandler : IRequestHandler<CreateCursoExtra, CursoExtraDTO>
    {
        private readonly ICursoExtra _cursoextrarepository;
        private readonly eduserverContext _context;
        public CreateCursoExtraHandler(ICursoExtra cursoextrarepository, eduserverContext context)
        {
            _cursoextrarepository = cursoextrarepository;
            _context = context;
        }
        public class ValidaCursoExtra : AbstractValidator<CreateCursoExtra>
        {
            public ValidaCursoExtra()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio no se puede enviar un campo vacio");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Ingrese la fecha de fin no se puede enviar un campo vacio");
            }
        }

        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.CursoExtra
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
                
        public async Task<CursoExtraDTO> Handle(CreateCursoExtra request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            var cursoextraData = new CursoExtraDTO
            {
                Nombre = request.Nombre,
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin
            };

            var nuevoCursoExtra = await _cursoextrarepository.RegisterCursoExtra(cursoextraData, cancellationToken);

            if (nuevoCursoExtra == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los curso extras, verifique que los datos enviados sean validos" });
            }
            return nuevoCursoExtra;
        }
    }
}
