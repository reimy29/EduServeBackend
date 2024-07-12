using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.dia
{
    public class UpdateDiaHandler : IRequestHandler<UpdateDia, int>
    {
        private readonly eduserverContext _context;

        public UpdateDiaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateDia request, CancellationToken cancellationToken)
        {
            var dia = await _context.Dia.FindAsync(request.IdDia);
            if (dia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del dia seleccionada" });
            }

            dia.NombreDia = request.NombreDia ?? dia.NombreDia;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
