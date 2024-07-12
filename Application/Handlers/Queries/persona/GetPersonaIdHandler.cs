using EduServer_Plataform.Application.Services.Queries.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.persona
{
    public class GetPersonaIdHandler : IRequestHandler<GetPersonaId, PersonaDTO>
    {
        private readonly IPersona _IPersona;

        public GetPersonaIdHandler(IPersona persona)
        {
            _IPersona = persona;
        }

        public async Task<PersonaDTO> Handle(GetPersonaId request, CancellationToken cancellationToken)
        {
            var persona = await _IPersona.ObtenerPersonaId(request.IdPersona);
            if (persona == null)
            {
                throw new Exception("No se encontro registro de la persona");
            }

            return persona;
        }
    }
}
