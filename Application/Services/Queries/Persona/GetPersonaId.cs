using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Persona
{
    public class GetPersonaId:IRequest<PersonaDTO>
    {
        public long IdPersona { get; set; }
    }
}
