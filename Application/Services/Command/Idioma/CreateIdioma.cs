using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class CreateIdioma : IRequest<IdiomaDTO>
    {
        public string Nombre { get; set; }
        public string Sigla { get; set; }

    }
}
