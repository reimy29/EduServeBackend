using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class UpdateDia : IRequest<int>
    {
        public Guid IdDia { get; set; }
        public string NombreDia { get; set; }
    }
}
