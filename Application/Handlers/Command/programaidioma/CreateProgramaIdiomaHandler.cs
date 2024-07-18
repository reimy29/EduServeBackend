using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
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
            public ValidaProgramaIdioma()
            {
                RuleFor(x => x.IdPrograma)
                     .NotEmpty().WithMessage("Ingrese el programa, no se puede enviar un campo vacío");

                RuleFor(x => x.IdIdioma)
                    .NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacío");
            }
        }
        
        public async Task<ProgramaIdiomaDTO> Handle(CreateProgramaIdioma request, CancellationToken cancellationToken)
        {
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
