using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Asistencia
{
    public class GetAsistenciaByIdiomaDoc : IRequest<List<AsistenciaDTO>>
    {
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdGrupo { get; set; }
        public RegistroEstado Estado { get; set; }
    }
}
