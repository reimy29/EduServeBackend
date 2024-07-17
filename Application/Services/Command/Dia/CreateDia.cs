using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class CreateDia : IRequest<DiaDTO>
    {
        public string Nombre { get; set; }
    }
}
