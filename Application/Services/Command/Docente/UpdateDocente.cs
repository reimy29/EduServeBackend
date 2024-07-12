using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class UpdateDocente : IRequest<int>
    {
<<<<<<< HEAD
        public string IdDocente { get; set; }
=======
        public Guid IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public string? Cv { get; set; }
    }
}
