namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion
{
    public interface IPaginacion
    {
        Task<PaginacionModel> GetPaginacion(string procedure,
                                            int numPaginacion,
                                            int cantidadElemento,
                                            IDictionary<string, object> filtro,
                                            string ordenamiento, CancellationToken cancellationToken);
    }
}
