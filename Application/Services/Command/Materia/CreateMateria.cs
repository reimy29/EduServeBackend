using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Materia
{
    public class CreateMateria:IRequest<long>
    {
        public string codigo { get; set; }
        public string nombre { get; set; }
    }
}
