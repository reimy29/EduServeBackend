using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Docente
{
    public class DeleteDocenteHandler : IRequestHandler<DeleteDocente, int>
    {
        //private readonly IDocente _docenterepository;
        private readonly eduserverContext _context;

        public DeleteDocenteHandler(IDocente docentereporitory, eduserverContext context)
        {
            //_docenterepository = docentereporitory;
            _context = context;
        }

        public async Task<int> Handle(DeleteDocente request, CancellationToken cancellationToken)
        {
            var docente = await _context.Docente.FindAsync(new object[] { request.IdPersona }, cancellationToken);
            if (docente == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe información para este docente" });
            }

            _context.Remove(docente);
            var resultado = await _context.SaveChangesAsync(cancellationToken);
            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Ha ocurrido un error al eliminar los datos del docente, intente nuevamente" });
        }
    }

}
