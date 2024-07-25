using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class CreateProgramaIdiomaHandler : IRequestHandler<CreateProgramaIdioma, ProgramaIdiomaDTO>
    {
        private readonly IProgramaIdioma _programaidiomarepository;
        private readonly eduserverContext _context;

        public CreateProgramaIdiomaHandler(IProgramaIdioma programaidiomarepository, eduserverContext context)
        {
            _programaidiomarepository = programaidiomarepository;
            _context = context;
        }
        public class ValidaProgramaIdioma : AbstractValidator<CreateProgramaIdioma>
        {
            private readonly eduserverContext _context;
            public ValidaProgramaIdioma(eduserverContext context)
            {
                _context = context;

                RuleFor(x => x.IdPrograma)
                     .NotEmpty().WithMessage("Ingrese el programa, no se puede enviar un campo vacío");

                RuleFor(x => x.IdIdioma)
                    .NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacío");

                RuleFor(x => x)
                    .Must(x => !ProgramaIdiomaExists(x)).WithMessage("La combinación de programa e idioma ya existe");

            }
            private bool ProgramaIdiomaExists(CreateProgramaIdioma request)
            {
                return _context.ProgramaIdioma
                    .Any(pi => pi.IdPrograma == request.IdPrograma && pi.IdIdioma == request.IdIdioma);
            }
        }
        
        public async Task<ProgramaIdiomaDTO> Handle(CreateProgramaIdioma request, CancellationToken cancellationToken)
        {
            if (await _context.ProgramaIdioma
                .AnyAsync(pi => pi.IdPrograma == request.IdPrograma && pi.IdIdioma == request.IdIdioma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La combinación de programa e idioma ya existe" });
            }

            var programaidiomaData = new ProgramaIdiomaDTO
            {
                IdPrograma = request.IdPrograma,
                IdIdioma = request.IdIdioma
            };

            var nuevoProgramaIdioma = await _programaidiomarepository.RegisterProgramaIdioma(programaidiomaData, cancellationToken);

            if (nuevoProgramaIdioma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del programa idioma, verifique que los datos enviados sean validos" });
            }
            return nuevoProgramaIdioma;
        }
    }
}
