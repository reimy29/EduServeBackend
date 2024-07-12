using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class DeleteDepartamentoHandler : IRequestHandler<DeleteDepartamento, int>
    {
        private readonly eduserverContext _context;

        public DeleteDepartamentoHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteDepartamento request, CancellationToken cancellationToken)
        {
            var departamento = await _context
                .Departamento
                .FindAsync(request.IdDepartamento);

            if (departamento == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el departamento seleccionada"});
            }

            _context.Remove(departamento);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar el dato departamento" });
        }
    }
}
