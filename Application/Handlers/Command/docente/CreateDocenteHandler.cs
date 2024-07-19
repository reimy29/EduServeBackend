using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Command.docente
{
    public class CreateDocenteHandler : IRequestHandler<CreateDocente, DocenteDTO>
    {
        private readonly IDocente _docenterepository;
     
        public CreateDocenteHandler(IDocente docenterepository)
        {
            _docenterepository = docenterepository;          
        }

        public class ValidaDocente : AbstractValidator<CreateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdPersona).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("El campo es obligatorio").WithMessage("El identificador no es válido");
            }         
        }

        public async Task<DocenteDTO> Handle(CreateDocente request, CancellationToken cancellationToken)
        {
            var docente = new DocenteDTO
            {
                IdPersona = request.IdPersona,
                Cv = request.Cv,
            };
            var nuevoDocente = await _docenterepository.RegisterDocente(docente, cancellationToken);
            if (nuevoDocente == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del docente, verifique que los datos enviados sean validos" });
            }
            return nuevoDocente;

           
        }
    }
}
