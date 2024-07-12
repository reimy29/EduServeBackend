using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Docente
{
    public class GetDocentebyName : IRequest<List<DocenteDTO>>
    {
        public string? NombreCompleto { get; set; }
    }
}
