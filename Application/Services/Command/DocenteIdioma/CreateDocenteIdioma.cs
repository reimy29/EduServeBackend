using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class CreateDocenteIdioma : IRequest<DocenteIdiomaDTO>
    {
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
