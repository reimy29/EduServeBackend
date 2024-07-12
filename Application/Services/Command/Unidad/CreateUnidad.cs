using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class CreateUnidad : IRequest<Guid>
    {
        public string NroUnidad { get; set; }
<<<<<<< HEAD
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Documento { get; set; }
=======
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Documento { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid IdModulo { get; set; }
    }
}
