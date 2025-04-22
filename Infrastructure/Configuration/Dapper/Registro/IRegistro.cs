using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro
{
    public interface IRegistro
    {
        //Task<RegistroDTO> GetByEstudianteAndGrupo(Guid IdEstudiante, Guid IdGrupo);
        Task<IEnumerable<RegistroDTO>> ObtenerRegistro();

        Task<RegistroDTO> ObtenerRegistroId(Guid id);
        Task<IEnumerable<RegistroDTO>> ObtenerEstadosPorMes(int mes, int anio);
        Task<IEnumerable<RegistroDTO>> ObtenerRegistrosPorEstado(RegistroEstado estado, int mes, int anio);

        Task<RegistroDTO> RegisterRegistro(RegistroDTO data, CancellationToken cancellationtoken);

        Task<RegistroDTO> UpdateRegistro(RegistroDTO param, CancellationToken cancellationToken);
        Task<bool> UpdateRegistroCongelado(Guid idRegistro, bool estaCongelado, string tipoCongelacion, CancellationToken cancellationToken);

        Task<long> DeleteRegistro(long id);
    }
}
