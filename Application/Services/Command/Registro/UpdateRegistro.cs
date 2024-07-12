using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class UpdateRegistro : IRequest<int>
    {
        public Guid IdRegistro { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public string Estado { get; set; }
        public float? NotaFinal { get; set; }
        public float? TotalPrecio { get; set; }
<<<<<<< HEAD
        public Guid IdGrupo { get; set; }
        public Guid IdEstudiante { get; set; }
=======
        public Guid? IdGrupo { get; set; }
        public Guid? IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
