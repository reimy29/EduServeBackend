using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class DeleteDia : IRequest<int>
    {
        public Guid IdDia { get; set; }
    }
}
