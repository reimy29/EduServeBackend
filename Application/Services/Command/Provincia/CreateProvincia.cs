using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class CreateProvincia : IRequest<Guid>
    {
<<<<<<< HEAD
        public string Nombre { get; set; }
=======
        public string NombreProvincia { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid? IdDepartamento { get; set; }
        
    }
}
