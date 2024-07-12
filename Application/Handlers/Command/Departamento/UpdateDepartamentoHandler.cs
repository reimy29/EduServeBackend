using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class UpdateDepartamentoHandler : IRequestHandler<UpdateDepartamento, int>
    {
        private readonly eduserverContext _context;

        public UpdateDepartamentoHandler (eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateDepartamento request, CancellationToken cancellationToken)
        {
            var departamento = await _context.Depatamento.FindAsync(request.IdDepartamento);

            if (departamento == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el departamento seleccionada"});
            }

            departamento.NombreDepartamento = request.NombreDepartamento ?? departamento.NombreDepartamento;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
