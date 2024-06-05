using AutoMapper;
using EduServer_Plataform.Application.Services.Command.EstudianteMateria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class DeleteRegistroHandler : IRequestHandler<DeleteRegistro, int>
    {
        private readonly eduserverContext _context;

        public DeleteRegistroHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteRegistro request, CancellationToken cancellationToken)
        {
            var estMat = await _context
                    .Registro
                    .FindAsync(request.IdRegistro);

            if (estMat == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "La asignacion del estudiante a la materia no existe" });
            }

            _context.Remove(estMat);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha logrado eliminar los datos, verifique que sea correcto" });
        }
    }
}
