using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Persona
{
    public class GetPersonaById : IRequest<PersonaDTO>
    {
        public Guid IdPersona { get; set; }
    }
}
