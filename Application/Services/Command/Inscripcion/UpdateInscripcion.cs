using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Inscripcion
{
    public class UpdateInscripcion : IRequest<int>
    {
<<<<<<< HEAD
        public Guid IdInscripcion { get; set; } 
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdEstudiante { get; set; }
=======
        public Guid IdInscripcion { get; set; }
        public DateTime? FechaInscripcion { get; set; }
        public string? MetodoPago { get; set; }
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid? IdCursoExtra { get; set; }
    }
}
