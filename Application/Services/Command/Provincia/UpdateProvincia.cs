using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class UpdateProvincia : IRequest<int>
    {
        public long IdProvincia { get; set; }
<<<<<<< HEAD
        public string? Nombre { get; set; }
=======
        public string? NombreProvincia { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
