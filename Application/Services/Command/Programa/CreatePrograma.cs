using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class CreatePrograma : IRequest<Guid>
    {
        public string Nombre { get; set; }
        public string Duracion { get; set; }
        public string TotalPrecio { get; set; }
<<<<<<< HEAD
=======

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
