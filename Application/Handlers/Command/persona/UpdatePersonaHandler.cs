using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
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
<<<<<<< HEAD
            persona.FechaNacimiento = request.FechaNacimiento ?? persona.FechaNacimiento;
            persona.IdDepartamento = request.IdDepartamento ?? persona.IdDepartamento;
            persona.IdProvincia = request.IdProvincia ?? persona.IdProvincia;
            /*persona.Sexo = request.Sexo ?? persona.Sexo;*/
=======
            persona.Correo = request.Correo ?? persona.Correo;
            persona.Celular = request.Celular ?? persona.Celular;
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            persona.AnioAdmision = request.AnioAdmision ?? persona.AnioAdmision;
            persona.Sexo = request.Sexo ?? persona.Sexo;
            persona.FechaNacimiento = request.FechaNacimiento ?? persona.FechaNacimiento;
            persona.Provinciaid = request.Provinciaid ?? persona.Provinciaid;



            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
