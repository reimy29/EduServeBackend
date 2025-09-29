namespace EduServer_Plataform.Application.Interfaces
{
    public interface ILookupService
    {
        Task<Guid> GetDepartamentoIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid?> GetProvinciaIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetPaisIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetTipoAdmisionIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetGrupoIdByNameAsync(string nombre, CancellationToken cancellationToken);

        // Nuevos
        Task<Guid> GetProgramaIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetIdiomaIdByNameAsync(string nombre, CancellationToken cancellationToken);
        //Task<Guid> GetNivelIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetModuloIdByNameAsync(string nombre, CancellationToken cancellationToken);
    }
}
