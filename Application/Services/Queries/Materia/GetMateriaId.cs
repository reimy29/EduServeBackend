using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Materia
{
    public class GetMateriaId : IRequest<List<MateriaDTO>> { public long Id { get; set; } }
}
