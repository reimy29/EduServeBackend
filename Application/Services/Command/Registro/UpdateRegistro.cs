using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class UpdateRegistro : IRequest<RegistroDTO>
    {
        public Guid IdRegistro { get; set; }
        public DateTime? FechaRegistro { get; set; }
        //public string Estado { get; set; }
        //public bool EstaCongelado { get; set; } // Este es el nuevo parámetro para congelación
        // string TipoCongelacion { get; set; } // Tipo de congelación: 'Voluntario' o 'Institucional'
        public float? NotaFinal { get; set; }
        public float? TotalPrecio { get; set; }
        public Guid? IdGrupo { get; set; }
        public Guid? IdEstudiante { get; set; }

        // Notas del Bloque 1
        public float? ParticipacionBloque1 { get; set; }
        public float? WritingBloque1 { get; set; }
        public float? SpeakingBloque1 { get; set; }
        public float? TareasBloque1 { get; set; }
        public float? ExamenBloque1 { get; set; }
        public float? PromedioBloque1 { get; set; }

        // Notas del Bloque 2
        public float? ParticipacionBloque2 { get; set; }
        public float? WritingBloque2 { get; set; }
        public float? SpeakingBloque2 { get; set; }
        public float? TareasBloque2 { get; set; }
        public float? ExamenBloque2 { get; set; }
        public float? PromedioBloque2 { get; set; }
        // Puntos Extras
        public float? PuntosExtras { get; set; }
    }
}
