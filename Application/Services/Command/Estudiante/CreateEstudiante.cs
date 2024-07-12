using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class CreateEstudiante : IRequest<Guid>
    {
        public Guid IdPersona { get; set; }
<<<<<<< HEAD
        public Guid? IdOrganizacionSocial { get; set; }
=======
        public string? Org_Social { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid IdTipoAdmision { get; set; }
    }
}
