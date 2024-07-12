using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class DeleteIdioma : IRequest<int>
    {
        public Guid IdIdioma { get; set; }
    }
}
