using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class CreateDocenteIdiomaHandler : IRequestHandler<CreateDocenteIdioma, DocenteIdiomaDTO>
    {
        private readonly IDocenteIdioma _docenteidiomarepository;
        private readonly eduserverContext _context;

        public CreateDocenteIdiomaHandler(IDocenteIdioma docenteidiomarepository, eduserverContext context)
        {
            _docenteidiomarepository = docenteidiomarepository;
            _context = context;
        }
        public class ValidaDocenteIdioma : AbstractValidator<CreateDocenteIdioma>
        {
            public ValidaDocenteIdioma()
            {
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el nombre del docente, no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacio");
            }
        }
        public async Task<DocenteIdiomaDTO> Handle(CreateDocenteIdioma request, CancellationToken cancellationToken)
        {
            var docenteidiomaData = new DocenteIdiomaDTO
            {
                IdDocente = request.IdDocente,
                IdIdioma = request.IdIdioma
            };

            var nuevoDocenteIdioma = await _docenteidiomarepository.RegisterDocenteIdioma(docenteidiomaData, cancellationToken);

            if (nuevoDocenteIdioma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del docente idioma, verifique que los datos enviados sean validos" });
            }
            return nuevoDocenteIdioma;
        }
    }
}
