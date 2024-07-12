using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class UpdatePersonaHandler : IRequestHandler<UpdatePersona, int>
    {
        private readonly eduserverContext _context;

        public UpdatePersonaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdatePersona request, CancellationToken cancellationToken)
        {
            var persona = await _context.Persona.FindAsync(request.IdPersona);
            if (persona == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro la persona seleccionada" });
            }

            persona.NombreCompleto = request.NombreCompleto ?? persona.NombreCompleto;
            persona.Ci = request.Ci ?? persona.Ci;

            persona.FechaNacimiento = request.FechaNacimiento ?? persona.FechaNacimiento;
            persona.IdDepartamento = request.IdDepartamento ?? persona.IdDepartamento;
            persona.IdProvincia = request.IdProvincia ?? persona.IdProvincia;

            persona.Correo = request.Correo ?? persona.Correo;
            persona.Celular = request.Celular ?? persona.Celular;

            persona.AnioAdmision = request.AnioAdmision ?? persona.AnioAdmision;
            // persona.Sexo = request.Sexo;       
            if (Enum.TryParse(request.Sexo, out PersonaSexo sexo))
            {
                persona.Sexo = sexo;
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor de Sexo no es válido" });
            }


            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
