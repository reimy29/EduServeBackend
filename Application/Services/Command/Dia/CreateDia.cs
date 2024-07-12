using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class CreateDia : IRequest<Guid>
    {
        public string NombreDia { get; set; }
    }
}
