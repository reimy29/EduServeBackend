using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class UpdateIdioma : IRequest<int>
    {
        public Guid IdIdioma { get; set; }
        public string? Nombre { get; set; }
        public string? Sigla { get; set; }

    }
}
