using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class UpdateDia : IRequest<int>
    {
        public Guid IdDia { get; set; }
<<<<<<< HEAD
        public string Nombre { get; set; }
=======
        public string NombreDia { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
