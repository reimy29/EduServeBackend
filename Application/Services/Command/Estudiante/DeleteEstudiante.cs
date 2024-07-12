using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class DeleteEstudiante : IRequest<int>
    {
<<<<<<< HEAD
        public string IdEstudiante { get; set; }
=======
        public Guid IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
