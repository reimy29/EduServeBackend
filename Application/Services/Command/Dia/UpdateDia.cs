using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class UpdateDia : IRequest<DiaDTO>
    {
        public Guid IdDia { get; set; }
        public string Nombre { get; set; }
    }
}
