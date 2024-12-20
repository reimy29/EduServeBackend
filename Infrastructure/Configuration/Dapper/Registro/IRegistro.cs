using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro
{
    public interface IRegistro
    {
        //Task<RegistroDTO> GetByEstudianteAndGrupo(Guid IdEstudiante, Guid IdGrupo);
        Task<IEnumerable<RegistroDTO>> ObtenerRegistro();

        Task<RegistroDTO> ObtenerRegistroId(Guid id);

        Task<RegistroDTO> RegisterRegistro(RegistroDTO data, CancellationToken cancellationtoken);

        Task<RegistroDTO> UpdateRegistro(RegistroDTO param, CancellationToken cancellationToken);

        Task<long> DeleteRegistro(long id);
    }
}
