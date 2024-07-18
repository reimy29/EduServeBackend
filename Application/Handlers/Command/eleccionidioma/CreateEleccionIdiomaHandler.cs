using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class CreateEleccionIdiomaHandler : IRequestHandler<CreateEleccionIdioma, EleccionIdiomaDTO>
    {
        private readonly IEleccionIdioma _eleccionidiomarepository;
        private readonly eduserverContext _context;

        public CreateEleccionIdiomaHandler(IEleccionIdioma eleccionidiomarepository, eduserverContext context)
        {
            _eleccionidiomarepository = eleccionidiomarepository;
            _context = context;
        }
        public class ValidaEleccionIdioma : AbstractValidator<CreateEleccionIdioma>
        {
            public ValidaEleccionIdioma()
            {
                RuleFor(x => x.IdInscripcion).NotEmpty().WithMessage("Ingrese el nombre del estudiante no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo no se puede enviar un campo vacio");
            }
        }
        public async Task<EleccionIdiomaDTO> Handle(CreateEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidiomaData = new EleccionIdiomaDTO
            {
                IdInscripcion = request.IdInscripcion,
                IdIdioma = request.IdIdioma,
                IdModulo = request.IdModulo
            };

            var nuevoEleccionIdioma = await _eleccionidiomarepository.RegisterEleccionIdioma(eleccionidiomaData, cancellationToken);

            if (nuevoEleccionIdioma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la eleccion idioma, verifique que los datos enviados sean validos" });
            }
            return nuevoEleccionIdioma;
        }
    }
}
