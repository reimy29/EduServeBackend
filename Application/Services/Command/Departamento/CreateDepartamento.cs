using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class CreateDepartamento : IRequest<Guid>
    {
<<<<<<< HEAD
        public string Nombre { get; set; }
=======
        public string NombreDepartamento { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid? IdPais { get; set; }
    }
}
