using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Asistencia
{
    public class GetAllAsistencia : IRequest<List<AsistenciaDTO>>
    {
    }
}
