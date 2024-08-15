using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetAllRegistrosByDocente : IRequest<List<RegistroDTO>>
    {
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdGrupo { get; set; }
        public RegistroEstado Estado { get; set; }
    }
}
