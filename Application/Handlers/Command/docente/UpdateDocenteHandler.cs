using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Docente
{
    public class UpdateDocenteHandler : IRequestHandler<UpdateDocente, int>
    {
        private readonly eduserverContext _context;

        public UpdateDocenteHandler(eduserverContext context)
        {
            _context = context;
        }

        public class ValidaDocente : AbstractValidator<UpdateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo persona no puede estar vacio");
                RuleFor(x => x.Cv).NotEmpty().WithMessage("El campo curriculum no puede estar vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("El campo codigo no puede estar vacio");

            }
        }

        public async Task<int> Handle(UpdateDocente request, CancellationToken cancellationToken)
        {
            var doct = await _context.Docente.FindAsync(request.IdDocente);

            if (doct == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "Los datos del docente son inexistentes" });
            }

            doct.Cv = request.Cv ?? doct.Cv;

            var response = await _context.SaveChangesAsync(cancellationToken);

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado los datos del docentes" });
        }
    }
}
