using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Command.Docente
{
    public class CreateDocenteHandler : IRequestHandler<CreateDocente, int>
    {
        private readonly IDocente _docenterepository;
        private readonly eduserverContext _context;

        public CreateDocenteHandler(IDocente docenterepository, eduserverContext context)
        {
            _docenterepository = docenterepository;
            _context = context;
        }

        public class ValidaDocente : AbstractValidator<CreateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdPersona).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("El campo es obligatorio")
                    .Must(ValidarGuid)
                    .WithMessage("El identificador no es válido");
            }

            private bool ValidarGuid(Guid IdPersona)
            {
                return IdPersona != Guid.Empty && Guid.TryParse(IdPersona.ToString(), out _);
            }
        }

        public async Task<int> Handle(CreateDocente request, CancellationToken cancellationToken)
        {
            var persona = await _context.Persona.FindAsync(request.IdPersona);
            if (persona == null)
            {
<<<<<<< HEAD
                IdDocente = "Doc-" + personaCi.Ci,
                Cv = request.Cv,
                IdPersona = request.IdPersona
=======
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Persona no encontrada" });
            }

            var docenteDto = new DocenteDTO
            {
                IdPersona = request.IdPersona,
                Cv = request.Cv
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            };

            var resultado = await _docenterepository.RegisterDocente(docenteDto);

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha logrado crear el registro, intente nuevamente" });
        }
    }
}
