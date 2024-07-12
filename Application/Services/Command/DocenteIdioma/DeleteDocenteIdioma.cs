using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class DeleteDocenteIdioma : IRequest<int>
    {
        public Guid IdDocenteIdioma { get; set; }
    }
}
