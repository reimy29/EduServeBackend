namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion
{
    public class PaginacionModel
    {
        public List<IDictionary<string, object>> Data { get; set; }
        public int TotalRegistros { get; set; }
        public int NumeroPaginas { get; set; }

    }
}
