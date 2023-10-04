using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Materia
{
    public class PaginacionMateria : IRequest<PaginacionModel>
    {
        public string? Nombre { get; set; }
        public int NumeroPagina { get; set; }
        public int CantidadElemento { get; set; }
    }
}
