using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class UpdatePais : IRequest<int>
    {
<<<<<<< HEAD
        public Guid IdPais { get; set; }
        public string? Nombre { get; set; }
=======
        public long IdPais { get; set; }
        public string? NombrePais { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
