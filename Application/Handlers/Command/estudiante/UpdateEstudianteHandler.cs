using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class UpdateEstudianteHandler : IRequestHandler<UpdateEstudiante, int>
    {
        private readonly eduserverContext _context;

        public UpdateEstudianteHandler(eduserverContext context)
        {
            _context = context;
        }

        public class ValidaEstudiante : AbstractValidator<UpdateEstudiante>
        {
            public ValidaEstudiante()
            {
                //RuleFor(x => x.CodEstudiante).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo persona no puede estar vacio");
                //RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("No se puede enviar el campo programa vacio");
                RuleFor(x => x. IdTipoAdmision).NotEmpty(). WithMessage("El id de tipo de admision no puede estar vacio el campo");
            }
        }

        public async Task<int> Handle(UpdateEstudiante request, CancellationToken cancellationToken)
        {
            var estudiante = await _context.Estudiante.FindAsync(request.IdPersona);
            if (estudiante == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "El estudiante no existe" });
            }

            //estudiante.IdPersona = request.IdPersona ?? estudiante.IdPersona;
            //estudiante.IdPrograma = request.IdPrograma ?? estudiante.IdPrograma;
            estudiante.Org_Social = request.Org_Social ?? estudiante.Org_Social;
            estudiante.IdTipoAdmision = request.IdTipoAdmision != Guid.Empty ? request.IdTipoAdmision : estudiante.IdTipoAdmision;

            var response = await _context.SaveChangesAsync(cancellationToken);

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.FailedDependency, new { message = "No se ha logrado editar los cambios del estudiante" });
        }
    }
}
