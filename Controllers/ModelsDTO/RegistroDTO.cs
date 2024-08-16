using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class RegistroDTO : BaseEntity
    {
        public Guid IdRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; }
        public float? NotaFinal { get; set; }
        public float? TotalPrecio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdEstudiante { get; set; }
        public GrupoDTO Grupo { get; set; }
        public EstudianteDTO Estudiante { get; set; }
        public ModuloDTO Modulo { get; set; }
        public DocenteDTO Docente { get; set; }
        public IdiomaDTO Idioma { get; set; }
    }
}
