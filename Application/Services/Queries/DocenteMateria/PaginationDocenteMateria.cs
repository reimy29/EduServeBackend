using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.DocenteMateria
{
    public class PaginationDocenteMateria:IRequest<PaginacionModel>
    {
        public string? nombreMateria { get; set; }
        public int NumeroPagina { get; set; }
        public int CantidadElemento { get; set; }
    }
}
