using MediatR;
using EduServer_Plataform.Domain.Models;
namespace EduServer_Plataform.Application.Services.Command.ProgramaMateria
{
    public class CreateProgramaMateria:IRequest<int>
    {
        public List<ProgramaMateriaModel> ListProgramaMateria { get; set; }
    }
}
