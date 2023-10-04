using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Materia
{
    public record GetMateria : IRequest<List<MateriaDTO>> { }
}
