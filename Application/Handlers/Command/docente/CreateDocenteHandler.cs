using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Docente
{
    public class CreateDocenteHandler : IRequestHandler<CreateDocente, int>
    {
        private readonly IDocente _docenterepository;
        private readonly eduserverContext _context;

        public CreateDocenteHandler(IDocente docentereporitory,eduserverContext context)
        {
            _docenterepository = docentereporitory;
            _context = context;
        }

        public class ValidaDocente : AbstractValidator<CreateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.Cv).NotEmpty().WithMessage("El campo es obligatorio");
                RuleFor(x => x.IdPersona).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("El campo es obligatorio")
                    .Must(ValidarGuid)
                    .WithMessage("El identificador no es valido");
                
            }
            private bool ValidarGuid(Guid IdPersona)
            {
                if(IdPersona == Guid.Empty)
                {
                    return false;
                }
                return Guid.TryParse(IdPersona.ToString(), out _);
            }
        }

        public async Task<int> Handle(CreateDocente request, CancellationToken cancellationToken)
        {
            var personaCi = await _context.Persona.FindAsync(request.IdPersona);

            var docente = new DocenteDTO
            {
                CodDocente = "Doc-"+personaCi.Ci,
                Cv = request.Cv,
                IdPersona=request.IdPersona
            };

            var resultado = await _docenterepository.Register(docente);


            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha logrado crear el registro, intente nuevamente" });
        }
    }
}
