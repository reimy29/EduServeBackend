using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento
{
    public interface IDepartamento
    {
        Task<IEnumerable<DepartamentoDTO>> ObtenerDepartamento();

        Task<DepartamentoDTO> ObtenerDepartamentoId(Guid id);

        Task<DepartamentoDTO> RegisterDepartamento(DepartamentoDTO data, CancellationToken cancellationToken);

        Task<long> UpdateDepartamento(DepartamentoDTO param);

        Task<long> DeleteDepartamento(long id);
    }
}
