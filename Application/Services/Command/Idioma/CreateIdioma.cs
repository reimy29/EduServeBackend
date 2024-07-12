using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class CreateIdioma : IRequest<Guid>
    {
        public string Nombre { get; set; }
        public string Sigla { get; set; }

    }
}
