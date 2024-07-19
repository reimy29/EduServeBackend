using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Docente
{
    public class GetAllDocentes : IRequest<List<DocentePersonaUserResponseDTO>>
    {   
    }
}
