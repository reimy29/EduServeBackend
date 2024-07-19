using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion
{
    public interface IInscripcion
    {
        Task<IEnumerable<InscripcionDTO>> ObtenerInscripcion();

        Task<InscripcionDTO> ObtenerInscripcionId(Guid id);

        Task<InscripcionDTO> RegisterInscripcion(InscripcionDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateInscripcion(InscripcionDTO param);

        Task<long> DeleteInscripcion(long id);
    }
}
