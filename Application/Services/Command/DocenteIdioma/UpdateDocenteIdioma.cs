using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class UpdateDocenteIdioma : IRequest<DocenteIdiomaDTO>
    {
        public Guid IdDocenteIdioma { get; set; }
        public Guid? IdDocente { get; set; }
        public Guid? IdIdioma { get; set; }
    }
}
