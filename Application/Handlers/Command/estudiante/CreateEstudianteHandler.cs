using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class CreateEstudianteHandler : IRequestHandler<CreateEstudiante, int>
    {

        private readonly IEstudiante _estudianterepository;
        private readonly eduserverContext _context;

        public CreateEstudianteHandler(IEstudiante estudianterepository, eduserverContext context)
        {
            _estudianterepository = estudianterepository;
            _context = context;
        }

        public class ValidaEstudiante : AbstractValidator<CreateEstudiante>
        {
            public ValidaEstudiante()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo persona no puede estar vacio");
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("No se puede enviar el campo programa vacio");
            }
        }


        public async Task<int> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            var personaCi = await _context.Persona.FindAsync(request.IdPersona);

            var estudiante = new EstudianteDTO
            {
                CodEstudiante = "Est-"+personaCi.Ci,
                IdPersona = request.IdPersona,
                IdPrograma = request.IdPrograma
            };

            var resultado = await _estudianterepository.RegisterEstudiante(estudiante);


            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardó los datos del estudiante, verifique que sea correcto" });
        }
    }
}
