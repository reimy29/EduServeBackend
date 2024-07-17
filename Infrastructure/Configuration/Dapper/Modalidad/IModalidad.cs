using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad
{
    public interface IModalidad
    {
        Task<IEnumerable<ModalidadDTO>> ObtenerModalidad();

        Task<ModalidadDTO> ObtenerModalidadId(Guid id);

        Task<ModalidadDTO> RegisterModalidad(ModalidadDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateModalidad(ModalidadDTO param);

        Task<long> DeleteModalidad(long id);
    }
}
