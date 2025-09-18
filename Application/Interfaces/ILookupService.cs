namespace EduServer_Plataform.Application.Interfaces
{
    public interface ILookupService
    {
        Task<Guid> GetDepartamentoIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetProvinciaIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetPaisIdByNameAsync(string nombre, CancellationToken cancellationToken);
        Task<Guid> GetTipoAdmisionIdByNameAsync(string nombre, CancellationToken cancellationToken);
    }
}
