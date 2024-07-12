using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class UpdateDocenteIdioma : IRequest<int>
    {
        public Guid IdDocenteIdioma { get; set; }
        public Guid? IdPersona { get; set; }
        public Guid? IdIdioma { get; set; }
    }
}
