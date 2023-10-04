using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class CreatePrograma:IRequest<int>
    {
        public List<ProgramaModel> listPrograma { get; set; }
    }
}
