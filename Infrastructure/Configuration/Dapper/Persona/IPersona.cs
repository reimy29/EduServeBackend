using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona
{
    public interface IPersona
    {
        Task<IEnumerable<PersonaDTO>> ObtenerPersonas();

        Task<PersonaDTO> ObtenerPersonaId(Guid id);

        Task<PersonaDTO> RegisterPersona(PersonaDTO data, PersonaSexo sexoEnum, CancellationToken cancellationtoken);

        Task<long> UpdatePersona(PersonaDTO param);

        Task<long> DeletePersona(long id);
    }
}
