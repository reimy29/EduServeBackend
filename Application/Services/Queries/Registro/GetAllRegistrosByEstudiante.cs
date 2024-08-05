using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetAllRegistrosByEstudiante : IRequest<List<RegistroDTO>>
    {
        public Guid IdEstudiante { get; set; }
        public Guid IdIdioma { get; set; }
        public RegistroEstado Estado { get; set; } // Nuevo parámetro
    }
}
