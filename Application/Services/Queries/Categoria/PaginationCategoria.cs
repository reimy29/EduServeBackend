using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Categoria
{
    public class PaginationCategoria : IRequest<PaginacionModel>
    {
        public string? NombreCompleto { get; set; }
        public int NumeroPagina { get; set; }
        public int CantidadElemento { get; set; }
    }
}
