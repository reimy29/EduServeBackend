using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Models;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EstudianteMateria
{
    public class CreateEstudianteMateria:IRequest<int>
    {
        public string CodEstudiante { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdRegDocMat { get; set; }
    }
}
