using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona
{
    public interface IPersona
    {
        Task<IEnumerable<PersonaDTO>> ObtenerPersonas();
        Task<IEnumerable<EstadisticaGeneroDTO>> ObtenerEstadisticaGeneroAsync();


        Task<PersonaDTO> ObtenerPersonaId(Guid id);

        Task<PersonaDTO> RegisterPersona(PersonaDTO data, IDbConnection connection, IDbTransaction transaction, CancellationToken cancellationtoken);

        Task<long> UpdatePersona(PersonaDTO param);

        Task<long> DeletePersona(long id);
        Task<int> ActualizarImagenPersona(Guid idPersona, string imagen);
        Task<PersonaDTO> GetByIdAsync(Guid id);
        //Task<bool> UpdateAsync(Persona persona);
        Task<bool> UpdateAsync(Guid id, string imagePath);
        Task<bool> DeleteImagenPerfilAsync(Guid idPersona);
    }
}
