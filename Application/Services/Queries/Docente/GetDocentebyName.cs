using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Docente
{
    public class GetDocentebyName : IRequest<List<object>>
    {
        public string? nombreCompleto { get; set; }
    }
}
