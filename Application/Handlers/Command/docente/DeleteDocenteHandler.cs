using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Docente
{
    public class DeleteDocenteHandler : IRequestHandler<DeleteDocente, int>
    {
        private readonly eduserverContext _context;

        public DeleteDocenteHandler(eduserverContext context)
        {
            _context = context;
        }

        public class ValidaDocente : AbstractValidator<DeleteDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.CodDocente).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
            }
        }


        public async Task<int> Handle(DeleteDocente request, CancellationToken cancellationToken)
        {
            var doct = await _context
                    .Docente
                    .FindAsync(request.CodDocente);

            if (doct == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion para este docente" });
            }

            Guid codPersona = (Guid)doct.IdPersona!;
            _context.Remove(doct);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "ha ocurrido un error al eliminar los datos del docente, intente nuevamente" });
        }
    }
}
